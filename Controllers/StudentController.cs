using Bl;
using DAL;
using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            var students = StudentBl.GetAll();
            return View(students);
        }
        public IActionResult Details(int id)
        {
            var student = StudentBl.GetById(id);

            if (student == null)
            {
                return NotFound(); 
            }

            return View(student);
        }


    }
}
