
using Moq;
using Microsoft.Extensions.Logging;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.DTOs.EmailVerification;
using NewsPortal.Application.DTOs.Profile;
using NewsPortal.Application.Interfaces;
using NewsPortal.Application.Repositories;
using NewsPortal.Application.Service.User;
using NewsPortal.Domain.Entities;
using UserEntity = NewsPortal.Domain.Entities.User;

namespace NewsPortal.Application.Tests.Services.UserServiceTests;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IRoleRepository> _roleRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IEmailVerificationService> _emailVerificationService = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepository = new();
    private readonly Mock<IEmailVerificationTokenRepository> _emailVerificationTokenRepository = new();
    private readonly Mock<IEmailService> _emailService = new();
    private readonly Mock<ILogger<UserService>> _logger = new();

    private readonly UserService _sut;

    public UserServiceTests()
    {
        _sut = new UserService(
            _userRepository.Object,
            _roleRepository.Object,
            _unitOfWork.Object,
            _passwordHasher.Object,
            _refreshTokenRepository.Object,
            _emailVerificationTokenRepository.Object,
            _emailService.Object,
            _logger.Object);
    }

    private static UserEntity CreateUser()
    {
        var user = new UserEntity(
            "testuser",
            "old@example.com",
            "hashed-password",
            "Test User",
            2);

        user.VerifyEmail();

        return user;
    }

    [Fact]
    public async Task UpdateAsync_WhenEmailChanges_ResetsVerificationAndSendsNewEmail()
    {
        // Arrange
        var user = CreateUser();

        _userRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(user);

        _userRepository
            .Setup(r => r.ExistsByEmailAsync("new@example.com", 1))
            .ReturnsAsync(false);

        _emailVerificationTokenRepository
            .Setup(r => r.GetValidTokensByUserIdAsync(user.Id))
            .ReturnsAsync(Array.Empty<EmailVerificationToken>());

        var dto = new UpdateProfileDto
        {
            FullName = "Updated User",
            Email = "new@example.com"
        };

        // Act
        var result = await _sut.UpdateAsync(1, dto);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("new@example.com", user.Email);
        Assert.False(user.IsEmailVerified);
        Assert.False(result.Data!.IsEmailVerified);

        _userRepository.Verify(
            r => r.Update(user),
            Times.Once);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Once);

        _emailService.Verify(
            s => s.SendEmailVerificationEmailAsync(
                "new@example.com",
                It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenOnlyFullNameChanges_PreservesEmailVerification()
    {
        // Arrange
        var user = CreateUser();

        _userRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(user);

        var dto = new UpdateProfileDto
        {
            FullName = "New Full Name",
            Email = "old@example.com"
        };

        // Act
        var result = await _sut.UpdateAsync(1, dto);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("New Full Name", user.FullName);
        Assert.True(user.IsEmailVerified);
        Assert.True(result.Data!.IsEmailVerified);

        _userRepository.Verify(
            r => r.ExistsByEmailAsync(
                It.IsAny<string>(),
                It.IsAny<int>()),
            Times.Never);

        _emailVerificationService.Verify(
            s => s.ResendVerificationAsync(
                It.IsAny<ResendVerificationDto>()),
            Times.Never);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenEmailAlreadyExists_ReturnsConflict()
    {
        // Arrange
        var user = CreateUser();

        _userRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(user);

        _userRepository
            .Setup(r => r.ExistsByEmailAsync("taken@example.com", 1))
            .ReturnsAsync(true);

        var dto = new UpdateProfileDto
        {
            FullName = "Updated User",
            Email = "taken@example.com"
        };

        // Act
        var result = await _sut.UpdateAsync(1, dto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.Conflict, result.ErrorCode);

        Assert.Equal("old@example.com", user.Email);
        Assert.True(user.IsEmailVerified);

        _userRepository.Verify(
            r => r.Update(It.IsAny<UserEntity>()),
            Times.Never);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Never);

        _emailVerificationService.Verify(
            s => s.ResendVerificationAsync(
                It.IsAny<ResendVerificationDto>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenUserDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _userRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((UserEntity?)null);

        var dto = new UpdateProfileDto
        {
            FullName = "Updated User",
            Email = "new@example.com"
        };

        // Act
        var result = await _sut.UpdateAsync(1, dto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);

        _userRepository.Verify(
            r => r.Update(It.IsAny<UserEntity>()),
            Times.Never);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Never);

        _emailVerificationService.Verify(
            s => s.ResendVerificationAsync(
                It.IsAny<ResendVerificationDto>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenEmailChangesOnlyByCase_DoesNotResendVerification()
    {
        // Arrange
        var user = CreateUser();

        _userRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(user);

        var dto = new UpdateProfileDto
        {
            FullName = "Test User",
            Email = "OLD@example.com"
        };

        // Act
        var result = await _sut.UpdateAsync(1, dto);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(user.IsEmailVerified);

        _emailVerificationService.Verify(
            s => s.ResendVerificationAsync(
                It.IsAny<ResendVerificationDto>()),
            Times.Never);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Once);
    }
}
