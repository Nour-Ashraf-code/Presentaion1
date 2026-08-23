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
    public class DepartmentConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(d=>d.Id);

            builder.Property(d=>d.Name)
                .HasColumnType("VARCHAR")
                .HasMaxLength(100);

            builder.Property(d=>d.Manager_Name)
                .HasColumnType("VARCHAR")
                .HasMaxLength(30);
            builder.Property(d => d.HireDate)
                .HasColumnType("date");
            builder.HasData(new List<Department>
            {
                new Department
                {
                    Id = 1,
                    Name="Depa1",
                    Manager_Name="Nour",
                    Manager_Id=null,
                    HireDate=null,
                },
                 new Department
                {
                    Id = 2,
                    Name="Depa2",
                    Manager_Name="Malek",
                    Manager_Id=null,
                    HireDate=null,
                },
                  new Department
                {
                    Id = 3,
                    Name="Depa3",
                    Manager_Name="Mohamed",
                    Manager_Id=null,
                    HireDate=null,
                },
            });

        }
    }
}
