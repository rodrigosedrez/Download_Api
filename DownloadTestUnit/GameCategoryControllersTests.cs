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

public class GameCategoryControllersTests
{
    [Fact]
    public async Task GetAll_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IGameCategoryService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.GetAll(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetAll_SemCache_RetornaOk()
    {
        var service = new Mock<IGameCategoryService>();
        service.Setup(s => s.GetAllGameCategoriesAsync()).ReturnsAsync(new List<GameCategoryModelDTO>
        {
            new() { Id = 1, GameCategoryModelName = "RPG", PlataformId = 1 }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.GetAll(0, 10);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<GameCategoryResponse>(ok.Value);
        Assert.Equal(1, response.TotalCategories);
    }

    [Fact]
    public async Task GetAll_ComCache_RetornaContentJson()
    {
        var service = new Mock<IGameCategoryService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("categrygame_0/10", "{\"TotalCategories\":1}");
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.GetAll(0, 10);

        var content = Assert.IsType<ContentResult>(result.Result);
        Assert.Equal("application/json", content.ContentType);
    }

    [Fact]
    public async Task GetByPlataformId_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IGameCategoryService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.GetByPlataformId(1, 0, 51);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetByPlataformId_SemCache_RetornaOkFiltrado()
    {
        var service = new Mock<IGameCategoryService>();
        service.Setup(s => s.GetAllGameCategoriesAsync()).ReturnsAsync(new List<GameCategoryModelDTO>
        {
            new() { Id = 1, GameCategoryModelName = "RPG", PlataformId = 1 },
            new() { Id = 2, GameCategoryModelName = "Ação", PlataformId = 2 }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.GetByPlataformId(1, 0, 10);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<GameCategoryResponse>(ok.Value);
        Assert.Equal(1, response.TotalCategories);
    }

    [Fact]
    public async Task GetByPlataformId_ComCache_RetornaContentJson()
    {
        var service = new Mock<IGameCategoryService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("category_plat_1_0_10", "{\"TotalCategories\":1}");
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.GetByPlataformId(1, 0, 10);

        Assert.IsType<ContentResult>(result);
    }

    [Fact]
    public async Task GetCategoryById_SemCache_RetornaOk()
    {
        var service = new Mock<IGameCategoryService>();
        var dto = new GameCategoryModelDTO { Id = 1, GameCategoryModelName = "RPG" };
        service.Setup(s => s.GetGameCategoryByIdAsync(1)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.GetCategoryById(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetCategoryById_ComCache_RetornaOkDoCache()
    {
        var service = new Mock<IGameCategoryService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("ategory_byId1", JsonSerializer.Serialize(new GameCategoryModelDTO { Id = 1, GameCategoryModelName = "Cached" }));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.GetCategoryById(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returned = Assert.IsType<GameCategoryModelDTO>(ok.Value);
        Assert.Equal("Cached", returned.GameCategoryModelName);
    }

    [Fact]
    public async Task GetAllAdm_Valido_RetornaOk()
    {
        var service = new Mock<IGameCategoryService>();
        service.Setup(s => s.GetAllGameCategoriesAsync()).ReturnsAsync(new List<GameCategoryModelDTO>
        {
            new() { Id = 1, GameCategoryModelName = "RPG" }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.GetAllAdm(0, 10);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetAllAdm_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IGameCategoryService>();
        service.Setup(s => s.GetAllGameCategoriesAsync()).ReturnsAsync(new List<GameCategoryModelDTO>());
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.GetAllAdm(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetByPlataformIdAdm_Valido_RetornaOk()
    {
        var service = new Mock<IGameCategoryService>();
        service.Setup(s => s.GetAllGameCategoriesAsync()).ReturnsAsync(new List<GameCategoryModelDTO>
        {
            new() { Id = 1, GameCategoryModelName = "RPG", PlataformId = 1 }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.GetByPlataformIdAdm(1, 0, 10);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetByPlataformIdAdm_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IGameCategoryService>();
        service.Setup(s => s.GetAllGameCategoriesAsync()).ReturnsAsync(new List<GameCategoryModelDTO>());
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.GetByPlataformIdAdm(1, -1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetCategoryByIdAdm_RetornaOk()
    {
        var service = new Mock<IGameCategoryService>();
        var dto = new GameCategoryModelDTO { Id = 1, GameCategoryModelName = "RPG" };
        service.Setup(s => s.GetGameCategoryByIdAsync(1)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.GetCategoryByIdAdm(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task AddCategory_RetornaCreatedAtAction()
    {
        var service = new Mock<IGameCategoryService>();
        var dto = new GameCategoryModelDTO { Id = 5, GameCategoryModelName = "Aventura" };
        service.Setup(s => s.AddGameCategoryAsync(dto)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.AddCategory(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(GameCategoryControllers.GetCategoryById), created.ActionName);
    }

    [Fact]
    public async Task UpdateCategory_RetornaOk()
    {
        var service = new Mock<IGameCategoryService>();
        var dto = new GameCategoryModelDTO { Id = 1, GameCategoryModelName = "Editada" };
        service.Setup(s => s.UpdateGameCategoryAsync(dto)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.UpdateCategory(1, dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task DeteleCategory_RetornaNoContent()
    {
        var service = new Mock<IGameCategoryService>();
        service.Setup(s => s.DeleteGameCategoryAsync(1)).ReturnsAsync(new GameCategoryModelDTO { Id = 1 });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameCategoryControllers(service.Object, cache);

        var result = await controller.DeteleCategory(1);

        Assert.IsType<NoContentResult>(result);
    }
}
