using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA.Models
{
    public class TraineeCourse
    {
        public int Grade { get; set; }
        
        public Trainee Trainee { get; set; }
        public int TraineeId { get; set; }


        public Course Course { get; set; }
        public int CourseId { get; set; }

    }
}
