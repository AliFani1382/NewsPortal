using Moq;
using NewsPortal.Application.DTOs.News;
using NewsPortal.Domain.Enums;
using NewsPortal.Domain.Entities;
using NewsPortal.Application.Common;
using NewsEntity = NewsPortal.Domain.Entities.News;
using Microsoft.AspNetCore.Http;
using System.Security.Cryptography.X509Certificates;
using NewsPortal.Domain.Constants;

namespace NewsPortal.Application.Tests.Services.News;

      public class NewsServiceUpdateTests : NewsServiceTestBase
    {
        [Fact]
         public async Task UpdateAsync_WhenNewsDoesNotExist_ReturnsNotFound()
        {
            //Arrange
            int newsId = 100;

            var dto = new UpdateNewsDto
            {
                Title = "Update News",
                Content = "Update Content",
                CategoryId = 1
            };
        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync((NewsEntity?)null);

        //Act
        var result = await _sut.UpdateAsync(
            newsId,
            dto,
            userId: 10,
            isAdmin: false);

        //Assert
        Assert.False(result.IsSuccess);

        _newsRepository.Verify(
            repository => repository.GetByIdAsync(newsId),
            Times.Once);

        _unitOfWork.Verify(
            unitofwork => unitofwork.CommitAsync(),
            Times.Never);
        }
    [Fact]
    public async Task UpdateAsync_WhenUserIsNotOwnerAndNotAdmin_ReturnsForbidden()
    {
        //Arrange
        int newsId = 100;

        var dto = new UpdateNewsDto
        {
            Title = "Update News",
            Content = "Update Content",
            CategoryId = 1
        };
        var news = new NewsEntity
        {
            Title = "Existing News",
            Slug = "existing-news",
            Content = "Existing Content",
            WriterId = 20
        };
        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        //Act
        var result = await _sut.UpdateAsync(
            newsId,
            dto,
            userId: 10,
            isAdmin: false);

        //Assert
        Assert.False(result.IsSuccess);

        _categoryRepository.Verify(
            repository => repository.GetByIdAsync(dto.CategoryId),
            Times.Never);

        _unitOfWork.Verify(
            unitofwork => unitofwork.CommitAsync(),
            Times.Never);
    }
    [Fact]
    public async Task UpdateAsync_WhenCategoryDoesNotExist_ReturnsNotFound()
    {
        //Arrange
        int newsId = 100;

        var dto = new UpdateNewsDto
        {
            Title = "Existing News",
            Content = "Update Content",
            CategoryId = 1
        };
        var news = new NewsEntity
        {
            Title = " Existing News",
            Slug = "existing-news",
            Content = "Existing Content",
            WriterId = 10
        };
        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        _categoryRepository
            .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
            .ReturnsAsync((Category?)null);

        //Act
        var result = await _sut.UpdateAsync(
            newsId,
            dto,
            userId: 10,
            isAdmin: false);

        //Assert
        Assert.False(result.IsSuccess);

        _categoryRepository.Verify(
            repository => repository.GetByIdAsync(dto.CategoryId),
            Times.Once);

        _cityRepository.Verify(
            repository => repository.GetByIdAsync(It.IsAny<int>()),
            Times.Never);

        _unitOfWork.Verify(
            unitofwork => unitofwork.CommitAsync(),
            Times.Never);
    }
    [Fact]
    public async Task UpdateAsync_WhenCityDoesNotExist_ReturnsNotFound()
    {
        //Arrange
        int newsId = 100;

        var dto = new UpdateNewsDto
        {
            Title = "Update news",
            Content = "Update Content",
            CategoryId = 1,
            CityId = 5
        };

        var news = new NewsEntity
        {
            Title = "Existing News",
            Slug = "existing-news",
            Content = "Existing Content",
            WriterId = 10
        };
        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        _categoryRepository
            .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
            .ReturnsAsync(new Category
            {
                Name = "Technilogy",
                Slug = "technology"
            });
        _cityRepository
            .Setup(repository => repository.GetByIdAsync(dto.CityId!.Value))
            .ReturnsAsync((City?)null);

        //Act
        var result = await _sut.UpdateAsync(
            newsId,
            dto,
            userId: 10,
            isAdmin: false);

        //Assert
        Assert.False(result.IsSuccess);

        _cityRepository.Verify(
            repository => repository.GetByIdAsync(dto.CityId!.Value),
            Times.Once);

        _tagRepository.Verify(
            repository => repository.GetByIdsAsync(It.IsAny<List<int>>()),
            Times.Never);

        _unitOfWork.Verify(
            unitofwork => unitofwork.CommitAsync(),
            Times.Never);
    }
    [Fact]
    public async Task UpdateAsync_WhenSomeTagsDoNotExist_ReturnsNotFound()
    {
        // Arrange
        int newsId = 100;

        var dto = new UpdateNewsDto
        {
            Title = "Update News",
            Content = "Update Content",
            CategoryId = 1,
            TagIds = new List<int> { 1, 2 }
        };
        var news = new NewsEntity
        {
            Title = "Existing News",
            Slug = "existing-news",
            Content = "Existing Content",
            WriterId = 10
        };
        _newsRepository
      .Setup(repository => repository.GetByIdAsync(newsId))
      .ReturnsAsync(news);


        _categoryRepository
            .Setup(r => r.GetByIdAsync(dto.CategoryId))
            .ReturnsAsync(new Category
            {
                Name = "Technology",
                Slug = "technology"
            });
        _tagRepository
            .Setup(repository => repository.GetByIdsAsync(It.IsAny<List<int>>()))
            .ReturnsAsync(new List<Tag>
            {
                new Tag
                {
                    Name = "Programming",
                    Slug = "programming"
                }
            });
        // Act
        var result = await _sut.UpdateAsync(
            newsId,
            dto,
            userId: 10,
            isAdmin: false);

        // Assert
        Assert.False(result.IsSuccess);

        _tagRepository.Verify(
            r => r.GetByIdsAsync(It.IsAny<List<int>>()),
            Times.Once);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Never);
    }
    [Fact]
    public async Task UpdateAsync_WhenImageIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        int newsId = 100;

        var dto = new UpdateNewsDto
        {
            Title = "Update News",
            Content = "Update Content",
            CategoryId = 1,
            TagIds = new List<int>(),
            ImageFiles = new List<IFormFile>
            {
                Mock.Of<IFormFile>()
            }
        };
        var news = new NewsEntity
        {
            Title = " Existing News",
            Slug = "existing news",
            Content = "Existing Content",
            WriterId = 10
        };
        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        _categoryRepository
            .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
            .ReturnsAsync(new Category
            {
                Name = "Technology",
                Slug = "technology"
            });

        _tagRepository
            .Setup(repository => repository.GetByIdsAsync(It.IsAny<List<int>>()))
            .ReturnsAsync(new List<Tag>());

        _imageValidator
            .Setup(validator => validator.IsValidAsync(It.IsAny<IFormFile>()))
            .ReturnsAsync(false);

        //Act 
        var result = await _sut.UpdateAsync(
            newsId,
            dto,
            userId: 10,
            isAdmin: false);

        // Assert
        Assert.False(result.IsSuccess);

        _imageValidator.Verify(
            v => v.IsValidAsync(It.IsAny<IFormFile>()),
            Times.Once);

        _fileService.Verify(
            f => f.SaveFileAsync(It.IsAny<IFormFile>(), "news"),
            Times.Never);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Never);
    }
    [Fact]
    public async Task UpdateAsync_WhenUserIsOwner_UpdatesNewsSuccessfully()
    {
        //Arrange
        int newsId = 100;
        int UserId = 10;
        var dto = new UpdateNewsDto
        {
            Title = "Updated News",
            Content = "Updated Content",
            CategoryId = 2
        };
        var news = new NewsEntity
        {
            Title = "Old News",
            Slug = "old-news",
            Content = "Old Content",
            WriterId = UserId,
            Status = NewsStatus.Published
        };
        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        _categoryRepository
            .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
            .ReturnsAsync(new Category
            {
                Name = "Technology",
                Slug = "technology"
            });
        _tagRepository
            .Setup(repository => repository.GetByIdsAsync(It.IsAny<List<int>>()))
            .ReturnsAsync(new List<Tag>());

        //Act 
        var result = await _sut.UpdateAsync(
            newsId,
            dto,
            UserId,
            isAdmin: false);

        //Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal("Updated News", news.Title);
        Assert.Equal("Updated Content", news.Content);
        Assert.Equal(2, news.CategoryId);

        Assert.Equal(
    NewsStatus.PendingReview,
    news.Status);

        _unitOfWork.Verify(
   unitofwork  => unitofwork.CommitAsync(),
    Times.Once);
    }
    [Fact]
    public async Task UpdateAsync_WhenAdminUpdatesNews_KeepsPreviousStatus()
    {
        // Arrange
        int newsId = 100;

        var dto = new UpdateNewsDto
        {
            Title = "Updated News",
            Content = "Updated Content",
            CategoryId = 1
        };
        var news = new NewsEntity
        {
            Title = "Old News",
            Slug = "old-news",
            Content = "Old Content",
            WriterId = 20,
            CategoryId = 2,
            Status = NewsStatus.Published
        };

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        _categoryRepository
            .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
            .ReturnsAsync(new Category
            {
                Name = "Technology",
                Slug = "technology"
            });

        _tagRepository
       .Setup(repository => repository.GetByIdsAsync(It.IsAny<List<int>>()))
       .ReturnsAsync(new List<Tag>());


        // Act
        var result = await _sut.UpdateAsync(
            newsId,
            dto,
            userId: 10,
            isAdmin: true);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        Assert.Equal("Updated News", news.Title);
        Assert.Equal("Updated Content", news.Content);
        Assert.Equal(1, news.CategoryId);

        Assert.Equal(
            NewsStatus.Published,
            news.Status);

        _unitOfWork.Verify(
            unitofwork => unitofwork.CommitAsync(),
            Times.Once);
    }
    [Fact]
    public async Task UpdateAsync_WhenNewImagesAreProvided_ReplacesOldImages()
    {
        {
            // Arrange
            int newsId = 100;
            int userId = 10;

            var firstImage = Mock.Of<IFormFile>();
            var secondImage = Mock.Of<IFormFile>();

            var dto = new UpdateNewsDto
            {
                Title = "Updated News",
                Content = "Updated Content",
                CategoryId = 1,
                ImageFiles = new List<IFormFile>
        {
            firstImage,
            secondImage
        }
            };

            var news = new NewsEntity
            {
                Title = "Old News",
                Slug = "old-news",
                Content = "Old Content",
                WriterId = userId,
                Status = NewsStatus.Published,
                NewsImages = new List<NewsImage>
        {
            new NewsImage(100, "uploads/news/old1.jpg", 0),
            new NewsImage(100, "uploads/news/old2.jpg", 1)
        }
            };

            _newsRepository
                .Setup(repository => repository.GetByIdAsync(newsId))
                .ReturnsAsync(news);

            _categoryRepository
                .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
                .ReturnsAsync(new Category
                {
                    Name = "Technology",
                    Slug = "technology"
                });

            _tagRepository
                .Setup(repository => repository.GetByIdsAsync(It.IsAny<List<int>>()))
                .ReturnsAsync(new List<Tag>());

            _imageValidator
                .Setup(validator => validator.IsValidAsync(It.IsAny<IFormFile>()))
                .ReturnsAsync(true);

            _fileService
                .SetupSequence(f => f.SaveFileAsync(
                    It.IsAny<IFormFile>(),
                    "news"))
                .ReturnsAsync("uploads/news/new1.jpg")
                .ReturnsAsync("uploads/news/new2.jpg");

            // Act
            var result = await _sut.UpdateAsync(
                newsId,
                dto,
                userId,
                isAdmin: false);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            Assert.Equal(2, news.NewsImages.Count);

            Assert.Contains(
                news.NewsImages,
                image => image.ImagePath == "uploads/news/new1.jpg");

            Assert.Contains(
                news.NewsImages,
                image => image.ImagePath == "uploads/news/new2.jpg");

            Assert.DoesNotContain(
                news.NewsImages,
                image => image.ImagePath == "uploads/news/old1.jpg");

            Assert.DoesNotContain(
                news.NewsImages,
                image => image.ImagePath == "uploads/news/old2.jpg");

            _imageValidator.Verify(
                validator => validator.IsValidAsync(It.IsAny<IFormFile>()),
                Times.Exactly(2));

            _fileService.Verify(
                f => f.SaveFileAsync(It.IsAny<IFormFile>(), "news"),
                Times.Exactly(2));

            _newsImageRepository.Verify(
                r => r.Remove(It.IsAny<NewsImage>()),
                Times.Exactly(2));

            _fileService.Verify(
                f => f.DeleteFileAsync("uploads/news/old1.jpg"),
                Times.Once);

            _fileService.Verify(
                f => f.DeleteFileAsync("uploads/news/old2.jpg"),
                Times.Once);

            _unitOfWork.Verify(
                u => u.CommitAsync(),
                Times.Once);
        }

    }
    [Fact]
    public async Task UpdateAsync_WhenNoNewImagesAreProvided_KeepsOldImages()
    {
        // Arrange
        int newsId = 100;
        int userId = 10;

        var dto = new UpdateNewsDto
        {
            Title = "Update News",
            Content = "Update Content",
            CategoryId = 1,
            ImageFiles = new List<IFormFile>()
        };
        var oldimage1 = new NewsImage(
            newsId,
            "uploads/news/old1.jpg",
            0);

        var oldimage2 = new NewsImage(
            newsId,
            "uploads/news/old2.jpg",
            1);

        var news = new NewsEntity
        {
            Title = "Old News",
            Slug = "old-news",
            Content = "Old Content",
            WriterId = userId,
            Status = NewsStatus.Published,
            NewsImages = new List<NewsImage>
            {
                oldimage1,
                oldimage2
            }
        };
        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        _categoryRepository
            .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
            .ReturnsAsync(new Category
            {
                Name = "Technology",
                Slug = "technology"

            });

        _tagRepository
            .Setup(repository => repository.GetByIdsAsync(It.IsAny<List<int>>()))
            .ReturnsAsync(new List<Tag>());

        // Act
        var result = await _sut.UpdateAsync(
            newsId,
            dto,
            userId,
            isAdmin: false);


        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        Assert.Equal(2, news.NewsImages.Count);

        Assert.Contains(oldimage1, news.NewsImages);
        Assert.Contains(oldimage2, news.NewsImages);

        _newsImageRepository.Verify(
            repository => repository.Remove(It.IsAny<NewsImage>()),
            Times.Never);

        _fileService.Verify(
            fileservice => fileservice.DeleteFileAsync(It.IsAny<string?>()),
            Times.Never);

        _fileService.Verify(
            f => f.SaveFileAsync(
                It.IsAny<IFormFile>(),
                "news"),
            Times.Never);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Once);
    }
    [Fact]
    public async Task UpdateAsync_WhenUserUpdatesPublishedNews_SendsNotificationToAdmins()
    {
        //Arrange
        int newsId = 100;
        int userId = 10;

        var dto = new UpdateNewsDto
        {
            Title = "Update News",
            Content = "Update Content",
            CategoryId = 1
        };


        var news = new NewsEntity
        {
            Title = "Old News",
            Slug = "old-news",
            Content = "Old Content",
            WriterId = userId,
            Status = NewsStatus.Published

        };
        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        _categoryRepository
    .Setup(repository => repository.GetByIdAsync(dto.CategoryId))
    .ReturnsAsync(new Category
    {
        Name = "Technology",
        Slug = "technology"
    });
        _tagRepository
    .Setup(repository => repository.GetByIdsAsync(It.IsAny<List<int>>()))
    .ReturnsAsync(new List<Tag>());

        var adminUser = new User(
            "admin",
            "admin@test.com",
            "hashed-password",
            "Admin User",
            1)
        {
            Id = 1
        };
        typeof(User)
            .GetProperty(nameof(User.Role))!
            .SetValue(adminUser, new Role
            { 
                Name = RoleNames.Admin 
            });

        _userRepository
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(
            (IReadOnlyList<User>)new List<User>
            {
                adminUser
            });

        // Act
        var result = await _sut.UpdateAsync(
            newsId,
            dto,
            userId,
            isAdmin: false);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        Assert.Equal(
            NewsStatus.PendingReview,
            news.Status);

        _userRepository.Verify(
            repository => repository.GetAllAsync(),
            Times.Once);

        _notificationService.Verify(
            n => n.CreateManyAsync(
                It.IsAny<List<int>>(),
                "خبر ویرایش‌شده برای بررسی",
                "خبر «Update News» پس از ویرایش دوباره برای بررسی ارسال شد.",
                "/admin/news/edit/0"),
            Times.Once);

        _unitOfWork.Verify(
            unitofwork => unitofwork.CommitAsync(),
            Times.Once);

    }
    [Fact]
    public async Task UpdateAsync_WhenNewsIsAlreadyPendingReview_DoesNotSendNotification()
    {
        int newsId = 100;
        int userId = 10;

        var dto = new UpdateNewsDto
        {
            Title = "Update News",
            Content = "Updated Content",
            CategoryId = 1
        };

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Old News",
            Slug = "old-news",
            Content = "Old Content",
            WriterId = userId,
            Status = NewsStatus.PendingReview
        };
        _newsRepository
    .Setup(r => r.GetByIdAsync(newsId))
    .ReturnsAsync(news);

        _categoryRepository
            .Setup(r => r.GetByIdAsync(dto.CategoryId))
            .ReturnsAsync(new Category
            {
                Name = "Technology",
                Slug = "technology"
            });
        _tagRepository
    .Setup(r => r.GetByIdsAsync(It.IsAny<List<int>>()))
    .ReturnsAsync(new List<Tag>());

        // Act
        var result = await _sut.UpdateAsync(
            newsId,
            dto,
            userId,
            isAdmin: false);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        Assert.Equal(
            NewsStatus.PendingReview,
            news.Status);

        _userRepository.Verify(
            repository => repository.GetAllAsync(),
            Times.Never);

        _notificationService.Verify(
            n => n.CreateManyAsync(
                It.IsAny<List<int>>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);

        _unitOfWork.Verify(
            unitofwork => unitofwork.CommitAsync(),
            Times.Once);

    }

    [Fact]
    public async Task UpdateAsync_WhenNoAdminsExist_DoesNotSendNotification()
    {
        // Arrange
        int newsId = 100;
        int userId = 10;

        var dto = new UpdateNewsDto
        {
            Title = "Update News",
            Content = "Updated Content",
            CategoryId = 1
        };

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Old News",
            Slug = "old-news",
            Content = "Old Content",
            WriterId = userId,
            Status = NewsStatus.Published
        };

        _newsRepository
            .Setup(r => r.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        _categoryRepository
            .Setup(r => r.GetByIdAsync(dto.CategoryId))
            .ReturnsAsync(new Category
            {
                Name = "Technology",
                Slug = "technology"
            });

        _tagRepository
            .Setup(r => r.GetByIdsAsync(It.IsAny<List<int>>()))
            .ReturnsAsync(new List<Tag>());

        _userRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync((IReadOnlyList<User>)new List<User>());

        // Act
        var result = await _sut.UpdateAsync(
            newsId,
            dto,
            userId,
            isAdmin: false);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        Assert.Equal(
            NewsStatus.PendingReview,
            news.Status);

        _userRepository.Verify(
            r => r.GetAllAsync(),
            Times.Once);

        _notificationService.Verify(
            n => n.CreateManyAsync(
                It.IsAny<List<int>>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenAdminUpdatesNews_DoesNotSendNotification()
    {
        // Arrange
        int newsId = 100;
        int userId = 10;

        var dto = new UpdateNewsDto
        {
            Title = "Update News",
            Content = "Updated Content",
            CategoryId = 1
        };

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Old News",
            Slug = "old-news",
            Content = "Old Content",
            WriterId = 20,
            Status = NewsStatus.Published
        };

        _newsRepository
            .Setup(r => r.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        _categoryRepository
            .Setup(r => r.GetByIdAsync(dto.CategoryId))
            .ReturnsAsync(new Category
            {
                Name = "Technology",
                Slug = "technology"
            });

        _tagRepository
            .Setup(r => r.GetByIdsAsync(It.IsAny<List<int>>()))
            .ReturnsAsync(new List<Tag>());

        // Act
        var result = await _sut.UpdateAsync(
            newsId,
            dto,
            userId,
            isAdmin: true);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        Assert.Equal(
            NewsStatus.Published,
            news.Status);

        _userRepository.Verify(
            r => r.GetAllAsync(),
            Times.Never);

        _notificationService.Verify(
            n => n.CreateManyAsync(
                It.IsAny<List<int>>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Once);
    }







}








