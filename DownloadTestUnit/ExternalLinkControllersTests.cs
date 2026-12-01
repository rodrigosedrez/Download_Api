using Download.Api.Controllers;
using Download.Application.DTOs;
using Download.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DownloadTestUnit;

public class ExternalLinkControllersTests
{
    [Fact]
    public async Task GetAllLinks_PaginacaoValida_RetornaOk()
    {
        var service = new Mock<IExternalLinksService>();
        service.Setup(s => s.GetAllExternalLinksAsync()).ReturnsAsync(new List<ExternalLinksModelDTO>
        {
            new() { Id = 1, ExternalLinkName = "Site 1", ExternalLinkUrl = "https://site1.com" },
            new() { Id = 2, ExternalLinkName = "Site 2", ExternalLinkUrl = "https://site2.com" }
        });

        var controller = new ExternalLinkControllers(service.Object);

        var result = await controller.GetAllLinks(0, 10);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetAllLinks_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IExternalLinksService>();
        service.Setup(s => s.GetAllExternalLinksAsync()).ReturnsAsync(new List<ExternalLinksModelDTO>
        {
            new() { Id = 1, ExternalLinkName = "Site 1", ExternalLinkUrl = "https://site1.com" }
        });

        var controller = new ExternalLinkControllers(service.Object);

        var result = await controller.GetAllLinks(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetLinkById_Existente_RetornaOk()
    {
        var service = new Mock<IExternalLinksService>();
        var dto = new ExternalLinksModelDTO { Id = 1, ExternalLinkName = "Site 1", ExternalLinkUrl = "https://site1.com" };
        service.Setup(s => s.GetExternalLinkByIdAsync(1)).ReturnsAsync(dto);

        var controller = new ExternalLinkControllers(service.Object);

        var result = await controller.GetLinkById(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetLinkById_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IExternalLinksService>();
        service.Setup(s => s.GetExternalLinkByIdAsync(99)).ReturnsAsync((ExternalLinksModelDTO?)null!);

        var controller = new ExternalLinkControllers(service.Object);

        var result = await controller.GetLinkById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task AddLink_Valido_RetornaCreatedAtAction()
    {
        var service = new Mock<IExternalLinksService>();
        var dto = new ExternalLinksModelDTO { Id = 5, ExternalLinkName = "Novo", ExternalLinkUrl = "https://novo.com" };
        service.Setup(s => s.AddExternalLinkAsync(dto)).ReturnsAsync(dto);

        var controller = new ExternalLinkControllers(service.Object);

        var result = await controller.AddLink(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(ExternalLinkControllers.GetLinkById), created.ActionName);
        Assert.Equal(dto, created.Value);
    }

    [Fact]
    public async Task AddLink_Nulo_RetornaBadRequest()
    {
        var service = new Mock<IExternalLinksService>();
        var controller = new ExternalLinkControllers(service.Object);

        var result = await controller.AddLink(null!);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task UpdateLink_Valido_RetornaOk()
    {
        var service = new Mock<IExternalLinksService>();
        var dto = new ExternalLinksModelDTO { Id = 1, ExternalLinkName = "Editado", ExternalLinkUrl = "https://editado.com" };
        service.Setup(s => s.UpdateExternalLinkAsync(dto)).ReturnsAsync(dto);

        var controller = new ExternalLinkControllers(service.Object);

        var result = await controller.UpdateLink(1, dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task DeleteLink_Existente_RetornaOk()
    {
        var service = new Mock<IExternalLinksService>();
        var dto = new ExternalLinksModelDTO { Id = 1, ExternalLinkName = "Site 1" };
        service.Setup(s => s.DeleteExternalLinkAsync(1)).ReturnsAsync(dto);

        var controller = new ExternalLinkControllers(service.Object);

        var result = await controller.DeleteLink(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task DeleteLink_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IExternalLinksService>();
        service.Setup(s => s.DeleteExternalLinkAsync(99)).ReturnsAsync((ExternalLinksModelDTO?)null!);

        var controller = new ExternalLinkControllers(service.Object);

        var result = await controller.DeleteLink(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }
}
