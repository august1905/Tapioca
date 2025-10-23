using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace tapioca.Controllers;

public class TypingTestController : Controller
{
    // 
    // GET: /HelloWorld/y
    public IActionResult Test()
    {
        return View();
    }
    // 
    // GET: /HelloWorld/Welcome/ 
    public IActionResult Welcome(string name, int numTimes = 1)
    {
        ViewData["Message"] = "Hello " + name;
        ViewData["NumTimes"] = numTimes;
        return View();
    }
}