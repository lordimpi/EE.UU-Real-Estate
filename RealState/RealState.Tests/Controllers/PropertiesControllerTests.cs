using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Logging;
using Moq;
using RealState.Bussiness.Services.Contracts;
using RealState.Common.Configurations;
using RealState.Common.DTOs.Properties;
using RealState.Common.Entities;
using RealState.Common.IOptionPattern;
using RealState.Common.Utilities.Files.Azure;
using RealState.Tests.TestHelpers;
using RealState.WebAPI.Controllers;
using RealState.WebAPI.Models;

namespace RealState.Tests.Controllers;

[TestFixture]
public class PropertiesControllerTests
{
    private Mock<IPropertyService> _mockService;
    private Mock<ILogger<PropertiesController>> _mockLogger;
    private Mock<IAlmacenadorArchivosAzure> _mockAzure;
    private Mock<IGenericOptionsService<FileConfiguration>> _mockOptions;
    private Mock<IWebHostEnvironment> _mockEnv;
    private Mock<UserManager<OwnerEntity>> _mockUserManager;
    private Mock<IOutputCacheStore> _mockCache;

    private PropertiesController _controller;

    [SetUp]
    public void Setup()
    {
        _mockService = new Mock<IPropertyService>();
        _mockLogger = new Mock<ILogger<PropertiesController>>();
        _mockAzure = new Mock<IAlmacenadorArchivosAzure>();
        _mockOptions = new Mock<IGenericOptionsService<FileConfiguration>>();
        _mockEnv = new Mock<IWebHostEnvironment>();
        _mockUserManager = FakeUserManager.Create();
        _mockCache = new Mock<IOutputCacheStore>();

        _mockOptions.Setup(o => o.GetSnapshotOptions()).Returns(new FileConfiguration
        {
            Blob = "false"
        });

        _controller = new PropertiesController(
            _mockService.Object,
            _mockLogger.Object,
            _mockAzure.Object,
            _mockOptions.Object,
            _mockEnv.Object,
            _mockUserManager.Object,
            _mockCache.Object
        );
    }

    [Test]
    public async Task GetById_ShouldReturnNotFound_WhenPropertyDoesNotExist()
    {
        _mockService.Setup(s => s.GetByIdAsync(1))
                    .ReturnsAsync((PropertyDTO)null!);

        var result = await _controller.GetById(1);

        Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task GetById_ShouldReturnOk_WhenPropertyExists()
    {
        var dto = new PropertyDTO
        {
            IdProperty = 1,
            Name = "Test House",
            Images = new List<Common.DTOs.PropertyImages.PropertyImageDTO>()
        };

        _mockService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(dto);

        var result = await _controller.GetById(1) as OkObjectResult;

        Assert.That(result, Is.Not.Null);
        var response = result.Value as ApiResponse<PropertyDTO>;
        Assert.That(response, Is.Not.Null);
        Assert.That(response.Success, Is.True);
        Assert.That(response.Data!.IdProperty, Is.EqualTo(1));
    }

    [Test]
    public async Task Create_ShouldReturnBadRequest_WhenModelInvalid()
    {
        _controller.ModelState.AddModelError("Name", "Required");

        var dto = new CreatePropertyDTO();

        var result = await _controller.Create(dto);

        Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Create_ShouldReturnOk_WhenCreatedSuccessfully()
    {
        var dto = new CreatePropertyDTO { Name = "New House" };

        _mockUserManager.Setup(x => x.GetUserId(It.IsAny<System.Security.Claims.ClaimsPrincipal>()))
                        .Returns("user123");

        _mockService.Setup(s => s.CreateAsync(dto)).ReturnsAsync(true);

        var result = await _controller.Create(dto) as OkObjectResult;

        Assert.That(result, Is.Not.Null);
        var response = result.Value as ApiResponse<string>;
        Assert.That(response!.Success, Is.True);
    }
}