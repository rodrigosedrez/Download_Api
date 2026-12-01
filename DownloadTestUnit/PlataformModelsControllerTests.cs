using Download.Api.Controllers;
using Download.Application.DTOs;
using Download.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Moq;
using System.Text.Json;

namespace DownloadTestUnit;

public class PlataformModelsControllerTests
{
    [Fact]
    public async Task GetAllPlataforms_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IPlataformService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetAllPlataforms(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetAllPlataforms_SemCache_RetornaOk()
    {
        var service = new Mock<IPlataformService>();
        service.Setup(s => s.GetAllPlataformsAsync()).ReturnsAsync(new List<PlataformModelsDTO>
        {
            new() { Id = 1, PlatformName = "SNES", Slug = "snes" }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetAllPlataforms(0, 10);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<PlatformResponse>(ok.Value);
        Assert.Equal(1, response.TotalPlatform);
    }

    [Fact]
    public async Task GetAllPlataforms_ComCache_RetornaContentJson()
    {
        var service = new Mock<IPlataformService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("platforms_all_0_10", "{\"TotalPlatform\":1}");
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetAllPlataforms(0, 10);

        Assert.IsType<ContentResult>(result);
    }

    [Fact]
    public async Task GetAllPlataformsByPopularity_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IPlataformService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetAllPlataformsByPopularity(0, 151);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetAllPlataformsByPopularity_SemCache_RetornaOkOrdenado()
    {
        var service = new Mock<IPlataformService>();
        service.Setup(s => s.GetAllPlataformsAsync()).ReturnsAsync(new List<PlataformModelsDTO>
        {
            new() { Id = 1, PlatformName = "NES", Count = 10 },
            new() { Id = 2, PlatformName = "SNES", Count = 50 }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetAllPlataformsByPopularity(0, 10);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<PlatformResponse>(ok.Value);
        Assert.Equal("SNES", response.paginatedPlataforms[0].PlatformName);
    }

    [Fact]
    public async Task GetAllPlataformsByPopularity_ComCache_RetornaContentJson()
    {
        var service = new Mock<IPlataformService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("platforms_pop_0_10", "{\"TotalPlatform\":1}");
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetAllPlataformsByPopularity(0, 10);

        Assert.IsType<ContentResult>(result);
    }

    [Fact]
    public async Task GetPlataformBySlug_SemCache_RetornaOk()
    {
        var service = new Mock<IPlataformService>();
        service.Setup(s => s.GetAllPlataformsAsync()).ReturnsAsync(new List<PlataformModelsDTO>
        {
            new() { Id = 1, PlatformName = "SNES", Slug = "snes" }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetPlataformBySlug("snes");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returned = Assert.IsType<PlataformModelsDTO>(ok.Value);
        Assert.Equal("snes", returned.Slug);
    }

    [Fact]
    public async Task GetPlataformBySlug_ComCache_RetornaOkDoCache()
    {
        var service = new Mock<IPlataformService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("platform_slug_snes", JsonSerializer.Serialize(new PlataformModelsDTO { Id = 1, Slug = "snes" }));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetPlataformBySlug("snes");

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetPlataformById_SemCache_RetornaOk()
    {
        var service = new Mock<IPlataformService>();
        var dto = new PlataformModelsDTO { Id = 1, PlatformName = "SNES" };
        service.Setup(s => s.GetPlataformByIdAsync(1)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetPlataformById(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetPlataformById_ComCache_RetornaOkDoCache()
    {
        var service = new Mock<IPlataformService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("platform_id_1", JsonSerializer.Serialize(new PlataformModelsDTO { Id = 1, PlatformName = "Cached" }));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetPlataformById(1);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetAllPlataformsAdm_Valido_RetornaOk()
    {
        var service = new Mock<IPlataformService>();
        service.Setup(s => s.GetAllPlataformsAsync()).ReturnsAsync(new List<PlataformModelsDTO>
        {
            new() { Id = 1, PlatformName = "SNES" }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetAllPlataformsAdm(0, 10);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetAllPlataformsAdm_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IPlataformService>();
        service.Setup(s => s.GetAllPlataformsAsync()).ReturnsAsync(new List<PlataformModelsDTO>());
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetAllPlataformsAdm(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetPlataformBySlugAdm_RetornaOk()
    {
        var service = new Mock<IPlataformService>();
        service.Setup(s => s.GetAllPlataformsAsync()).ReturnsAsync(new List<PlataformModelsDTO>
        {
            new() { Id = 1, Slug = "snes" }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetPlataformBySlugAdm("snes");

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetPlataformByIdAdm_RetornaOk()
    {
        var service = new Mock<IPlataformService>();
        var dto = new PlataformModelsDTO { Id = 1, PlatformName = "SNES" };
        service.Setup(s => s.GetPlataformByIdAsync(1)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.GetPlataformByIdAdm(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task AddPlataform_RetornaCreatedAtAction()
    {
        var service = new Mock<IPlataformService>();
        var dto = new PlataformModelsDTO { Id = 5, PlatformName = "PS1" };
        service.Setup(s => s.AddPlataformAsync(dto)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.AddPlataform(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(PlataformModelsController.GetPlataformById), created.ActionName);
    }

    [Fact]
    public async Task UpdatePlataform_IdValido_RetornaOk()
    {
        var service = new Mock<IPlataformService>();
        var dto = new PlataformModelsDTO { Id = 1, PlatformName = "PS1 Editado" };
        service.Setup(s => s.UpdatePlataformAsync(dto)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.UpdatePlataform(1, dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task UpdatePlataform_IdDiferente_RetornaBadRequest()
    {
        var service = new Mock<IPlataformService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.UpdatePlataform(2, new PlataformModelsDTO { Id = 1 });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task DeletePlataform_Existente_RetornaNoContent()
    {
        var service = new Mock<IPlataformService>();
        service.Setup(s => s.DeletePlataformAsync(1)).ReturnsAsync(new PlataformModelsDTO { Id = 1 });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.DeletePlataform(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeletePlataform_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IPlataformService>();
        service.Setup(s => s.DeletePlataformAsync(99)).ReturnsAsync((PlataformModelsDTO?)null!);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.DeletePlataform(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdateDownloadCountByPlataform_Existente_RetornaOkComCount()
    {
        var service = new Mock<IPlataformService>();
        service.Setup(s => s.IncrementDownloadCountPlataformAsync(1)).ReturnsAsync(new PlataformModelsDTO { Id = 1, Count = 15 });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.UpdateDownloadCountByPlataform(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(15, ok.Value);
    }

    [Fact]
    public async Task UpdateDownloadCountByPlataform_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IPlataformService>();
        service.Setup(s => s.IncrementDownloadCountPlataformAsync(99)).ReturnsAsync((PlataformModelsDTO?)null!);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new PlataformModelsController(service.Object, cache);

        var result = await controller.UpdateDownloadCountByPlataform(99);

        Assert.IsType<NotFoundResult>(result);
    }
}
