using DA.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.viewModel
{
    public class Traineevm
    {
        [Required]
        public int Id { get; set; }
        [Required(ErrorMessage = "Enter the  Name")]
        public string Name { get; set; }
        public string? Address { get; set; }
        
    }

}
