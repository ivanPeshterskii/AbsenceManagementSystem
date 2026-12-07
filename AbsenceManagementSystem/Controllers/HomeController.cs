using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AbsenceManagementSystem.Models;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AbsenceManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;

namespace AbsenceManagementSystem.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    [AllowAnonymous]
    public IActionResult Index()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = 500;
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Status(int code)
    {
        Response.StatusCode = code is >= 400 and <= 599 ? code : 404;
        return View("Status", Response.StatusCode);
    }
}
