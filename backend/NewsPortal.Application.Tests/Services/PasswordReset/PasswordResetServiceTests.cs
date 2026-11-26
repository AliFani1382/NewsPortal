using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.Common.Security;
using NewsPortal.Application.DTOs.PasswordReset;
using NewsPortal.Application.Interfaces;
using NewsPortal.Application.Repositories;
using NewsPortal.Application.Service.PasswordReset;
using NewsPortal.Domain.Entities;
using UserEntity = NewsPortal.Domain.Entities.User;

namespace NewsPortal.Application.Tests.Services.PasswordReset;

public class PasswordResetServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordResetTokenRepository> _tokenRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IEmailService> _emailService = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepository = new();
    private readonly PasswordResetService _sut;

    public PasswordResetServiceTests()
    {
        _sut = new PasswordResetService(
            _userRepository.Object,
            _tokenRepository.Object,
            _passwordHasher.Object,
            _unitOfWork.Object,
            _emailService.Object,
            _refreshTokenRepository.Object,
            NullLogger<PasswordResetService>.Instance);
    }

    private static UserEntity CreateUser()
        => new("ali", "ali@test.com", "old-hash", "Ali", 1) { Id = 3 };

    [Fact]
    public async Task ForgotPasswordAsync_WhenEmailIsUnknown_ReturnsSuccessAndSendsNothing()
    {
        _userRepository
            .Setup(r => r.GetByEmailAsync("ghost@test.com"))
            .ReturnsAsync((UserEntity?)null);

        var result = await _sut.ForgotPasswordAsync(
            new ForgotPasswordDto { Email = "ghost@test.com" });

        Assert.True(result.IsSuccess);
        _tokenRepository.Verify(r => r.AddAsync(It.IsAny<PasswordResetToken>()), Times.Never);
        _emailService.Verify(
            e => e.SendPasswordResetEmailAsync(It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task ForgotPasswordAsync_StoresOnlyTheHash_AndInvalidatesOlderLinks()
    {
        var user = CreateUser();
        var oldToken = new PasswordResetToken(3, "old-hash", DateTime.UtcNow.AddMinutes(30));

        _userRepository
            .Setup(r => r.GetByEmailAsync("ali@test.com"))
            .ReturnsAsync(user);
        _tokenRepository
            .Setup(r => r.GetValidTokensByUserIdAsync(3))
            .ReturnsAsync(new List<PasswordResetToken> { oldToken });

        PasswordResetToken? stored = null;
        _tokenRepository
            .Setup(r => r.AddAsync(It.IsAny<PasswordResetToken>()))
            .Callback<PasswordResetToken>(t => stored = t)
            .Returns(Task.CompletedTask);

        string? sentRawToken = null;
        _emailService
            .Setup(e => e.SendPasswordResetEmailAsync("ali@test.com", It.IsAny<string>()))
            .Callback<string, string>((_, token) => sentRawToken = token)
            .Returns(Task.CompletedTask);

        var result = await _sut.ForgotPasswordAsync(
            new ForgotPasswordDto { Email = "ali@test.com" });

        Assert.True(result.IsSuccess);
        Assert.True(oldToken.IsUsed);
        Assert.NotNull(stored);
        Assert.NotNull(sentRawToken);
        Assert.NotEqual(sentRawToken, stored!.Token);
        Assert.Equal(TokenHasher.Hash(sentRawToken), stored.Token);
    }

    [Fact]
    public async Task ForgotPasswordAsync_WhenTheMailServerFails_StillReturnsSuccess()
    {
        _userRepository
            .Setup(r => r.GetByEmailAsync("ali@test.com"))
            .ReturnsAsync(CreateUser());
        _tokenRepository
            .Setup(r => r.GetValidTokensByUserIdAsync(3))
            .ReturnsAsync(new List<PasswordResetToken>());
        _emailService
            .Setup(e => e.SendPasswordResetEmailAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ThrowsAsync(new InvalidOperationException("smtp down"));

        var result = await _sut.ForgotPasswordAsync(
            new ForgotPasswordDto { Email = "ali@test.com" });

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task ResetPasswordAsync_WhenTokenIsInvalid_ReturnsValidationError()
    {
        _tokenRepository
            .Setup(r => r.GetValidTokenAsync(TokenHasher.Hash("bad")))
            .ReturnsAsync((PasswordResetToken?)null);

        var result = await _sut.ResetPasswordAsync(
            new ResetPasswordDto { Token = "bad", NewPassword = "NewSecret123" });

        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.ValidationError, result.ErrorCode);
    }

    [Fact]
    public async Task ResetPasswordAsync_WhenValid_ChangesPasswordAndRevokesAllSessions()
    {
        var user = CreateUser();
        var token = new PasswordResetToken(3, TokenHasher.Hash("raw"), DateTime.UtcNow.AddMinutes(30));

        _tokenRepository
            .Setup(r => r.GetValidTokenAsync(TokenHasher.Hash("raw")))
            .ReturnsAsync(token);
        _userRepository
            .Setup(r => r.GetByIdAsync(3))
            .ReturnsAsync(user);
        _passwordHasher
            .Setup(h => h.Hash("NewSecret123"))
            .Returns("new-hash");

        var result = await _sut.ResetPasswordAsync(
            new ResetPasswordDto { Token = "raw", NewPassword = "NewSecret123" });

        Assert.True(result.IsSuccess);
        Assert.Equal("new-hash", user.PasswordHash);
        Assert.True(token.IsUsed);
        _refreshTokenRepository.Verify(r => r.RevokeAllActiveForUserAsync(3), Times.Once);
        _unitOfWork.Verify(u => u.CommitAsync(), Times.Once);
    }
}
