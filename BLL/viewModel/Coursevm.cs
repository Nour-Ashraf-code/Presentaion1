using DA.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.viewModel
{
    public class Coursevm
    {
        [Required]
        public int Id { get; set; }
        [Required(ErrorMessage ="Enter the name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Enter the Degree")]
        public int Degree { get; set; }
        [Required(ErrorMessage = "Enter the  MinDegree")]
        public int Mindegree { get; set; }
        [Required]
      public int DepartmentId { get; set; }
        public ICollection<Instructor>? Instructors { get; set; }
    }
}
