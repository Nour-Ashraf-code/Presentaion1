using BLL.BLL;
using BLL.Interfaces;
using DA.Models;
using Microsoft.AspNetCore.Mvc;

namespace Presentaion.Controllers
{
    public class TraineeController (ITraineeBL traineeBL): Controller
    {
        public IActionResult Index()
        {
            var t = traineeBL.GetAll();
            return View(t);
        }

        public IActionResult Create()
        {

            return View();
        }

        public IActionResult save(string name, string address)
        {
            var t = new Trainee()
            {
                Name = name,
                Address = address,
               
            };
            traineeBL.Add(t);
            return RedirectToAction("Index");
        }
    }
}
