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

public class GameModelControllersTests
{
    [Fact]
    public async Task GetAllGames_PaginacaoInvalida_RetornaBadRequest()
    {
        var gameService = new Mock<IGameModelService>();
        var catService = new Mock<IGameCategoryService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameModelControllers(gameService.Object, catService.Object, cache);

        var result = await controller.GetAllGames(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetAllGames_SemCache_RetornaOkOrdenado()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>
        {
            new() { Id = 1, GameName = "Zelda" },
            new() { Id = 2, GameName = "Chrono Trigger" }
        });
        var catService = new Mock<IGameCategoryService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new GameModelControllers(gameService.Object, catService.Object, cache);

        var result = await controller.GetAllGames(0, 10);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<GamesRespose>(ok.Value);
        Assert.Equal(2, response.TotalGames);
        Assert.Equal("Chrono Trigger", response.paginatedGames[0].GameName);
    }

    [Fact]
    public async Task GetAllGames_ComCache_RetornaContentJson()
    {
        var gameService = new Mock<IGameModelService>();
        var catService = new Mock<IGameCategoryService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("game_0/10", "{\"TotalGames\":1}");
        var controller = new GameModelControllers(gameService.Object, catService.Object, cache);

        var result = await controller.GetAllGames(0, 10);

        Assert.IsType<ContentResult>(result.Result);
    }

    [Fact]
    public async Task GetGamesByCategory_PaginacaoInvalida_RetornaBadRequest()
    {
        var controller = new GameModelControllers(
            new Mock<IGameModelService>().Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategory(1, 2, -1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetGamesByCategory_SemJogos_RetornaNotFound()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>());
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategory(1, 2, 0, 10);

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetGamesByCategory_ComJogos_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>
        {
            new() { Id = 1, GameName = "Mario", PlataformId = 1, GameCategoryModelIds = new List<int> { 2 } }
        });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategory(1, 2, 0, 10);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<GamesRespose>(ok.Value);
        Assert.Equal(1, response.TotalGames);
    }

    [Fact]
    public async Task GetGamesByCategoryByInicial_PaginacaoInvalida_RetornaBadRequest()
    {
        var controller = new GameModelControllers(
            new Mock<IGameModelService>().Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategoryByInicial("M", 1, 2, -1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetGamesByCategoryByInicial_SemJogos_RetornaNotFound()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>());
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategoryByInicial("M", 1, 2, 0, 10);

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetGamesByCategoryByInicial_ComJogos_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>
        {
            new() { Id = 1, GameName = "Mario", PlataformId = 1, GameCategoryModelIds = new List<int> { 2 } },
            new() { Id = 2, GameName = "Zelda", PlataformId = 1, GameCategoryModelIds = new List<int> { 2 } }
        });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategoryByInicial("M", 1, 2, 0, 10);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<GamesRespose>(ok.Value);
        Assert.Equal(1, response.TotalGames);
    }

