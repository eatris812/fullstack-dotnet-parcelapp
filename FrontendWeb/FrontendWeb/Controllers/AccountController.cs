using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using FrontendWeb.Models;


public class AccountController : Controller
{
    private readonly HttpClient httpClient;

    public AccountController(IHttpClientFactory httpClientFactory)
    {
        httpClient = httpClientFactory.CreateClient();
        httpClient.BaseAddress = new Uri("http://localhost:5015/"); 
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var json = JsonSerializer.Serialize(model);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await httpClient.PostAsync("api/Auth/register", content);

        if (!response.IsSuccessStatusCode)
        {
            return View(model);
        }

        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var json = JsonSerializer.Serialize(model);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await httpClient.PostAsync("api/Auth/login", content);

        if (!response.IsSuccessStatusCode)
        {
            return View(model);
        }

        var data = await response.Content.ReadAsStringAsync();
        var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(data);

        if (string.IsNullOrEmpty(tokenResponse?.Token))
        {
            return View(model);
        }

        Response.Cookies.Append("authToken", tokenResponse.Token, new CookieOptions
        {
            SameSite = SameSiteMode.Strict
        });

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        if (Request.Cookies.ContainsKey("authToken"))
        {
            Response.Cookies.Delete("authToken");
        }

        return RedirectToAction("Index", "Home");
    }

}
