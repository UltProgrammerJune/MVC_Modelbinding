using Microsoft.AspNetCore.Mvc;
using MVC_Modelbinding.Models;

namespace MVC_Modelbinding.Controllers;

public class StudentController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Student s)
    {
        if (ModelState.IsValid)
        {
            //Add student to database

            // Redirect to Index Page
            return RedirectToAction("Index");
        }

        // Show web page with error messages
        return View(s);
    }
}
