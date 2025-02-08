using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var HelloWorldModel = new HelloWorldModel();
        return View(HelloWorldModel);
    }

    [HttpPost]
    public IActionResult GuessingGame(string max_guess)
    {
        var GuessingGameModel = new GuessingGameModel(max_guess);
        return View(GuessingGameModel);
        
    }
}