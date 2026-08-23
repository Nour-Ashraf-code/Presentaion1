using DA.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.viewModel
{
    public class instructorvm
    {
        [Required]
        public int Id { get; set; }
        [Required(ErrorMessage = "Enter the  Name")]
        public string Name { get; set; }
        
        public string? Address { get; set; }
        [Required(ErrorMessage = "Enter the  Salary")]
        public double Salary { get; set; }
        public int? mangedDepartmentId { get; set; }
        public int? DepartmentId { get; set; }
        public int? CourseId { get; set; }
    }
}
