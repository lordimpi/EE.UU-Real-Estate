using Microsoft.AspNetCore.Http;
using Moq;
using RealState.Bussiness.Services.Implementations;
using RealState.Common.Configurations;
using RealState.Common.DTOs.PropertyImages;
using RealState.Common.Entities;
using RealState.Common.IOptionPattern;
using RealState.Common.Utilities.Files.Azure;
using RealState.Common.Utilities.Files.Local;
using RealState.DataAccess.Repositories.Contracts;
using RealState.DataAccess.UnitOfWork;

namespace RealState.Tests.Services;

[TestFixture]
public class PropertyImageServiceTests
{
    private Mock<IUnitOfWork> _mockUow;
    private Mock<IPropertyRepository> _mockPropertyRepo;
    private Mock<IPropertyImageRepository> _mockImageRepo;
    private Mock<IPropertyTraceRepository> _mockTraceRepo;

    private Mock<IAlmacenadorArchivosLocal> _mockLocal;
    private Mock<IAlmacenadorArchivosAzure> _mockAzure;
    private Mock<IGenericOptionsService<FileConfiguration>> _mockOptions;

    private PropertyImageService _service;

    [SetUp]
    public void Setup()
    {
        _mockUow = new Mock<IUnitOfWork>();

        _mockPropertyRepo = new Mock<IPropertyRepository>();
        _mockImageRepo = new Mock<IPropertyImageRepository>();
        _mockTraceRepo = new Mock<IPropertyTraceRepository>();
        _mockLocal = new Mock<IAlmacenadorArchivosLocal>();
        _mockAzure = new Mock<IAlmacenadorArchivosAzure>();
        _mockOptions = new Mock<IGenericOptionsService<FileConfiguration>>();

        _mockUow.Setup(u => u.PropertyRepository).Returns(_mockPropertyRepo.Object);
        _mockUow.Setup(u => u.PropertyImageRepository).Returns(_mockImageRepo.Object);
        _mockUow.Setup(u => u.PropertyTraceRepository).Returns(_mockTraceRepo.Object);

        _mockUow.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _mockUow.Setup(u => u.CommitAsync()).Returns(Task.CompletedTask);
        _mockUow.Setup(u => u.RollbackAsync()).Returns(Task.CompletedTask);
        _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        _mockOptions.Setup(o => o.GetSnapshotOptions())
            .Returns(new FileConfiguration { Blob = "false" });

        _mockLocal.Setup(f => f.Almacenar(It.IsAny<string>(), It.IsAny<IFormFile>()))
                  .ReturnsAsync("stored/test.png");

        _service = new PropertyImageService(
            _mockUow.Object,
            _mockLocal.Object,
            _mockAzure.Object,
            _mockOptions.Object
        );
    }

    private IFormFile CreateFakeFormFile(string fileName)
    {
        var content = "fake content";
        var bytes = System.Text.Encoding.UTF8.GetBytes(content);
        var stream = new MemoryStream(bytes);

        return new FormFile(stream, 0, bytes.Length, "file", fileName);
    }

    [Test]
    public async Task AddImageAsync_ShouldReturnTrue_WhenSuccess()
    {
        var dto = new AddImageDTO
        {
            IdProperty = 1,
            File = CreateFakeFormFile("img1.jpg"),
            Order = 1,
            CreatedBy = "tester@test.com"
        };

        _mockImageRepo
            .Setup(r => r.AddAsync(It.IsAny<PropertyImageEntity>()))
            .ReturnsAsync(true);

        var result = await _service.AddImageAsync(dto);

        Assert.That(result, Is.True);
        _mockImageRepo.Verify(r => r.AddAsync(It.IsAny<PropertyImageEntity>()), Times.Once);
        _mockUow.Verify(u => u.SaveChangesAsync(), Times.Once);
        _mockUow.Verify(u => u.CommitAsync(), Times.Once);
    }

    [Test]
    public async Task DeleteAsync_ShouldReturnFalse_WhenImageNotFound()
    {
        _mockImageRepo
            .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((PropertyImageEntity?)null);

        var result = await _service.DeleteAsync(99);

        Assert.That(result, Is.False);
        _mockUow.Verify(u => u.SaveChangesAsync(), Times.Never);
        _mockUow.Verify(u => u.CommitAsync(), Times.Never);
    }
}
