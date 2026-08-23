using BLL.BLL;
using BLL.Interfaces;
using BLL.viewModel;
using DA;
using DA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Presentaion.Controllers
{
   
    public class InstructorController(IInstructorBL instructorBL) : Controller
    {
        public IActionResult Index() {
           
            var i =instructorBL.GetAll();
            return View(i);
        }
        public IActionResult Details(int id)
        {
            var instructor = instructorBL.GetById(id);

            if (instructor == null)
                return NotFound();

            return View(instructor);
        }







        public IActionResult Temp() {
            return Content(HttpContext.Request.Cookies["Usertheme"]);
        }


        public IActionResult Create()
        {

            return View();
        }

        public IActionResult save(instructorvm vm)
        {
            var ins = new Instructor()
            {
                Name= vm.Name,
                Address= vm.Address,
                Salary= vm.Salary,
                mangedDepartmentId= vm.mangedDepartmentId,  
                DepartmentId= vm.DepartmentId,
                CourseId= vm.CourseId,
            };
            instructorBL.Add(ins);
            return RedirectToAction("Index");
        }















        #region
        /*
        public async Task<IActionResult> Index(int? departmentId)
        {
            var instructorsQuery = context.Instructors
                                           .Include(i => i.Department)
                                           .Include(i => i.Course)
                                           .AsQueryable();

            if (departmentId.HasValue)
            {
                instructorsQuery = instructorsQuery.Where(i => i.DepartmentId == departmentId.Value);
            }

            var instructors = await instructorsQuery.ToListAsync();
            return View(instructors);
        }

  
        public async Task<IActionResult> Details(int id)
        {
            var instructor = await context.Instructors
                                           .Include(i => i.Department)
                                           .Include(i => i.Course)
                                           .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null) return NotFound();

            return View(instructor);
        }*/
        #endregion
    }
}
