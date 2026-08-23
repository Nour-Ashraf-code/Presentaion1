using BLL.Interfaces;
using BLL.viewModel;
using DA.Models;
using Microsoft.AspNetCore.Mvc;

namespace Presentaion.Controllers
{
    public class CourseController(ICourseBL courseBL ) : Controller
    {
        public IActionResult Index()
        {
            var c = courseBL.GetAll();
            return View(c);
        }
        public IActionResult Create()
        {

            return View();
        }
        public IActionResult Save(Coursevm vm)
        {
            var c = new Course()
            {
                Name = vm.Name,
                Degree = vm.Degree,
                Mindegree = vm.Mindegree,
                DepartmentId = vm.DepartmentId,
                Instructors = vm.Instructors,
            };
            courseBL.Add(c);
            return RedirectToAction("Index");

        }
    }
}
