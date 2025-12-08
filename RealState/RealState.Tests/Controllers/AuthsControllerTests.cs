using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RealState.Bussiness.Services.Auth;
using RealState.Common.Configurations;
using RealState.Common.DTOs.Auths;
using RealState.Common.DTOs.Owners;
using RealState.Common.Entities;
using RealState.Common.IOptionPattern;
using RealState.Common.Utilities.Files.Azure;
using RealState.Common.Utilities.Files.Local;
using RealState.DataAccess.Data;
using RealState.Tests.TestHelpers;
using RealState.WebAPI.Controllers;
using RealState.WebAPI.Models;

namespace RealState.Tests.Controllers;

[TestFixture]
public class AuthsControllerTests
{
    private Mock<UserManager<OwnerEntity>> _mockUserManager;
    private Mock<ITokenService> _mockTokenService;
    private Mock<ILogger<AuthsController>> _mockLogger;
    private Mock<IAlmacenadorArchivosLocal> _mockLocalStorage;
    private Mock<IAlmacenadorArchivosAzure> _mockAzureStorage;
    private Mock<IGenericOptionsService<FileConfiguration>> _mockOptions;

    private AppDbContext _context;
    private AuthsController _controller;

    [SetUp]
    public void Setup()
    {
        _mockUserManager = FakeUserManager.Create();
        _mockTokenService = new Mock<ITokenService>();
        _mockLogger = new Mock<ILogger<AuthsController>>();
        _mockLocalStorage = new Mock<IAlmacenadorArchivosLocal>();
        _mockAzureStorage = new Mock<IAlmacenadorArchivosAzure>();
        _mockOptions = new Mock<IGenericOptionsService<FileConfiguration>>();

        _mockOptions.Setup(o => o.GetSnapshotOptions())
                    .Returns(new FileConfiguration { Blob = "false" });

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("AuthTestsDB")
            .Options;

        _context = new AppDbContext(options);

        _controller = new AuthsController(
            _mockUserManager.Object,
            _mockTokenService.Object,
            _context,
            _mockLogger.Object,
            _mockLocalStorage.Object,
            _mockAzureStorage.Object,
            _mockOptions.Object
        );
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    [Test]
    public async Task Register_ShouldReturnBadRequest_WhenModelInvalid()
    {
        _controller.ModelState.AddModelError("Email", "Required");

        var dto = new RegisterDTO();

        var result = await _controller.Register(dto);

        Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Register_ShouldReturnOk_WhenUserCreated()
    {
        var dto = new RegisterDTO
        {
            Email = "test@mail.com",
            Password = "123456",
            Name = "Test",
            LastName = "User"
        };

        _mockUserManager.Setup(m => m.CreateAsync(It.IsAny<OwnerEntity>(), dto.Password))
                        .ReturnsAsync(IdentityResult.Success);

        var result = await _controller.Register(dto) as OkObjectResult;

        Assert.That(result, Is.Not.Null);
        var response = result.Value as ApiResponse<string>;
        Assert.That(response!.Success, Is.True);
    }

    [Test]
    public async Task Login_ShouldReturnUnauthorized_WhenUserNotFound()
    {
        var dto = new LoginDTO { Email = "none@mail.com", Password = "123" };

        _mockUserManager.Setup(x => x.FindByEmailAsync(dto.Email))
                        .ReturnsAsync((OwnerEntity)null!);

        var result = await _controller.Login(dto);

        Assert.That(result, Is.TypeOf<UnauthorizedObjectResult>());
    }

    [Test]
    public async Task Login_ShouldReturnUnauthorized_WhenPasswordInvalid()
    {
        var dto = new LoginDTO { Email = "test@mail.com", Password = "wrong" };
        var fakeUser = new OwnerEntity { Email = dto.Email };

        _mockUserManager.Setup(x => x.FindByEmailAsync(dto.Email))
                        .ReturnsAsync(fakeUser);

        _mockUserManager.Setup(x => x.CheckPasswordAsync(fakeUser, dto.Password))
                        .ReturnsAsync(false);

        var result = await _controller.Login(dto);

        Assert.That(result, Is.TypeOf<UnauthorizedObjectResult>());
    }

    [Test]
    public async Task Login_ShouldReturnOk_WhenCredentialsValid()
    {
        var dto = new LoginDTO { Email = "test@mail.com", Password = "123456" };
        var fakeUser = new OwnerEntity { Id = "u1", Email = dto.Email };

        _mockUserManager.Setup(x => x.FindByEmailAsync(dto.Email))
                        .ReturnsAsync(fakeUser);

        _mockUserManager.Setup(x => x.CheckPasswordAsync(fakeUser, dto.Password))
                        .ReturnsAsync(true);

        _mockTokenService.Setup(t => t.GenerateTokens(fakeUser))
                         .ReturnsAsync(("token123", new RefreshToken { Token = "ref123", UserId = "u1" }));

        var result = await _controller.Login(dto) as OkObjectResult;

        Assert.That(result, Is.Not.Null);
        var response = result.Value as ApiResponse<LoginResponseDTO>;
        Assert.That(response!.Data!.AccessToken, Is.EqualTo("token123"));
    }

    [Test]
    public async Task Refresh_ShouldReturnUnauthorized_WhenTokenNotFound()
    {
        var dto = new RefreshRequestDTO { RefreshToken = "invalid" };

        var result = await _controller.RefreshToken(dto);

        Assert.That(result, Is.TypeOf<UnauthorizedObjectResult>());
    }

    [Test]
    public async Task Logout_ShouldReturnNotFound_WhenTokenDoesNotExist()
    {
        var dto = new RefreshRequestDTO { RefreshToken = "notfound" };

        var result = await _controller.Logout(dto);

        Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
    }
}