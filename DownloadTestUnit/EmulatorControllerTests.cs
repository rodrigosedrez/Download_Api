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

public class EmulatorControllerTests
{
    [Fact]
    public async Task GetEmus_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IEmulatorService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmus(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetEmus_SemCache_RetornaOkESalvaNoCache()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.GetAllEmulatorsAsync()).ReturnsAsync(new List<EmulatorsModelDTO>
        {
            new() { Id = 1, EmulatorName = "Snes9x", Slug = "snes9x", PlataformModelsId = 1 }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmus(0, 10);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ResponseEmulator>(ok.Value);
        Assert.Equal(1, response.TotalServers);
    }

    [Fact]
    public async Task GetEmus_ComCache_RetornaContentJson()
    {
        var service = new Mock<IEmulatorService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("emulators_all_0/10", "{\"TotalServers\":1}");
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmus(0, 10);

        var content = Assert.IsType<ContentResult>(result.Result);
        Assert.Equal("application/json", content.ContentType);
        service.Verify(s => s.GetAllEmulatorsAsync(), Times.Never);
    }

    [Fact]
    public async Task GetEmusByName_Valido_RetornaOk()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.GetAllEmulatorsAsync()).ReturnsAsync(new List<EmulatorsModelDTO>
        {
            new() { Id = 1, EmulatorName = "Snes9x" },
            new() { Id = 2, EmulatorName = "Dolphin" }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmusByName("snes", 0, 10);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetEmusByName_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.GetAllEmulatorsAsync()).ReturnsAsync(new List<EmulatorsModelDTO>());
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmusByName("snes", -1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetEmusByPlataform_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IEmulatorService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmusByPlataform(1, 0, 0);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetEmusByPlataform_SemCache_RetornaOk()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.GetEmulatorsByPlataformIdAsync(1)).ReturnsAsync(new List<EmulatorsModelDTO>
        {
            new() { Id = 1, EmulatorName = "Snes9x", PlataformModelsId = 1 }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmusByPlataform(1, 0, 10);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ResponseEmulator>(ok.Value);
        Assert.Equal(1, response.TotalServers);
    }

    [Fact]
    public async Task GetEmusByPlataform_ComCache_RetornaContentJson()
    {
        var service = new Mock<IEmulatorService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        await cache.SetStringAsync("emulator_byplatfom/10/10", "{\"TotalServers\":1}");
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmusByPlataform(1, 0, 10);

        Assert.IsType<ContentResult>(result.Result);
    }

    [Fact]
    public async Task GetEmu_Existente_RetornaOk()
    {
        var service = new Mock<IEmulatorService>();
        var dto = new EmulatorsModelDTO { Id = 1, EmulatorName = "Snes9x" };
        service.Setup(s => s.GetEmulatorByIdAsync(1)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmu(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetEmu_ComCache_RetornaOkDoCache()
    {
        var service = new Mock<IEmulatorService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var dto = new EmulatorsModelDTO { Id = 1, EmulatorName = "CachedEmu" };
        await cache.SetStringAsync("emulator_byId1", JsonSerializer.Serialize(dto));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmu(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returned = Assert.IsType<EmulatorsModelDTO>(ok.Value);
        Assert.Equal("CachedEmu", returned.EmulatorName);
    }

    [Fact]
    public async Task GetEmu_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.GetEmulatorByIdAsync(99)).ReturnsAsync((EmulatorsModelDTO?)null!);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmu(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetEmuSlug_Existente_RetornaOk()
    {
        var service = new Mock<IEmulatorService>();
        var dto = new EmulatorsModelDTO { Id = 1, EmulatorName = "Snes9x", Slug = "snes9x" };
        service.Setup(s => s.GetEmulatorBySlugAsync("snes9x")).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmuSlug("snes9x");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetEmuSlug_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.GetEmulatorBySlugAsync("nope")).ReturnsAsync((EmulatorsModelDTO?)null!);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmuSlug("nope");

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetEmusAdm_Valido_RetornaOk()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.GetAllEmulatorsAsync()).ReturnsAsync(new List<EmulatorsModelDTO>
        {
            new() { Id = 1, EmulatorName = "Snes9x" }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmusAdm(0, 10);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetEmusAdm_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.GetAllEmulatorsAsync()).ReturnsAsync(new List<EmulatorsModelDTO>());
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmusAdm(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetEmusByPlataformAdm_Valido_RetornaOk()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.GetEmulatorsByPlataformIdAsync(1)).ReturnsAsync(new List<EmulatorsModelDTO>
        {
            new() { Id = 1, EmulatorName = "Snes9x", PlataformModelsId = 1 }
        });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmusByPlataformAdm(1, 0, 10);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetEmusByPlataformAdm_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.GetEmulatorsByPlataformIdAsync(1)).ReturnsAsync(new List<EmulatorsModelDTO>());
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmusByPlataformAdm(1, -1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetEmuAdm_Existente_RetornaOk()
    {
        var service = new Mock<IEmulatorService>();
        var dto = new EmulatorsModelDTO { Id = 1, EmulatorName = "Snes9x" };
        service.Setup(s => s.GetEmulatorByIdAsync(1)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmuAdm(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetEmuAdm_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.GetEmulatorByIdAsync(99)).ReturnsAsync((EmulatorsModelDTO?)null!);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmuAdm(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetEmuSlugAdm_Existente_RetornaOk()
    {
        var service = new Mock<IEmulatorService>();
        var dto = new EmulatorsModelDTO { Id = 1, Slug = "snes9x" };
        service.Setup(s => s.GetEmulatorBySlugAsync("snes9x")).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmuSlugAdm("snes9x");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetEmuSlugAdm_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.GetEmulatorBySlugAsync("nope")).ReturnsAsync((EmulatorsModelDTO?)null!);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.GetEmuSlugAdm("nope");

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task UpdateEmu_IdValido_RetornaOk()
    {
        var service = new Mock<IEmulatorService>();
        var dto = new EmulatorsModelDTO { Id = 1, EmulatorName = "Snes9x Atualizado" };
        service.Setup(s => s.UpdateEmulatorAsync(dto)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.UpdateEmu(1, dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task UpdateEmu_IdDiferente_RetornaBadRequest()
    {
        var service = new Mock<IEmulatorService>();
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.UpdateEmu(2, new EmulatorsModelDTO { Id = 1 });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task DeleteEmulator_Existente_RetornaNoContent()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.DeleteEmulatorAsync(1)).ReturnsAsync(new EmulatorsModelDTO { Id = 1 });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.DeleteEmulator(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteEmulator_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IEmulatorService>();
        service.Setup(s => s.DeleteEmulatorAsync(99)).ReturnsAsync((EmulatorsModelDTO?)null!);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.DeleteEmulator(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task AddEmulator_Valido_RetornaCreatedAtAction()
    {
        var service = new Mock<IEmulatorService>();
        var dto = new EmulatorsModelDTO { Id = 10, EmulatorName = "PCSX2" };
        service.Setup(s => s.AddEmulatorAsync(dto)).ReturnsAsync(dto);
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var controller = new EmulatorController(service.Object, cache);

        var result = await controller.AddEmulator(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(EmulatorController.GetEmu), created.ActionName);
        Assert.Equal(dto, created.Value);
    }
}
