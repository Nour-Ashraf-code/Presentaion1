using DA.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA.Configuration
{
    public class TraineeCourseConfig : IEntityTypeConfiguration<TraineeCourse>
    {
        public void Configure(EntityTypeBuilder<TraineeCourse> builder)
        {
            builder.HasKey(tc => new { tc.TraineeId, tc.CourseId });
            builder.Property(tc => tc.Grade);
            builder.HasData(new List<TraineeCourse>
            {
               new TraineeCourse { TraineeId = 1, CourseId = 1, Grade = 65 },
               new TraineeCourse { TraineeId = 1, CourseId = 2, Grade = 80 },
               new TraineeCourse { TraineeId = 1, CourseId = 3, Grade = 92 },

    
               new TraineeCourse { TraineeId = 2, CourseId = 1, Grade = 88 },
               new TraineeCourse { TraineeId = 2, CourseId = 2, Grade = 60 },
               new TraineeCourse { TraineeId = 2, CourseId = 4, Grade = 95 },

   
               new TraineeCourse { TraineeId = 3, CourseId = 2, Grade = 85 },
               new TraineeCourse { TraineeId = 3, CourseId = 3, Grade = 62 },
               new TraineeCourse { TraineeId = 3, CourseId = 4, Grade = 90 },


               new TraineeCourse { TraineeId = 4, CourseId = 1, Grade = 98 },
               new TraineeCourse { TraineeId = 4, CourseId = 3, Grade = 81 },
               new TraineeCourse { TraineeId = 4, CourseId = 4, Grade = 73 },


               new TraineeCourse { TraineeId = 5, CourseId = 1, Grade = 77 },
               new TraineeCourse { TraineeId = 5, CourseId = 2, Grade = 91 },
               new TraineeCourse { TraineeId = 5, CourseId = 4, Grade = 86 },


               new TraineeCourse { TraineeId = 6, CourseId = 2, Grade = 79 },
               new TraineeCourse { TraineeId = 6, CourseId = 3, Grade = 100 },
               new TraineeCourse { TraineeId = 6, CourseId = 4, Grade = 68 }
            });
        }
    }
}
