using Moq;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.Interfaces;
using NewsPortal.Application.Repositories;
using NewsPortal.Application.Service.News;
using NewsPortal.Domain.Entities;


namespace NewsPortal.Application.Tests.Services;

public abstract class NewsServiceTestBase
{
    protected readonly Mock<INewsRepository> _newsRepository = new();
    protected readonly Mock<ICategoryRepository> _categoryRepository = new();
    protected readonly Mock<ICityRepository> _cityRepository = new();
    protected readonly Mock<ITagRepository> _tagRepository = new();
    protected readonly Mock<IUnitOfWork> _unitOfWork = new();
    protected readonly Mock<IFileService> _fileService = new();
    protected readonly Mock<IImageValidator> _imageValidator = new();
    protected readonly Mock<ISlugService> _slugService = new();
    protected readonly Mock<INewsImageRepository> _newsImageRepository = new();
    protected readonly Mock<INotificationService> _notificationService = new();
    protected readonly Mock<IUserRepository> _userRepository = new();

    protected readonly NewsService _sut;

    protected NewsServiceTestBase()
    {
        _tagRepository
            .Setup(repository => repository.GetByIdsAsync(It.IsAny<List<int>>()))
            .ReturnsAsync(new List<Tag>());

        _userRepository
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync((IReadOnlyList<User>)new List<User>());

        _sut = new NewsService(
            _newsRepository.Object,
            _categoryRepository.Object,
            _cityRepository.Object,
            _tagRepository.Object,
            _unitOfWork.Object,
            _fileService.Object,
            _imageValidator.Object,
            _slugService.Object,
            _newsImageRepository.Object,
            _notificationService.Object,
            _userRepository.Object);
    }
}