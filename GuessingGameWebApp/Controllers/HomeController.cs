using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;
 

public class HomeController : Controller //the controller name is hacked off?
{
    private static GuessingGame _game;
        public IActionResult Index()
    {
        var HelloWorldModel = new HelloWorldModel();
        return View(HelloWorldModel);
    }
    
    [HttpPost]
    public ActionResult GuessingGame(int MaxGuess)
    {
        Random rand = new Random();
        _game = new GuessingGame
        {
            MaxGuess = MaxGuess,
            Target = rand.Next(1, MaxGuess+1)
        };   
        return View("Display", _game);
    }

    [HttpPost]
    public ActionResult Guess(int guess)
    {
        _game.GetGuess(guess);
         return View("Display", _game);
    }
}