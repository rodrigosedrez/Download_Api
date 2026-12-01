using Download.Api.Controllers;
using Download.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Text;

namespace DownloadTestUnit;

public class StorageControllerTests
{
    [Fact]
    public void GetPresignedUrl_RetornaOkComUrls()
    {
        var cloudflare = new Mock<ICloudflareService>();
        cloudflare.Setup(c => c.GetPresignedUploadUrl("roms", "mario.zip", "application/zip"))
            .Returns("https://upload.example.com/roms/mario.zip");
        cloudflare.Setup(c => c.GetPublicUrl("roms/mario.zip"))
            .Returns("https://cdn.example.com/roms/mario.zip");

        var controller = new StorageController(cloudflare.Object);

        var result = controller.GetPresignedUrl("roms", "mario.zip", "application/zip");

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }

    [Fact]
    public async Task Upload_ArquivoValido_RetornaOk()
    {
        var cloudflare = new Mock<ICloudflareService>();
        var bytes = Encoding.UTF8.GetBytes("conteudo");
        var formFile = new FormFile(new MemoryStream(bytes), 0, bytes.Length, "file", "jogo.zip");

        var controller = new StorageController(cloudflare.Object);

        var result = await controller.Upload(formFile);

        Assert.IsType<OkObjectResult>(result);
        cloudflare.Verify(c => c.UploadFileAsync("jogo.zip", It.IsAny<Stream>()), Times.Once);
    }

    [Fact]
    public async Task UploadParaPasta_ArquivoValido_RetornaOk()
    {
        var cloudflare = new Mock<ICloudflareService>();
        var bytes = Encoding.UTF8.GetBytes("conteudo");
        var formFile = new FormFile(new MemoryStream(bytes), 0, bytes.Length, "file", "jogo.zip")
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/zip"
        };

        var controller = new StorageController(cloudflare.Object);

        var result = await controller.Upload("snes", formFile);

        Assert.IsType<OkObjectResult>(result);
        cloudflare.Verify(c => c.UploadFileToFolderAsync("snes", "jogo.zip", It.IsAny<Stream>(), "application/zip"), Times.Once);
    }

    [Fact]
    public async Task UploadParaPasta_ArquivoNuloOuVazio_RetornaBadRequest()
    {
        var cloudflare = new Mock<ICloudflareService>();
        var controller = new StorageController(cloudflare.Object);

        var resultNull = await controller.Upload("snes", null!);
        Assert.IsType<BadRequestObjectResult>(resultNull);

        var emptyFile = new FormFile(Stream.Null, 0, 0, "file", "vazio.zip");
        var resultEmpty = await controller.Upload("snes", emptyFile);
        Assert.IsType<BadRequestObjectResult>(resultEmpty);
    }

    [Fact]
    public async Task Download_ArquivoEncontrado_RetornaFile()
    {
        var cloudflare = new Mock<ICloudflareService>();
        var stream = new MemoryStream(Encoding.UTF8.GetBytes("dados"));
        cloudflare.Setup(c => c.DownloadFileAsync("jogo.zip")).ReturnsAsync(stream);

        var controller = new StorageController(cloudflare.Object);

        var result = await controller.Download("jogo.zip");

        var fileResult = Assert.IsType<FileStreamResult>(result);
        Assert.Equal("application/octet-stream", fileResult.ContentType);
        Assert.Equal("jogo.zip", fileResult.FileDownloadName);
    }

    [Fact]
    public async Task Download_ArquivoNaoEncontrado_RetornaNotFound()
    {
        var cloudflare = new Mock<ICloudflareService>();
        cloudflare.Setup(c => c.DownloadFileAsync("nao-existe.zip")).ReturnsAsync((Stream)null!);

        var controller = new StorageController(cloudflare.Object);

        var result = await controller.Download("nao-existe.zip");

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task DownloadDaPasta_ArquivoEncontrado_RetornaFile()
    {
        var cloudflare = new Mock<ICloudflareService>();
        var stream = new MemoryStream(Encoding.UTF8.GetBytes("dados"));
        cloudflare.Setup(c => c.DownloadArquivoDaPastaAsync("snes", "mario.zip")).ReturnsAsync(stream);

        var controller = new StorageController(cloudflare.Object);

        var result = await controller.Download("snes", "mario.zip");

        var fileResult = Assert.IsType<FileStreamResult>(result);
        Assert.Equal("mario.zip", fileResult.FileDownloadName);
    }

    [Fact]
    public async Task DownloadDaPasta_ArquivoNaoEncontrado_RetornaNoContent()
    {
        var cloudflare = new Mock<ICloudflareService>();
        cloudflare.Setup(c => c.DownloadArquivoDaPastaAsync("snes", "inexistente.zip")).ReturnsAsync((Stream)null!);

        var controller = new StorageController(cloudflare.Object);

        var result = await controller.Download("snes", "inexistente.zip");

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void DownloadHash_RetornaOkComUrl()
    {
        var cloudflare = new Mock<ICloudflareService>();
        cloudflare.Setup(c => c.GerarLinkDownload("snes", "mario.zip"))
            .Returns("https://cdn.example.com/snes/mario.zip?token=abc");

        var controller = new StorageController(cloudflare.Object);

        var result = controller.DownloadHash("snes", "mario.zip");

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Delete_Arquivo_RetornaOk()
    {
        var cloudflare = new Mock<ICloudflareService>();
        var controller = new StorageController(cloudflare.Object);

        var result = await controller.Delete("jogo.zip");

        Assert.IsType<OkObjectResult>(result);
        cloudflare.Verify(c => c.DeleteFileAsync("jogo.zip"), Times.Once);
    }

    [Fact]
    public async Task Delete_ArquivoDaPasta_RetornaOk()
    {
        var cloudflare = new Mock<ICloudflareService>();
        var controller = new StorageController(cloudflare.Object);

        var result = await controller.Delete("snes", "mario.zip");

        Assert.IsType<OkObjectResult>(result);
        cloudflare.Verify(c => c.DeleteFileFromFolderAsync("snes", "mario.zip"), Times.Once);
    }

    [Fact]
    public async Task List_RetornaOkComListaDeArquivos()
    {
        var cloudflare = new Mock<ICloudflareService>();
        var files = new List<string> { "a.zip", "b.zip" };
        cloudflare.Setup(c => c.ListFilesAsync()).ReturnsAsync(files);

        var controller = new StorageController(cloudflare.Object);

        var result = await controller.List();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(files, ok.Value);
    }

    [Fact]
    public async Task ListComPrefixo_RetornaOkComListaDeArquivos()
    {
        var cloudflare = new Mock<ICloudflareService>();
        var files = new List<string> { "snes/mario.zip" };
        cloudflare.Setup(c => c.ListarArquivosNaPastaAsync("snes")).ReturnsAsync(files);

        var controller = new StorageController(cloudflare.Object);

        var result = await controller.List("snes");

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(files, ok.Value);
    }
}
