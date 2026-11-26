using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.Common.Security;
using NewsPortal.Application.DTOs.Profile;
using NewsPortal.Application.DTOs.User;
using NewsPortal.Application.Interfaces;
using NewsPortal.Application.Repositories;
using NewsPortal.Application.Service.User;
using NewsPortal.Domain.Entities;
using UserEntity = NewsPortal.Domain.Entities.User;

namespace NewsPortal.Application.Tests.Services.Users;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IRoleRepository> _roleRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepository = new();
    private readonly Mock<IEmailVerificationTokenRepository> _verificationRepository = new();
    private readonly Mock<IEmailService> _emailService = new();
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _sut = new UserService(
            _userRepository.Object,
            _roleRepository.Object,
            _unitOfWork.Object,
            _passwordHasher.Object,
            _refreshTokenRepository.Object,
            _verificationRepository.Object,
            _emailService.Object,
            NullLogger<UserService>.Instance);
    }

    private static UserEntity CreateUser(int id, string email = "user@test.com")
        => new($"user{id}", email, "hash", "User", 1) { Id = id };

    [Fact]
    public async Task ChangeRoleAsync_WhenChangingOwnRole_ReturnsForbidden()
    {
        var result = await _sut.ChangeRoleAsync(
            5,
            new ChangeUserRoleDto { Role = "User" },
            actingUserId: 5);

        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.Forbidden, result.ErrorCode);
        _unitOfWork.Verify(u => u.CommitAsync(), Times.Never);
    }

    [Fact]
    public async Task SetActiveStatusAsync_WhenTargetIsSelf_ReturnsForbidden()
    {
        var result = await _sut.SetActiveStatusAsync(5, false, actingUserId: 5);

        Assert.Equal(ApiErrorCode.Forbidden, result.ErrorCode);
        _unitOfWork.Verify(u => u.CommitAsync(), Times.Never);
    }

    [Fact]
    public async Task SetActiveStatusAsync_WhenDeactivating_RevokesAllSessions()
    {
        var user = CreateUser(2);

        _userRepository
            .Setup(r => r.GetByIdAsync(2))
            .ReturnsAsync(user);

        var result = await _sut.SetActiveStatusAsync(2, false, actingUserId: 1);

        Assert.True(result.IsSuccess);
        Assert.False(user.IsActive);
        _refreshTokenRepository.Verify(r => r.RevokeAllActiveForUserAsync(2), Times.Once);
        _unitOfWork.Verify(u => u.CommitAsync(), Times.Once);
    }

    [Fact]
    public async Task SetActiveStatusAsync_WhenActivating_DoesNotTouchSessions()
    {
        var user = CreateUser(2);
        user.Deactivate();

        _userRepository
            .Setup(r => r.GetByIdAsync(2))
            .ReturnsAsync(user);

        var result = await _sut.SetActiveStatusAsync(2, true, actingUserId: 1);

        Assert.True(result.IsSuccess);
        Assert.True(user.IsActive);
        _refreshTokenRepository.Verify(r => r.RevokeAllActiveForUserAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenEmailChanges_ResetsVerificationAndSendsANewLink()
    {
        var user = CreateUser(2, "old@test.com");
        user.VerifyEmail();

        _userRepository
            .Setup(r => r.GetByIdAsync(2))
            .ReturnsAsync(user);
        _userRepository
            .Setup(r => r.ExistsByEmailAsync("new@test.com", 2))
            .ReturnsAsync(false);
        _verificationRepository
            .Setup(r => r.GetValidTokensByUserIdAsync(2))
            .ReturnsAsync(new List<EmailVerificationToken>());

        EmailVerificationToken? stored = null;
        _verificationRepository
            .Setup(r => r.AddAsync(It.IsAny<EmailVerificationToken>()))
            .Callback<EmailVerificationToken>(t => stored = t)
            .Returns(Task.CompletedTask);

        string? sentToken = null;
        _emailService
            .Setup(e => e.SendEmailVerificationEmailAsync("new@test.com", It.IsAny<string>()))
            .Callback<string, string>((_, token) => sentToken = token)
            .Returns(Task.CompletedTask);

        var result = await _sut.UpdateAsync(
            2,
            new UpdateProfileDto { FullName = "User", Email = "new@test.com" });

        Assert.True(result.IsSuccess);
        Assert.False(user.IsEmailVerified);
        Assert.False(result.Data!.IsEmailVerified);
        Assert.NotNull(sentToken);
        Assert.NotNull(stored);
        Assert.Equal(TokenHasher.Hash(sentToken), stored!.Token);
    }

    [Fact]
    public async Task UpdateAsync_WhenEmailIsUnchanged_KeepsVerification()
    {
        var user = CreateUser(2, "same@test.com");
        user.VerifyEmail();

        _userRepository
            .Setup(r => r.GetByIdAsync(2))
            .ReturnsAsync(user);
        _userRepository
            .Setup(r => r.ExistsByEmailAsync("same@test.com", 2))
            .ReturnsAsync(false);

        var result = await _sut.UpdateAsync(
            2,
            new UpdateProfileDto { FullName = "New Name", Email = "SAME@test.com" });

        Assert.True(result.IsSuccess);
        Assert.True(user.IsEmailVerified);
        _emailService.Verify(
            e => e.SendEmailVerificationEmailAsync(It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }
}
