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
    public class CourseConfig : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c=>c.Id);

            builder.Property(c => c.Name)
                .HasColumnType("VARCHAR")
                .HasMaxLength(30);

            builder.Property(c => c.Mindegree);
            builder.Property(c => c.Degree);
            builder.HasData(new List<Course>
            {
                new Course
                {
                    Id=1,
                    Name="IS",
                    Degree=100,
                    Mindegree=60,
                    DepartmentId=1,
                },
                 new Course
                {
                    Id=2,
                    Name="CS",
                    Degree=100,
                    Mindegree=60,
                    DepartmentId=1,
                },
                  new Course
                {
                    Id=3,
                    Name="CyS",
                    Degree=100,
                    Mindegree=60,
                    DepartmentId=2,
                },
                   new Course
                {
                    Id=4,
                    Name=".Net",
                    Degree=100,
                    Mindegree=60,
                    DepartmentId=3,
                },

            });

        }
    }
}
