using Microsoft.AspNetCore.Http;
using Moq;
using NewsPortal.Application.DTOs.News;
using NewsPortal.Application.Common;
using NewsPortal.Application.DTOs.Category;
using NewsPortal.Application.Repositories;
using NewsPortal.Domain.Constants;
using NewsPortal.Domain.Entities;
using NewsPortal.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NewsEntity = NewsPortal.Domain.Entities.News;

namespace NewsPortal.Application.Tests.Services.News
{
    public class NewsServiceCreateTests : NewsServiceTestBase
    {
        private static CreateNewsDto CreateValidDto()
        {
            return new CreateNewsDto
            {
                Title = "Test News",
                Content = "This is test news content.",
                CategoryId = 1
            };
        }

        [Fact]
        public async Task CreateAsync_WhencategoryDoesNotExists_ReturnsNotfound()
        {
            //Arrange
            var dto = CreateValidDto();

            _categoryRepository
                .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
                .ReturnsAsync((Category?)null);

            //Act
            var result = await _sut.CreateAsync(dto, 10, false);

            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);

            _tagRepository.Verify(
                repository => repository.GetByIdsAsync(It.IsAny<List<int>>()),
                Times.Never);

            _newsRepository.Verify(
                repository => repository.AddAsync(It.IsAny<NewsEntity>()),
                Times.Never);

            _unitOfWork.Verify(
               unitofwork => unitofwork.CommitAsync(),
               Times.Never);
        }
        [Fact]
        public async Task CreateAsync_WhenCityDoesNotExists_ReturnsNotfound()
        {
            //Arrange
            var dto = CreateValidDto();
            dto.CityId = 10;

            _categoryRepository
    .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
    .ReturnsAsync(new Category
    {
        Name = "Technology",
        Slug = "technology"
    });
            _cityRepository
    .Setup(repository => repository.GetByIdAsync(dto.CityId!.Value))
    .ReturnsAsync((City?)null);


            //Act
            var result = await _sut.CreateAsync(dto, 10, false);

            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);

            _tagRepository.Verify(
                repository => repository.GetByIdsAsync(It.IsAny<List<int>>()),
                Times.Never);

            _newsRepository.Verify(
               repository => repository.AddAsync(It.IsAny<NewsEntity>()),
               Times.Never);

