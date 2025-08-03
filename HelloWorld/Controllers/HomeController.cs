using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;


public class HomeController : Controller //the controller name is hacked off
{
    private static HelloWorldModel _Hello;

    public IActionResult Index()
    {
        var HelloWorldModel = new HelloWorldModel();
        return View(HelloWorldModel);
    }
}