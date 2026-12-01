using Download.Infrastructure.Identity.Model;
using DownloadApi.Api.Controllers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;

namespace DownloadTestUnit;

public class AccountControllerTests
{
    private static Dictionary<string, string> LerEnv()
    {
        var envPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".env"));
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(envPath)) return dict;

        foreach (var line in File.ReadAllLines(envPath))
        {
            var trimmed = line.Trim();
            if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith('#')) continue;
            var idx = trimmed.IndexOf('=');
            if (idx <= 0) continue;
            dict[trimmed[..idx].Trim()] = trimmed[(idx + 1)..].Trim();
        }
        return dict;
    }

    [Fact]
    public async Task Login_ComCredenciaisValidas_RetornaOkComToken()
    {
        var env = LerEnv();
        var jwtKey = env.GetValueOrDefault("JWT_KEY", "You12Pass34.");
        if (jwtKey.Length < 32) jwtKey = jwtKey.PadRight(32, '0');

        var userStore = new Mock<IUserStore<IdentityUser>>();
        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        var roleStore = new Mock<IRoleStore<IdentityRole>>();
        var roleManager = new Mock<RoleManager<IdentityRole>>(
            roleStore.Object, null!, null!, null!, null!);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = env.GetValueOrDefault("JWT_ISSUER", "FreeTrained"),
                ["Jwt:Audience"] = env.GetValueOrDefault("JWT_AUDIENCE", "Download"),
                ["Jwt:ExpiryMinutes"] = env.GetValueOrDefault("JWT_EXPIRY_MINUTES", "300"),
                ["Jwt:Key"] = jwtKey
            })
            .Build();

        // Credenciais conforme Download.Infrastructure/Identity/SeedAsync.cs
        var user = new IdentityUser { Email = "yourmail@gmail.com", UserName = "yourname" };
        userManager.Setup(x => x.FindByEmailAsync("yourmail@gmail.com")).ReturnsAsync(user);
        userManager.Setup(x => x.CheckPasswordAsync(user, "PASS123456")).ReturnsAsync(true);
        userManager.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin" });

        var controller = new AccountController(userManager.Object, roleManager.Object, config);

        var result = await controller.Login(new Login { Email = "yourmail@gmail.com", Password = "PASS123456" });

        var okResult = Assert.IsType<OkObjectResult>(result);
        var tokenProp = okResult.Value!.GetType().GetProperty("token");
        var token = tokenProp?.GetValue(okResult.Value) as string;
        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    [Fact]
    public async Task Login_UsuarioNaoEncontrado_RetornaUnauthorized()
    {
        var userStore = new Mock<IUserStore<IdentityUser>>();
        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        var roleStore = new Mock<IRoleStore<IdentityRole>>();
        var roleManager = new Mock<RoleManager<IdentityRole>>(
            roleStore.Object, null!, null!, null!, null!);

        var config = new ConfigurationBuilder().Build();

        userManager.Setup(x => x.FindByEmailAsync("inexistente@gmail.com")).ReturnsAsync((IdentityUser?)null);

        var controller = new AccountController(userManager.Object, roleManager.Object, config);

        var result = await controller.Login(new Login { Email = "inexistente@gmail.com", Password = "PASS123456" });

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task Login_SenhaIncorreta_RetornaUnauthorized()
    {
        var userStore = new Mock<IUserStore<IdentityUser>>();
        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        var roleStore = new Mock<IRoleStore<IdentityRole>>();
        var roleManager = new Mock<RoleManager<IdentityRole>>(
            roleStore.Object, null!, null!, null!, null!);

        var config = new ConfigurationBuilder().Build();

        var user = new IdentityUser { Email = "yourmail@gmail.com", UserName = "yourname" };
        userManager.Setup(x => x.FindByEmailAsync("yourmail@gmail.com")).ReturnsAsync(user);
        userManager.Setup(x => x.CheckPasswordAsync(user, "senha-errada")).ReturnsAsync(false);

        var controller = new AccountController(userManager.Object, roleManager.Object, config);

        var result = await controller.Login(new Login { Email = "yourmail@gmail.com", Password = "senha-errada" });

        Assert.IsType<UnauthorizedResult>(result);
    }
}
