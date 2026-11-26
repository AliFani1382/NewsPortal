using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.Common.Security;
using NewsPortal.Application.DTOs.Auth;
using NewsPortal.Application.Interfaces;
using NewsPortal.Application.Repositories;
using NewsPortal.Application.Service.Auth;
using NewsPortal.Domain.Entities;
using UserEntity = NewsPortal.Domain.Entities.User;

namespace NewsPortal.Application.Tests.Services.Auth;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IJwtTokenService> _tokenService = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IRoleRepository> _roleRepository = new();
    private readonly Mock<IEmailVerificationTokenRepository> _verificationRepository = new();
    private readonly Mock<IEmailService> _emailService = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepository = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:RefreshTokenExpiryInDays"] = "7"
            })
            .Build();

        _tokenService
            .Setup(t => t.GenerateToken(It.IsAny<UserEntity>()))
            .Returns("access-token");

        _sut = new AuthService(
            _userRepository.Object,
            _passwordHasher.Object,
            _tokenService.Object,
            _unitOfWork.Object,
            _roleRepository.Object,
            _verificationRepository.Object,
            _emailService.Object,
            _refreshTokenRepository.Object,
            configuration,
            NullLogger<AuthService>.Instance);
    }

    private static UserEntity CreateUser(bool isActive = true)
    {
        var user = new UserEntity("ali", "ali@test.com", "hash", "Ali", 1)
        {
            Id = 7
        };

        typeof(UserEntity).GetProperty("IsActive")!.SetValue(user, isActive);

        return user;
    }

    [Fact]
    public async Task LoginAsync_WhenUserDoesNotExist_ReturnsUnauthorizedAndStillHashes()
    {
        _userRepository
            .Setup(r => r.GetByUsernameOrEmailAsync("ghost"))
            .ReturnsAsync((UserEntity?)null);

        var result = await _sut.LoginAsync(
            new LoginDto { UsernameOrEmail = "ghost", Password = "Secret123" });

        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.Unauthorized, result.ErrorCode);
        _passwordHasher.Verify(h => h.Hash("Secret123"), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WhenInactiveUserSendsWrongPassword_DoesNotRevealInactiveState()
    {
        _userRepository
            .Setup(r => r.GetByUsernameOrEmailAsync("ali"))
            .ReturnsAsync(CreateUser(isActive: false));
        _passwordHasher
            .Setup(h => h.Verify("wrong", "hash"))
            .Returns(false);

        var result = await _sut.LoginAsync(
            new LoginDto { UsernameOrEmail = "ali", Password = "wrong" });

        Assert.Equal(ApiErrorCode.Unauthorized, result.ErrorCode);
    }

    [Fact]
    public async Task LoginAsync_WhenInactiveUserSendsCorrectPassword_ReturnsForbidden()
    {
        _userRepository
            .Setup(r => r.GetByUsernameOrEmailAsync("ali"))
            .ReturnsAsync(CreateUser(isActive: false));
        _passwordHasher
            .Setup(h => h.Verify("Secret123", "hash"))
            .Returns(true);

        var result = await _sut.LoginAsync(
            new LoginDto { UsernameOrEmail = "ali", Password = "Secret123" });

        Assert.Equal(ApiErrorCode.Forbidden, result.ErrorCode);
    }

    [Fact]
    public async Task LoginAsync_WhenSuccessful_StoresOnlyTheHashOfTheRefreshToken()
    {
        _userRepository
            .Setup(r => r.GetByUsernameOrEmailAsync("ali"))
            .ReturnsAsync(CreateUser());
        _passwordHasher
            .Setup(h => h.Verify("Secret123", "hash"))
            .Returns(true);

        RefreshToken? stored = null;
        _refreshTokenRepository
            .Setup(r => r.AddAsync(It.IsAny<RefreshToken>()))
            .Callback<RefreshToken>(t => stored = t)
            .Returns(Task.CompletedTask);

        var result = await _sut.LoginAsync(
            new LoginDto { UsernameOrEmail = "ali", Password = "Secret123" });

        Assert.True(result.IsSuccess);
        Assert.NotNull(stored);
        Assert.NotEqual(result.Data!.RefreshToken, stored!.Token);
        Assert.Equal(TokenHasher.Hash(result.Data.RefreshToken), stored.Token);
    }

    [Fact]
    public async Task RefreshTokenAsync_LooksTheTokenUpByItsHash()
    {
        _refreshTokenRepository
            .Setup(r => r.GetActiveTokenAsync(TokenHasher.Hash("raw")))
            .ReturnsAsync((RefreshToken?)null);

        var result = await _sut.RefreshTokenAsync(
            new RefreshTokenRequestDto { RefreshToken = "raw" });

        Assert.Equal(ApiErrorCode.Unauthorized, result.ErrorCode);
        _refreshTokenRepository.Verify(
            r => r.GetActiveTokenAsync(TokenHasher.Hash("raw")),
            Times.Once);
    }
}
