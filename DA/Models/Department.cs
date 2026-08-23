using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Manager_Name { get; set; }

        public Instructor Manager { get; set; }
        public int? Manager_Id { get; set; }
        public string? HireDate { get; set; } 

        public ICollection<Instructor>? Instructors { get; set; }

        public ICollection<Course>? Courses { get; set; }
         
    }
}
