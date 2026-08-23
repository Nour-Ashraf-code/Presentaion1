using BLL.Interfaces;
using DA;
using DA.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.BLL
{
    public class InstructorBL(AppDbContext context) : IInstructorBL
    {
        public void Add(Instructor i)
        {
            context.Instructors.Add(i);
            context.SaveChanges();
        }

        public List<Instructor> GetAll()
        {
            return context.Instructors.ToList();
        }

        public List<Instructor> GetAll(int departmentId)
        {
            return context.Set<Instructor>()
                          .Include(x => x.Department)
                          .Include(x => x.Course) // تضمين الكورس
                          .Where(x => x.DepartmentId == departmentId)
                          .ToList();
        }

        public Instructor? GetById(int id)
        {
            return context.Set<Instructor>()
                          .Include(x => x.Department)
                          .Include(x => x.Course) // تضمين الكورس
                          .FirstOrDefault(x => x.Id == id);
        }
    }  
}
