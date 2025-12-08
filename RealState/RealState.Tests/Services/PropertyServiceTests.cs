using Moq;
using RealState.Bussiness.Services.Implementations;
using RealState.Common.DTOs.Properties;
using RealState.Common.Entities;
using RealState.DataAccess.Repositories.Contracts;
using RealState.DataAccess.UnitOfWork;

namespace RealState.Tests.Services;

[TestFixture]
public class PropertyServiceTests
{
    private Mock<IUnitOfWork> _mockUow;
    private Mock<IPropertyRepository> _mockRepo;
    private PropertyService _service;

    [SetUp]
    public void Setup()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _mockRepo = new Mock<IPropertyRepository>();

        _mockUow.Setup(u => u.PropertyRepository).Returns(_mockRepo.Object);
        _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        _service = new PropertyService(_mockUow.Object);
    }

    [Test]
    public async Task CreateAsync_ShouldCreateProperty_WhenValid()
    {
        // Arrange
        var dto = new CreatePropertyDTO
        {
            Name = "Casa Test",
            Address = "Calle 123",
            Price = 100000,
            CodeInternal = "TST-001",
            Year = 2024,
            CreateBy = "user@test.com"
        };

        _mockRepo
            .Setup(r => r.AddAsync(It.IsAny<PropertyEntity>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.That(result, Is.True);

        _mockRepo.Verify(r => r.AddAsync(It.IsAny<PropertyEntity>()), Times.Once);
        _mockUow.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task UpdateAsync_ShouldReturnFalse_WhenPropertyDoesNotExist()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                 .ReturnsAsync((PropertyEntity?)null);

        var dto = new UpdatePropertyDTO { IdProperty = 1 };

        var result = await _service.UpdateAsync(dto);

        Assert.That(result, Is.False);
    }

    [Test]
    public async Task ChangePriceAsync_ShouldUpdatePrice_WhenValid()
    {
        // Arrange
        var entity = new PropertyEntity { IdProperty = 1, Price = 100000 };

        _mockRepo.Setup(r => r.GetByIdAsync(1))
                 .ReturnsAsync(entity);

        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<PropertyEntity>()))
                 .ReturnsAsync(true);

        var dto = new ChangePriceDTO
        {
            IdProperty = 1,
            NewPrice = 150000,
            ModifyBy = "tester@test.com"
        };

        // Act
        var result = await _service.ChangePriceAsync(dto);

        // Assert
        Assert.That(result, Is.True);
        Assert.That(entity.Price, Is.EqualTo(150000));
    }
}
