using DA;
using BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DA.Models;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Microsoft.EntityFrameworkCore;
namespace BLL.BLL
{
    public class DepartmentBL(AppDbContext context) : IDepartmentBL
    {
        public List<Department> GetAll()
        {
            return context.Set<Department>().ToList();
        }
        
        public Department? GetById(int id)
        {
            return context.Set<Department>().Find(id);
        }

       
        public Department? GetByIdWithInstructors(int id)
        {
            return context.Department
                          .Include(d => d.Instructors)
                          .FirstOrDefault(d => d.Id == id);
        }

        public void Add(Department d)
        {
            context.Department.Add(d);
            context.SaveChanges();
        }

       
    }
}
