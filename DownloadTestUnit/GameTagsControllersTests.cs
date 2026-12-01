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

public class GameTagsControllersTests
{
    [Fact]
    public async Task GetAllGameTag_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IGameTagsService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.GetAllGameTag(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetAllGameTag_SemCache_RetornaOk()
    {
        var service = new Mock<IGameTagsService>();
        service.Setup(s => s.GetAllGameTagsAsync()).ReturnsAsync(new List<GameTagModelDTO>
        {
            new() { Id = 1, TagName = "Classic", Slug = "classic", RequestCount = 5 }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.GetAllGameTag(0, 10);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<GameTagRespose>(ok.Value);
        Assert.Equal(1, response.TotalGameTags);
    }

    [Fact]
    public async Task GetAllGameTag_ComCache_RetornaContentJson()
    {
        var service = new Mock<IGameTagsService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("GameTags_0_10", "{\"TotalGameTags\":1}");
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.GetAllGameTag(0, 10);

        Assert.IsType<ContentResult>(result.Result);
    }

    [Fact]
    public async Task GetGameTagBySlug_Existente_RetornaOk()
    {
        var service = new Mock<IGameTagsService>();
        var dto = new GameTagModelDTO { Id = 1, TagName = "Classic", Slug = "classic" };
        service.Setup(s => s.GetGameTagBySlugAsync("classic")).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.GetGameTagBySlug("classic");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetGameTagBySlug_ComCache_RetornaOkDoCache()
    {
        var service = new Mock<IGameTagsService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("GameTag_classic", JsonSerializer.Serialize(new GameTagModelDTO { Id = 1, TagName = "Cached", Slug = "classic" }));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.GetGameTagBySlug("classic");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returned = Assert.IsType<GameTagModelDTO>(ok.Value);
        Assert.Equal("Cached", returned.TagName);
    }

    [Fact]
    public async Task GetGameTagBySlug_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IGameTagsService>();
        service.Setup(s => s.GetGameTagBySlugAsync("nope")).ReturnsAsync((GameTagModelDTO?)null!);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.GetGameTagBySlug("nope");

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task UpdateDownloadCount_Existente_RetornaOkComRequestCount()
    {
        var service = new Mock<IGameTagsService>();
        service.Setup(s => s.IncrementRequestCountAsync(1)).ReturnsAsync(new GameTagModelDTO { Id = 1, RequestCount = 42 });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.UpdateDownloadCount(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(42, ok.Value);
    }

    [Fact]
    public async Task UpdateDownloadCount_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IGameTagsService>();
        service.Setup(s => s.IncrementRequestCountAsync(99)).ReturnsAsync((GameTagModelDTO?)null);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.UpdateDownloadCount(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetAllGameTagsAdm_Valido_RetornaOk()
    {
        var service = new Mock<IGameTagsService>();
        service.Setup(s => s.GetAllGameTagsAsync()).ReturnsAsync(new List<GameTagModelDTO>
        {
            new() { Id = 1, TagName = "Classic", RequestCount = 1 }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.GetAllGameTagsAdm(0, 10);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetAllGameTagsAdm_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IGameTagsService>();
        service.Setup(s => s.GetAllGameTagsAsync()).ReturnsAsync(new List<GameTagModelDTO>());
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.GetAllGameTagsAdm(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetGame_Existente_RetornaOk()
    {
        var service = new Mock<IGameTagsService>();
        var dto = new GameTagModelDTO { Id = 1, TagName = "Classic" };
        service.Setup(s => s.GetGameTagByIdAsync(1)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.GetGame(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetGame_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IGameTagsService>();
        service.Setup(s => s.GetGameTagByIdAsync(99)).ReturnsAsync((GameTagModelDTO?)null!);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.GetGame(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetGameBySlug_Existente_RetornaOk()
    {
        var service = new Mock<IGameTagsService>();
        var dto = new GameTagModelDTO { Id = 1, Slug = "classic" };
        service.Setup(s => s.GetGameTagBySlugAsync("classic")).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.GetGameBySlug("classic");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetGameBySlug_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IGameTagsService>();
        service.Setup(s => s.GetGameTagBySlugAsync("nope")).ReturnsAsync((GameTagModelDTO?)null!);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.GetGameBySlug("nope");

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task UpdateGameTag_IdValido_RetornaOk()
    {
        var service = new Mock<IGameTagsService>();
        var dto = new GameTagModelDTO { Id = 1, TagName = "Atualizada" };
        service.Setup(s => s.UpdateGameTagAsync(dto)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.UpdateGameTag(1, dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task UpdateGameTag_IdDiferente_RetornaBadRequest()
    {
        var service = new Mock<IGameTagsService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.UpdateGameTag(2, new GameTagModelDTO { Id = 1 });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task AddGameTag_Valido_RetornaCreatedAtAction()
    {
        var service = new Mock<IGameTagsService>();
        var dto = new GameTagModelDTO { Id = 7, TagName = "Retro" };
        service.Setup(s => s.AddGameTagAsync(dto)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.AddGameTag(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(GameTagsControllers.GetGame), created.ActionName);
    }

    [Fact]
    public async Task AddGameTag_QuandoLancaExcecao_RetornaBadRequest()
    {
        var service = new Mock<IGameTagsService>();
        service.Setup(s => s.AddGameTagAsync(It.IsAny<GameTagModelDTO>())).ThrowsAsync(new Exception("Erro"));
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.AddGameTag(new GameTagModelDTO());

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task DeleteGameTag_Existente_RetornaNoContent()
    {
        var service = new Mock<IGameTagsService>();
        service.Setup(s => s.GetGameTagByIdAsync(1)).ReturnsAsync(new GameTagModelDTO { Id = 1 });
        service.Setup(s => s.DeleteGameTagAsync(1)).ReturnsAsync(new GameTagModelDTO { Id = 1 });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.DeleteGameTag(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteGameTag_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IGameTagsService>();
        service.Setup(s => s.GetGameTagByIdAsync(99)).ReturnsAsync((GameTagModelDTO?)null!);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameTagsControllers(service.Object, cache);

        var result = await controller.DeleteGameTag(99);

        Assert.IsType<NotFoundResult>(result);
    }
}
