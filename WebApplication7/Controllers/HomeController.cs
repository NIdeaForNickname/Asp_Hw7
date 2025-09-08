using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication7.Models;

namespace WebApplication7.Controllers;

public class HomeController : Controller
{
    private readonly List<User> _users;

    public HomeController(List<User> users)
    {
        _users = users;
    }
    
    public IActionResult Index()
    {
        ViewData["Id_d"] = _users[0].id;
        ViewData["Username_d"] = _users[0].username;
        ViewData["Email_d"] = _users[0].email;
        
        ViewBag.Id = _users[1].id;
        ViewBag.Username = _users[1].username;
        ViewBag.Email = _users[1].email;
        
        return View(_users[2]);
    }
}