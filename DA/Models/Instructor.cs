using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Address { get; set; }
        public double Salary { get; set; }
        public int? mangedDepartmentId { get; set; }
        public Department? mangedDepartment { get; set; }

        public Department Department { get; set; }
        public int? DepartmentId { get; set; }

        public Course? Course { get; set; }
        public int? CourseId { get; set; }
    }
}
