using BLL.BLL;
using BLL.Interfaces;
using BLL.viewModel;
using DA;
using DA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Presentaion.Controllers
{
    public class DepartmentController(IDepartmentBL departmentBL) : Controller
    {
        public IActionResult Index()
        {
            #region ViewData,Bag.Temp
            var dd = new Department
            {
                Name = "dd",


            };
            var dep = new Department
            {
                Name = "dep"
            };
            ViewBag.dep = dep;

            ViewData["dd"] = dd;


            string msg = "Ptengan";
            TempData["msg"] = msg;

            #endregion



            var d = departmentBL.GetAll();

            HttpContext.Session.SetString("n","12");

            var options = new CookieOptions ()
            { 
               
                HttpOnly = false,
                Expires = DateTime.Now.AddMinutes(2),
                
            
            };

            HttpContext.Response.Cookies.Append("Usertheme","Light",options);





            return View(d);
        }

        
        public IActionResult Instructors(int id)
        {
            var department = departmentBL.GetByIdWithInstructors(id);

            if (department == null)
                return NotFound();

            return View(department); 
        }
        public IActionResult Create()
        {

            return View();
        }
        public IActionResult save(Departmentvm vm
            )
        {
            var dept = new Department()
            {
                Name= vm.Name,
                Manager_Name= vm.Manager_Name,
                Manager_Id=vm.Manager_Id ,
                HireDate= vm.HireDate,
                Courses= vm.Courses,
                Instructors= vm.Instructors,
                
            };
            departmentBL.Add(dept);
            return RedirectToAction("Index");
        }
    }
}

