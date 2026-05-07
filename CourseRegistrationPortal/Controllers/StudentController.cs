using CourseRegistrationPortal.Models;
using Microsoft.AspNetCore.Mvc;

namespace CourseRegistrationPortal.Controllers
{
    public class StudentController : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Student student)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Course registration successful!";
                return View(student);
            }

            return View(student);
        }
    }
}