            _unitOfWork.Verify(
                unitOfWork => unitOfWork.CommitAsync(),
                Times.Never);
        }
        [Fact]
        public async Task CreateAsync_WhenSomeTagsDoesNotExist_ReturnNotFoun()
        {
            //Arrange
            var dto = CreateValidDto();
            dto.TagIds = new List<int> { 1, 2, 3 };

            _categoryRepository
                .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
                .ReturnsAsync(new Category
                {
                    Name = "Technology",
                    Slug = "technology"
                });
            _tagRepository
    .Setup(repository => repository.GetByIdsAsync(
        It.IsAny<List<int>>()))
    .ReturnsAsync(new List<Tag>
{
    new Tag
    {
        Id = 1,
        Name = "Technology",
        Slug = "technology"
    },
    new Tag
    {
        Id = 2,
        Name = "Programming",
        Slug = "programming"
    }
});
            //Act
            var result = await _sut.CreateAsync(dto, 10, false);

            //Assert
            Assert.False(result.IsSuccess);

            Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);

            _newsRepository.Verify(
                reoisotiry => reoisotiry.AddAsync(It.IsAny<NewsEntity>()),
                Times.Never());

            _unitOfWork.Verify(
                unitofwork => unitofwork.CommitAsync(),
                Times.Never());

        }
        [Fact]
        public async Task CreateAsync_WhenImageIsInvalid_ReturnsBadRequest()
        {
            //Arrange
            var dto = CreateValidDto();

            var imageFile = new Mock<IFormFile>().Object;
            dto.ImageFiles.Add(imageFile);

            _categoryRepository
                .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
                .ReturnsAsync(new Category
                {
                    Name = "Technology",
                    Slug = "technology"
                });
            _imageValidator
                .Setup(repository => repository.IsValidAsync(imageFile))
                .ReturnsAsync(false);


            //Act
            var result = await _sut.CreateAsync(dto, 10, false);

            //Assert 
            Assert.False(result.IsSuccess);
            Assert.Equal(ApiErrorCode.BadRequest, result.ErrorCode);

            _fileService.Verify(
                service => service.SaveFileAsync(imageFile, "news"),
                Times.Never);

            _newsRepository.Verify(
                repository => repository.AddAsync(It.IsAny<NewsEntity>()),
                Times.Never);

            _unitOfWork.Verify(
                unitofwork => unitofwork.CommitAsync(),
                Times.Never);
        }
        [Fact]
        public async Task CreateAsync_WhenUserIsNotAdmin_CreatesPendingNews()
        {
            //Arrange 
            var dto = CreateValidDto();
            _categoryRepository
                .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
                .ReturnsAsync(new Category
                {
                    Name = "Technology",
                    Slug = "technology"
                });
            _slugService
                .Setup(service => service.Generate(dto.Title))
                .Returns("test-news");

            _newsRepository
                .Setup(repository => repository.ExistsBySlugAsync(
                    "test-news", It.IsAny<int?>()))
                .ReturnsAsync(false);

            //Act
            var result = await _sut.CreateAsync(dto, 10, false);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(
                NewsStatus.PendingReview.ToString(),
                result.Data.Status);
        }
        [Fact]
        public async Task CreateAsync_WhenUserIsAdmin_CreatesPublishedNews()
        {
            //Arrange
            var dto = CreateValidDto();

            _categoryRepository
                .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
                .ReturnsAsync(new Category
                {
                    Name = "Technology",
                    Slug = "technology"
                });

            _slugService
                .Setup(service => service.Generate(dto.Title))
                .Returns("test-news");

            _newsRepository
                .Setup(repository => repository.ExistsBySlugAsync(
                    "test-news", It.IsAny<int?>()))
                .ReturnsAsync(false);

            //Act
            var result = await _sut.CreateAsync(dto, 10, true);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(
                NewsStatus.Published.ToString(),
                result.Data.Status);

            _notificationService.Verify(
                service => service.CreateManyAsync(
                    It.IsAny<List<int>>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Never());

            _userRepository.Verify(
    repository => repository.GetAllAsync(),
    Times.Never);
        }
        [Fact]
        public async Task CreateAsync_WhenSlugAlreadyExists_GeneratesUniqueslug()
        {
            var dto = CreateValidDto();

            _categoryRepository
                .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
                .ReturnsAsync(new Category
                {
                    Name = "Technology",
                    Slug = "technology"
                });
            _slugService
                .Setup(service => service.Generate(dto.Title))
                .Returns("test-news");

            _newsRepository
                .SetupSequence(repository => repository.ExistsBySlugAsync(
                    It.IsAny<string>(), It.IsAny<int?>()))
                .ReturnsAsync(true)
                .ReturnsAsync(false);

            //Act
            var result = await _sut.CreateAsync(dto, 10, false);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal("test-news-1", result.Data.Slug);

            _newsRepository.Verify(
                repository => repository.ExistsBySlugAsync(
                    It.IsAny<string>(), It.IsAny<int?>()),
                Times.Exactly(2));

        }
        [Fact]
        public async Task CreateAsync_WhenImageIsValid_SavesImageAndCreatesNews()
        {
            //Arrange
            var dto = CreateValidDto();

            var imageFile = new Mock<IFormFile>().Object;
            dto.ImageFiles.Add(imageFile);

            _categoryRepository
                .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
                .ReturnsAsync(new Category
                {
                    Name = "Technology",
                    Slug = "technology"
                });

            _slugService
             .Setup(Service => Service.Generate(dto.Title))
             .Returns("test-news");

            _newsRepository
                .Setup(repository => repository.ExistsBySlugAsync(
                    "test-news", It.IsAny<int?>()))
                .ReturnsAsync(false);

            _imageValidator
                .Setup(validator => validator.IsValidAsync(imageFile))
                .ReturnsAsync(true);
            _fileService
                .Setup(service => service.SaveFileAsync(imageFile, "news"))
                .ReturnsAsync("news/test-image.jpg");

            //Act
            var result = await _sut.CreateAsync(dto, 10, false);

            //Assert
            Assert.True(result.IsSuccess);
            _imageValidator.Verify(
                validator => validator.IsValidAsync(imageFile),
                Times.Once);

            _fileService.Verify(
                service => service.SaveFileAsync(imageFile, "news"),
                Times.Once);

            _newsRepository.Verify(
                repository => repository.AddAsync(
                    It.Is<NewsEntity>(news => news.NewsImages.Count == 1)),
                Times.Once);

            _unitOfWork.Verify(
                unitofwork => unitofwork.CommitAsync(),
                Times.Once);
           
        }
        [Fact]
        public async Task CreateAsync_WhenUserIsNotAdmin_SendNotofocationToAdmins()
        {
            var dto = CreateValidDto();

            var adminUser = new User(
                "admin",
                "admin@test.com",
                "hashed=password",
                "Admin User",
                1);
              
            typeof(User)
    .GetProperty(nameof(User.Role))!
    .SetValue(adminUser, new Role { Name = RoleNames.Admin });

            _categoryRepository
                .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
                .ReturnsAsync(new Category
                {
                    Name = "Technilogy",
                    Slug = "technology"
                });

            _slugService
                .Setup(service => service.Generate(dto.Title))
                .Returns("test-news");

            _newsRepository
                .Setup(repository => repository.ExistsBySlugAsync("test-news", It.IsAny<int?>()))
                .ReturnsAsync(false);

            _userRepository
                .Setup(repository => repository.GetAllAsync())
                .ReturnsAsync((IReadOnlyList<User>)new List<User>
                {
                adminUser
            });

            //Act
            var result = await _sut.CreateAsync(dto, 10, false);

            //Assert
            Assert.True(result.IsSuccess);

            _userRepository.Verify(
                repository => repository.GetAllAsync(),
                Times.Once);

            _notificationService.Verify(
                Service => Service.CreateManyAsync(
                    It.Is<List<int>>(ids => ids.Contains(adminUser.Id)),
                    "خبر جدید برای بررسی",
                           $"خبر «{dto.Title}» برای بررسی ارسال شد.",
                           It.IsAny<string>()),
                Times.Once);
        }
        [Fact]
        public async Task CreateAsync_WhenNoAdminExists_DoesNotSendNotification()
        {
            // Arrange
            var dto = CreateValidDto();

            _categoryRepository
                .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
                .ReturnsAsync(new Category
                {
                    Name = "Technology",
                    Slug = "technology"
                });

            _slugService
                .Setup(service => service.Generate(dto.Title))
                .Returns("test-news");

            _newsRepository
                .Setup(repository => repository.ExistsBySlugAsync("test-news", It.IsAny<int?>()))
                .ReturnsAsync(false);

            _userRepository
                .Setup(repository => repository.GetAllAsync())
                .ReturnsAsync((IReadOnlyList<User>)new List<User>());

            // Act
            var result = await _sut.CreateAsync(dto, 10, false);

            // Assert
            Assert.True(result.IsSuccess);

            _userRepository.Verify(
                repository => repository.GetAllAsync(),
                Times.Once);

            _notificationService.Verify(
                service => service.CreateManyAsync(
                    It.IsAny<List<int>>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Never);
        }
        [Fact]
        public async Task CreateAsync_WhenGeneratedSlugIsEmpty_UsesDefaultSlug()
        {
            // Arrange
            var dto = CreateValidDto();

            _categoryRepository
      .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
      .ReturnsAsync(new Category
      {
          Name = "Technology",
          Slug = "technology"
      });

            _slugService
       .Setup(service => service.Generate(dto.Title))
       .Returns(string.Empty);

            _newsRepository
        .Setup(repository => repository.ExistsBySlugAsync(
            "news",
            It.IsAny<int?>()))
        .ReturnsAsync(false);

            // Act
            var result = await _sut.CreateAsync(dto, 10, false);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            Assert.Equal("news", result.Data.Slug);

            _newsRepository.Verify(
                repository => repository.ExistsBySlugAsync(
                    "news",
                    It.IsAny<int?>()),
                Times.Once);
        }
        [Fact]
        public async Task CreateAsync_WhenMultipleSlugsExist_GeneratesNextAvailableSlug()
        {
            // Arrange
            var dto = CreateValidDto();

            _categoryRepository
                .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
                .ReturnsAsync(new Category
                {
                    Name = "Technology",
                    Slug = "technology"
                });

            _slugService
                .Setup(service => service.Generate(dto.Title))
                .Returns("test-news");

            _newsRepository
                .SetupSequence(repository => repository.ExistsBySlugAsync(
                    It.IsAny<string>(),
                    It.IsAny<int?>()))
                .ReturnsAsync(true)
                .ReturnsAsync(true)
                .ReturnsAsync(false);

            // Act
            var result = await _sut.CreateAsync(dto, 10, false);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            Assert.Equal("test-news-2", result.Data.Slug);

            _newsRepository.Verify(
                repository => repository.ExistsBySlugAsync(
                    "test-news",
                    It.IsAny<int?>()),
                Times.Once);

            _newsRepository.Verify(
                repository => repository.ExistsBySlugAsync(
                    "test-news-1",
                    It.IsAny<int?>()),
                Times.Once);

            _newsRepository.Verify(
                repository => repository.ExistsBySlugAsync(
                    "test-news-2",
                    It.IsAny<int?>()),
                Times.Once);
        }
    }



    }



    




