using Moq;
using RealState.Bussiness.Services.Implementations;
using RealState.Common.DTOs.Properties;
using RealState.Common.Entities;
using RealState.DataAccess.Repositories.Contracts;
using RealState.DataAccess.UnitOfWork;

namespace RealState.Tests.Services;

[TestFixture]
public class PropertyTraceServiceTests
{
    private Mock<IUnitOfWork> _mockUow;
    private Mock<IPropertyRepository> _mockPropertyRepo;
    private Mock<IPropertyImageRepository> _mockImageRepo;
    private Mock<IPropertyTraceRepository> _mockTraceRepo;

    private PropertyService _service;

    [SetUp]
    public void Setup()
    {
        _mockUow = new Mock<IUnitOfWork>();

        _mockPropertyRepo = new Mock<IPropertyRepository>();
        _mockImageRepo = new Mock<IPropertyImageRepository>();
        _mockTraceRepo = new Mock<IPropertyTraceRepository>();

        _mockUow.Setup(u => u.PropertyRepository).Returns(_mockPropertyRepo.Object);
        _mockUow.Setup(u => u.PropertyImageRepository).Returns(_mockImageRepo.Object);
        _mockUow.Setup(u => u.PropertyTraceRepository).Returns(_mockTraceRepo.Object);

        _mockUow.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _mockUow.Setup(u => u.CommitAsync()).Returns(Task.CompletedTask);
        _mockUow.Setup(u => u.RollbackAsync()).Returns(Task.CompletedTask);
        _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        _service = new PropertyService(_mockUow.Object);
    }

    [Test]
    public async Task CreateAsync_ShouldReturnTrue_WhenValid()
    {
        var dto = new CreatePropertyDTO
        {
            Name = "Casa Test",
            Address = "Calle 123",
            Price = 100000,
            CodeInternal = "TST-001",
            Year = 2024,
            CreateBy = "tester@test.com"
        };

        _mockPropertyRepo
            .Setup(r => r.AddAsync(It.IsAny<PropertyEntity>()))
            .ReturnsAsync(true);

        var result = await _service.CreateAsync(dto);

        Assert.That(result, Is.True);

        _mockPropertyRepo.Verify(r => r.AddAsync(It.IsAny<PropertyEntity>()), Times.Once);
        _mockUow.Verify(u => u.SaveChangesAsync(), Times.Once);
        _mockUow.Verify(u => u.CommitAsync(), Times.Once);
    }

    [Test]
    public async Task UpdateAsync_ShouldReturnFalse_WhenPropertyNotFound()
    {
        _mockPropertyRepo
            .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((PropertyEntity?)null);

        var dto = new UpdatePropertyDTO
        {
            IdProperty = 1,
            Name = "X"
        };

        var result = await _service.UpdateAsync(dto);

        Assert.That(result, Is.False);
        _mockUow.Verify(u => u.SaveChangesAsync(), Times.Never);
        _mockUow.Verify(u => u.CommitAsync(), Times.Never);
    }

    [Test]
    public async Task ChangePriceAsync_ShouldUpdatePrice_WhenValid()
    {
        var entity = new PropertyEntity
        {
            IdProperty = 1,
            Price = 100000
        };

        _mockPropertyRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(entity);

        _mockPropertyRepo
            .Setup(r => r.UpdateAsync(entity))
            .ReturnsAsync(true);

        var dto = new ChangePriceDTO
        {
            IdProperty = 1,
            NewPrice = 150000,
            ModifyBy = "tester@test.com"
        };

        var result = await _service.ChangePriceAsync(dto);

        Assert.That(result, Is.True);
        Assert.That(entity.Price, Is.EqualTo(150000));

        _mockPropertyRepo.Verify(r => r.UpdateAsync(entity), Times.Once);
        _mockUow.Verify(u => u.SaveChangesAsync(), Times.Once);
        _mockUow.Verify(u => u.CommitAsync(), Times.Once);
    }
}