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
    public class InstructorConfig : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.Name)
                .HasColumnType("VARCHAR")
                .HasMaxLength(35);

            builder.Property(i => i.Address)
                .HasColumnType("VARCHAR")
                .HasMaxLength(150);
            builder.Property(i => i.Salary);

            builder.HasData(new List<Instructor>
            {
                new Instructor {
                    
                    Id=1,
                    Name="Nour",
                    Salary=1000000,
                    Address="Kafr Saad",
                    DepartmentId=1,
                    CourseId=1,
                
                },
                new Instructor {

                    Id=2,
                    Name="Malek",
                    Salary=1000000,
                    Address="Kafr Saad",
                    DepartmentId=2,
                    CourseId=2,

                },
                new Instructor {

                    Id=3,
                    Name="Mohamed",
                    Salary=1000000,
                    Address="Kafr Saad",
                    DepartmentId=3,
                    CourseId=3,

                },
                new Instructor {

                    Id=4,
                    Name="Ahmed",
                    Salary=1000000,
                    Address="Kafr Saad",
                    DepartmentId=3,
                    CourseId=4,

                },
                new Instructor {

                    Id=5,
                    Name="Khaled",
                    Salary=1000000,
                    Address="Kafr Saad",
                    DepartmentId=2,
                    CourseId=1,

                },
                new Instructor {

                    Id=6,
                    Name="karim",
                    Salary=1000000,
                    Address="Kafr Saad",
                    DepartmentId=1,
                    CourseId=4,

                },
                new Instructor {

                    Id=7,
                    Name="Nouran",
                    Salary=1000000,
                    Address="Kafr Saad",
                    DepartmentId=1,
                    CourseId=3,

                },
            });



        }
    }
}
