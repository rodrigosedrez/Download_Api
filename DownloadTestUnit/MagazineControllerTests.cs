using Download.Api.Controllers;
using Download.Application.DTOs;
using Download.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DownloadTestUnit;

public class MagazineControllerTests
{
    [Fact]
    public async Task GetAllMagazines_PaginacaoValida_RetornaOk()
    {
        var service = new Mock<IMagazineService>();
        service.Setup(s => s.GetAllMagazinesAsync()).ReturnsAsync(new List<MagazineModelDTO>
        {
            new() { Id = 1, MagazineName = "Ação Games", MagazineDescription = "Desc", MagazineUrl = "https://url.com" }
        });

        var controller = new MagazineController(service.Object);

        var result = await controller.GetAllMagazines(0, 10);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetAllMagazines_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IMagazineService>();
        service.Setup(s => s.GetAllMagazinesAsync()).ReturnsAsync(new List<MagazineModelDTO>());

        var controller = new MagazineController(service.Object);

        var result = await controller.GetAllMagazines(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetMagazine_RetornaOk()
    {
        var service = new Mock<IMagazineService>();
        var dto = new MagazineModelDTO { Id = 1, MagazineName = "SuperGamePower" };
        service.Setup(s => s.GetMagazineByIdAsync(1)).ReturnsAsync(dto);

        var controller = new MagazineController(service.Object);

        var result = await controller.GetMagazine(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task AddMagazine_Valido_RetornaCreatedAtAction()
    {
        var service = new Mock<IMagazineService>();
        var dto = new MagazineModelDTO { Id = 3, MagazineName = "Nintendo World" };
        service.Setup(s => s.AddMagazineAsync(dto)).ReturnsAsync(dto);

        var controller = new MagazineController(service.Object);

        var result = await controller.AddMagazine(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(MagazineController.GetMagazine), created.ActionName);
        Assert.Equal(dto, created.Value);
    }

    [Fact]
    public async Task UpdateMagazine_Valido_RetornaOk()
    {
        var service = new Mock<IMagazineService>();
        var dto = new MagazineModelDTO { Id = 1, MagazineName = "Atualizada" };
        service.Setup(s => s.UpdateMagazineAsync(dto)).ReturnsAsync(dto);

        var controller = new MagazineController(service.Object);

        var result = await controller.UpdateMagazine(1, dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task DeleteMagazine_RetornaNoContent()
    {
        var service = new Mock<IMagazineService>();
        service.Setup(s => s.DeleteMagazineAsync(1)).ReturnsAsync(new MagazineModelDTO { Id = 1 });

        var controller = new MagazineController(service.Object);

        var result = await controller.DeleteMagazine(1);

        Assert.IsType<NoContentResult>(result);
    }
}
