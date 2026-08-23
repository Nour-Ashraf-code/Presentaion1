using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Degree { get; set; }
        public int Mindegree { get; set; }

        public ICollection<Instructor>? Instructors { get; set; }
        public Department? Department { get; set; }
        public int? DepartmentId { get; set; }
        public ICollection<TraineeCourse>? TraineeCourses { get; set; } 
    }
}