    [Fact]
    public async Task GetGameByPlataformAndSlug_Existente_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetGameByPlataformAndSlugAsync(1, "mario"))
            .ReturnsAsync(new GameModelDTO { Id = 1, GameName = "Mario", Slug = "mario", PlataformId = 1 });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGameByPlataformAndSlug(1, "mario");

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetGameByPlataformAndSlug_Inexistente_RetornaNotFound()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetGameByPlataformAndSlugAsync(1, "nope")).ReturnsAsync((GameModelDTO?)null!);
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGameByPlataformAndSlug(1, "nope");

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetGameBySlugandplataformtext_Correspondente_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        var dto = new GameModelDTO { Id = 1, GameName = "Mario", Slug = "snes" };
        gameService.Setup(s => s.GetGameBySlugAsync("mario")).ReturnsAsync(dto);
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGameBySlugandplataformtext("snes", "mario");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetGameBySlugandplataformtext_NaoCorrespondente_RetornaNotFound()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetGameBySlugAsync("mario"))
            .ReturnsAsync(new GameModelDTO { Id = 1, Slug = "outra" });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGameBySlugandplataformtext("snes", "mario");

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetGamesByCategoryPopular_PaginacaoInvalida_RetornaBadRequest()
    {
        var controller = new GameModelControllers(
            new Mock<IGameModelService>().Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategoryPopular(1, 2, -1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetGamesByCategoryPopular_Valido_RetornaOkOrdenadoPorCount()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>
        {
            new() { Id = 1, GameName = "Jogo A", PlataformId = 1, GameCategoryModelIds = new List<int> { 2 }, Count = 5 },
            new() { Id = 2, GameName = "Jogo B", PlataformId = 1, GameCategoryModelIds = new List<int> { 2 }, Count = 50 }
        });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategoryPopular(1, 2, 0, 10);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<GamesRespose>(ok.Value);
        Assert.Equal("Jogo B", response.paginatedGames[0].GameName);
    }

    [Fact]
    public async Task GetGamesByCategoryPopularBestof_PaginacaoInvalida_RetornaBadRequest()
    {
        var controller = new GameModelControllers(
            new Mock<IGameModelService>().Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategoryPopularBestof(2, -1, 4);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetGamesByCategoryPopularBestof_Valido_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>
        {
            new() { Id = 1, GameName = "Top 1", GameCategoryModelIds = new List<int> { 2 }, Count = 100 }
        });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategoryPopularBestof(2, 0, 4);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<GamesRespose>(ok.Value);
        Assert.Equal(1, response.TotalGames);
    }

    [Fact]
    public async Task GetGamesByPlatform_PaginacaoInvalida_RetornaBadRequest()
    {
        var controller = new GameModelControllers(
            new Mock<IGameModelService>().Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByPlatform(1, -1, 10);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetGamesByPlatform_SemCache_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>
        {
            new() { Id = 1, GameName = "Mario", PlataformId = 1 },
            new() { Id = 2, GameName = "Sonic", PlataformId = 2 }
        });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByPlatform(1, 0, 10);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<GamesRespose>(ok.Value);
        Assert.Equal(1, response.TotalGames);
    }

    [Fact]
    public async Task GetGamesByPlatform_ComCache_RetornaOk()
    {
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("game_platform/10/10", "{\"TotalGames\":1}");
        var controller = new GameModelControllers(
            new Mock<IGameModelService>().Object,
            new Mock<IGameCategoryService>().Object,
            cache);

        var result = await controller.GetGamesByPlatform(1, 0, 10);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task SearchGames_QueryVazia_RetornaBadRequest()
    {
        var controller = new GameModelControllers(
            new Mock<IGameModelService>().Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.SearchGames("   ", 0, 10);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task SearchGames_Valido_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>
        {
            new() { Id = 1, GameName = "Super Mario World" },
            new() { Id = 2, GameName = "Donkey Kong" }
        });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.SearchGames("mario", 0, 10);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task SearchGamesPorPlataformaENome_QueryVazia_RetornaBadRequest()
    {
        var controller = new GameModelControllers(
            new Mock<IGameModelService>().Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.SearchGames(1, "", 0, 10);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task SearchGamesPorPlataformaENome_Valido_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>
        {
            new() { Id = 1, GameName = "Super Mario", PlataformId = 1 }
        });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.SearchGames(1, "mario", 0, 10);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task SearchGamesByPlatform_QueryVazia_RetornaBadRequest()
    {
        var controller = new GameModelControllers(
            new Mock<IGameModelService>().Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.SearchGamesByPlatform(1, "", 0, 10);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task SearchGamesByPlatform_Valido_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>
        {
            new() { Id = 1, GameName = "Super Mario", PlataformId = 1 }
        });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.SearchGamesByPlatform(1, "mario", 0, 10);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetGameBySlug_Existente_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        var dto = new GameModelDTO { Id = 1, GameName = "Mario", Slug = "mario" };
        gameService.Setup(s => s.GetGameBySlugAsync("mario")).ReturnsAsync(dto);
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGameBySlug("mario");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetGameBySlug_ComCache_RetornaOkDoCache()
    {
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("game_mario", JsonSerializer.Serialize(new GameModelDTO { Id = 1, GameName = "CachedMario" }));
        var controller = new GameModelControllers(
            new Mock<IGameModelService>().Object,
            new Mock<IGameCategoryService>().Object,
            cache);

        var result = await controller.GetGameBySlug("mario");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returned = Assert.IsType<GameModelDTO>(ok.Value);
        Assert.Equal("CachedMario", returned.GameName);
    }

    [Fact]
    public async Task GetGameBySlug_Inexistente_RetornaNotFound()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetGameBySlugAsync("nope")).ReturnsAsync((GameModelDTO?)null!);
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGameBySlug("nope");

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetAllGamesAdm_Valido_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>
        {
            new() { Id = 1, GameName = "Mario" }
        });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetAllGamesAdm(0, 10);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetAllGamesAdm_PaginacaoInvalida_RetornaBadRequest()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>());
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetAllGamesAdm(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetGamesByCategoryAdm_SemJogos_RetornaNotFound()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>());
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategoryAdm(1, 2, 0, 10);

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetGamesByCategoryAdm_ComJogos_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>
        {
            new() { Id = 1, GameName = "Mario", PlataformId = 1, GameCategoryModelIds = new List<int> { 2 } }
        });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategoryAdm(1, 2, 0, 10);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetGamesByCategoryPopularAdm_SemJogos_RetornaNotFound()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>());
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategoryPopularAdm(1, 2, 0, 10);

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetGamesByCategoryPopularAdm_ComJogos_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>
        {
            new() { Id = 1, GameName = "Mario", PlataformId = 1, GameCategoryModelIds = new List<int> { 2 } }
        });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByCategoryPopularAdm(1, 2, 0, 10);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetGamesByPlatformAdm_PaginacaoInvalida_RetornaBadRequest()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>());
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByPlatformAdm(1, -1, 10);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetGamesByPlatformAdm_Valido_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetAllGamesAsync()).ReturnsAsync(new List<GameModelDTO>
        {
            new() { Id = 1, GameName = "Mario", PlataformId = 1 }
        });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGamesByPlatformAdm(1, 0, 10);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetGameBySlugAdm_Existente_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        var dto = new GameModelDTO { Id = 1, Slug = "mario" };
        gameService.Setup(s => s.GetGameBySlugAsync("mario")).ReturnsAsync(dto);
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGameBySlugAdm("mario");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetGameBySlugAdm_Inexistente_RetornaNotFound()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetGameBySlugAsync("nope")).ReturnsAsync((GameModelDTO?)null!);
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGameBySlugAdm("nope");

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetGame_Existente_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        var dto = new GameModelDTO { Id = 1, GameName = "Mario" };
        gameService.Setup(s => s.GetGameByIdAsync(1)).ReturnsAsync(dto);
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGame(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetGame_Inexistente_RetornaNotFound()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.GetGameByIdAsync(99)).ReturnsAsync((GameModelDTO?)null!);
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.GetGame(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task AddGame_Valido_RetornaCreatedAtAction()
    {
        var gameService = new Mock<IGameModelService>();
        var catService = new Mock<IGameCategoryService>();
        var dto = new GameModelDTOCreate { Id = 10, GameName = "Mario", GameCategoryModelIds = new List<int> { 1 } };
        gameService.Setup(s => s.AddGameAsync(dto)).ReturnsAsync(dto);
        catService.Setup(c => c.GetAllGameCategoriesAsync()).ReturnsAsync(new List<GameCategoryModelDTO>
        {
            new() { Id = 1, GameCategoryModelName = "Aventura" }
        });
        var controller = new GameModelControllers(
            gameService.Object,
            catService.Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.AddGame(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(GameModelControllers.GetGame), created.ActionName);
    }

    [Fact]
    public async Task AddGame_CategoriaInvalida_RetornaBadRequest()
    {
        var gameService = new Mock<IGameModelService>();
        var catService = new Mock<IGameCategoryService>();
        var dto = new GameModelDTOCreate { Id = 10, GameName = "Mario", GameCategoryModelIds = new List<int> { 999 } };
        gameService.Setup(s => s.AddGameAsync(dto)).ReturnsAsync(dto);
        catService.Setup(c => c.GetAllGameCategoriesAsync()).ReturnsAsync(new List<GameCategoryModelDTO>());
        var controller = new GameModelControllers(
            gameService.Object,
            catService.Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.AddGame(dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task AddGame_QuandoLancaExcecao_RetornaBadRequest()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.AddGameAsync(It.IsAny<GameModelDTOCreate>())).ThrowsAsync(new Exception("Falha"));
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.AddGame(new GameModelDTOCreate());

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task UpdateGame_IdValido_RetornaOk()
    {
        var gameService = new Mock<IGameModelService>();
        var dto = new GameModelDTO { Id = 1, GameName = "Mario Editado" };
        gameService.Setup(s => s.UpdateGameAsync(dto)).ReturnsAsync(dto);
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.UpdateGame(1, dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task UpdateGame_IdDiferente_RetornaBadRequest()
    {
        var controller = new GameModelControllers(
            new Mock<IGameModelService>().Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.UpdateGame(2, new GameModelDTO { Id = 1 });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task DeleteGame_Existente_RetornaNoContent()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.DeleteGameAsync(1)).ReturnsAsync(new GameModelDTO { Id = 1 });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.DeleteGame(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteGame_Inexistente_RetornaNotFound()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.DeleteGameAsync(99)).ReturnsAsync((GameModelDTO?)null!);
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.DeleteGame(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdateDownloadCount_Existente_RetornaOkComCount()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.IncrementDownloadCountAsync(1)).ReturnsAsync(new GameModelDTO { Id = 1, Count = 77 });
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.UpdateDownloadCount(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(77, ok.Value);
    }

    [Fact]
    public async Task UpdateDownloadCount_Inexistente_RetornaNotFound()
    {
        var gameService = new Mock<IGameModelService>();
        gameService.Setup(s => s.IncrementDownloadCountAsync(99)).ReturnsAsync((GameModelDTO?)null);
        var controller = new GameModelControllers(
            gameService.Object,
            new Mock<IGameCategoryService>().Object,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        var result = await controller.UpdateDownloadCount(99);

        Assert.IsType<NotFoundResult>(result);
    }
}
