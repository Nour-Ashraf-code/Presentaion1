using BLL.Interfaces;
using DA;
using DA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.BLL
{
    public class CourseBL(AppDbContext context) :ICourseBL
    {
        public void Add(Course c)
        { 
            context.Courses.Add(c);
            context.SaveChanges();
           
        }

        public List<Course> GetAll()
        {
            return context.Set<Course>().ToList();
        }
    }
}
