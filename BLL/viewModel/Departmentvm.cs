using DA.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.viewModel
{
    public class Departmentvm
    {
        [Required]
        public int Id { get; set; }
        [Required(ErrorMessage = "Enter the Name of the Department")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Enter the  Manager Name")]
        public string Manager_Name { get; set; }
        [Required]
        public int Manager_Id { get; set; }
        public string? HireDate { get; set; }
        public ICollection<Instructor>? Instructors { get; set; }

        public ICollection<Course>? Courses { get; set; }
    }
}
