using Download.Api.Controllers;
using Download.Application.DTOs;
using Download.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DownloadTestUnit;

public class PublicityControllersTests
{
    [Fact]
    public async Task GetAllPublicity_PaginacaoValida_RetornaOk()
    {
        var service = new Mock<IPublicityService>();
        service.Setup(s => s.GetAllPublicityDTOAsync()).ReturnsAsync(new List<PublicityDTO>
        {
            new() { Id = 1, PublicityName = "Banner 1", PublictyId = "pub-1" }
        });

        var controller = new PublicityControllers(service.Object);

        var result = await controller.GetAllPublicity(0, 10);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetAllPublicity_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IPublicityService>();
        service.Setup(s => s.GetAllPublicityDTOAsync()).ReturnsAsync(new List<PublicityDTO>());

        var controller = new PublicityControllers(service.Object);

        var result = await controller.GetAllPublicity(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetPublicityById_Existente_RetornaOk()
    {
        var service = new Mock<IPublicityService>();
        var dto = new PublicityDTO { Id = 1, PublicityName = "Banner 1", PublictyId = "pub-1" };
        service.Setup(s => s.GetPublicityDTOByIdAsync(1)).ReturnsAsync(dto);

        var controller = new PublicityControllers(service.Object);

        var result = await controller.GetPublicityById(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetPublicityById_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IPublicityService>();
        service.Setup(s => s.GetPublicityDTOByIdAsync(99)).ReturnsAsync((PublicityDTO?)null!);

        var controller = new PublicityControllers(service.Object);

        var result = await controller.GetPublicityById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task AddPublicity_Valido_RetornaCreatedAtAction()
    {
        var service = new Mock<IPublicityService>();
        var dto = new PublicityDTO { Id = 4, PublicityName = "Novo Banner", PublictyId = "pub-4" };
        service.Setup(s => s.AddPublicityDTOAsync(dto)).ReturnsAsync(dto);

        var controller = new PublicityControllers(service.Object);

        var result = await controller.AddPublicity(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(PublicityControllers.GetPublicityById), created.ActionName);
        Assert.Equal(dto, created.Value);
    }

    [Fact]
    public async Task AddPublicity_Nulo_RetornaBadRequest()
    {
        var service = new Mock<IPublicityService>();
        var controller = new PublicityControllers(service.Object);

        var result = await controller.AddPublicity(null!);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task UpdatePublicity_IdValido_RetornaOk()
    {
        var service = new Mock<IPublicityService>();
        var dto = new PublicityDTO { Id = 1, PublicityName = "Editado", PublictyId = "pub-1" };
        service.Setup(s => s.UpdatePublicityDTOAsync(dto)).ReturnsAsync(dto);

        var controller = new PublicityControllers(service.Object);

        var result = await controller.UpdatePublicity(1, dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task UpdatePublicity_IdDiferente_RetornaBadRequest()
    {
        var service = new Mock<IPublicityService>();
        var controller = new PublicityControllers(service.Object);

        var result = await controller.UpdatePublicity(2, new PublicityDTO { Id = 1 });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task DeletePublicity_Existente_RetornaNoContent()
    {
        var service = new Mock<IPublicityService>();
        service.Setup(s => s.DeletePublicityDTOAsync(1)).ReturnsAsync(new PublicityDTO { Id = 1 });

        var controller = new PublicityControllers(service.Object);

        var result = await controller.DeletePublicity(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeletePublicity_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IPublicityService>();
        service.Setup(s => s.DeletePublicityDTOAsync(99)).ReturnsAsync((PublicityDTO?)null!);

        var controller = new PublicityControllers(service.Object);

        var result = await controller.DeletePublicity(99);

        Assert.IsType<NotFoundResult>(result);
    }
}
