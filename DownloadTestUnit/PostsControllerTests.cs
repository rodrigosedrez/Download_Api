using Download.Api.Controllers;
using Download.Application.DTOs;
using Download.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DownloadTestUnit;

public class PostsControllerTests
{
    [Fact]
    public async Task GetAllPosts_PaginacaoValida_RetornaOk()
    {
        var service = new Mock<IPostModelService>();
        service.Setup(s => s.GetAllPostModelAsync()).ReturnsAsync(new List<PostModelDTO>
        {
            new() { Id = 1, Title = "Post 1", Slug = "post-1" }
        });

        var controller = new PostsController(service.Object);

        var result = await controller.GetAllPosts(0, 10);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetAllPosts_PaginacaoInvalida_RetornaBadRequest()
    {
        var service = new Mock<IPostModelService>();
        service.Setup(s => s.GetAllPostModelAsync()).ReturnsAsync(new List<PostModelDTO>());

        var controller = new PostsController(service.Object);

        var result = await controller.GetAllPosts(-1, 10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetPostById_Existente_RetornaOk()
    {
        var service = new Mock<IPostModelService>();
        var dto = new PostModelDTO { Id = 1, Title = "Post 1", Slug = "post-1" };
        service.Setup(s => s.GetPostModelByIdAsync(1)).ReturnsAsync(dto);

        var controller = new PostsController(service.Object);

        var result = await controller.GetPostById(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetPostById_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IPostModelService>();
        service.Setup(s => s.GetPostModelByIdAsync(99)).ReturnsAsync((PostModelDTO?)null!);

        var controller = new PostsController(service.Object);

        var result = await controller.GetPostById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetPostBySlug_Existente_RetornaOk()
    {
        var service = new Mock<IPostModelService>();
        var dto = new PostModelDTO { Id = 1, Title = "Post 1", Slug = "post-1" };
        service.Setup(s => s.GetPostModelBySlugAsync("post-1")).ReturnsAsync(dto);

        var controller = new PostsController(service.Object);

        var result = await controller.GetPostBySlug("post-1");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetPostBySlug_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IPostModelService>();
        service.Setup(s => s.GetPostModelBySlugAsync("nao-existe")).ReturnsAsync((PostModelDTO?)null!);

        var controller = new PostsController(service.Object);

        var result = await controller.GetPostBySlug("nao-existe");

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task AddPost_Valido_RetornaCreatedAtAction()
    {
        var service = new Mock<IPostModelService>();
        var dto = new PostModelDTO { Id = 10, Title = "Novo Post" };
        service.Setup(s => s.AddPostModelAsync(dto)).ReturnsAsync(dto);

        var controller = new PostsController(service.Object);

        var result = await controller.AddPost(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(PostsController.GetPostById), created.ActionName);
        Assert.Equal(dto, created.Value);
    }

    [Fact]
    public async Task AddPost_Nulo_RetornaBadRequest()
    {
        var service = new Mock<IPostModelService>();
        var controller = new PostsController(service.Object);

        var result = await controller.AddPost(null!);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task UpdatePost_IdValido_RetornaOk()
    {
        var service = new Mock<IPostModelService>();
        var dto = new PostModelDTO { Id = 1, Title = "Editado" };
        service.Setup(s => s.UpdatePostModelAsync(dto)).ReturnsAsync(dto);

        var controller = new PostsController(service.Object);

        var result = await controller.UpdatePost(1, dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task UpdatePost_IdDiferente_RetornaBadRequest()
    {
        var service = new Mock<IPostModelService>();
        var controller = new PostsController(service.Object);

        var result = await controller.UpdatePost(2, new PostModelDTO { Id = 1 });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task DeletePost_Existente_RetornaNoContent()
    {
        var service = new Mock<IPostModelService>();
        service.Setup(s => s.DeletePostModelAsync(1)).ReturnsAsync(new PostModelDTO { Id = 1 });

        var controller = new PostsController(service.Object);

        var result = await controller.DeletePost(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeletePost_Inexistente_RetornaNotFound()
    {
        var service = new Mock<IPostModelService>();
        service.Setup(s => s.DeletePostModelAsync(99)).ReturnsAsync((PostModelDTO?)null!);

        var controller = new PostsController(service.Object);

        var result = await controller.DeletePost(99);

        Assert.IsType<NotFoundResult>(result);
    }
}
