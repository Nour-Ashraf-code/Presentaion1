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
    public class TraineeConfig : IEntityTypeConfiguration<Trainee>
    {
        public void Configure(EntityTypeBuilder<Trainee> builder)
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Name)
                .HasColumnType("VARCHAR")
                .HasMaxLength(30);
            builder.Property(t => t.Address)
                .HasColumnType("VARCHAR")
                .HasMaxLength(120);
            builder.HasData(new List<Trainee>
            {
                new Trainee
                {
                    Id=1,
                    Name="trainee1",
                    Address="Address1"
                },
                new Trainee
                {
                    Id=2,
                    Name="trainee2",
                    Address="Address2"
                },
                new Trainee
                {
                    Id=3,
                    Name="trainee3",
                    Address="Address3"
                },
                new Trainee
                {
                    Id=4,
                    Name="trainee4",
                    Address="Address4"
                },
                new Trainee
                {
                    Id=5,
                    Name="trainee5",
                    Address="Address5"
                },
                new Trainee
                {
                    Id=6,
                    Name="trainee6",
                    Address="Address6"
                },

            });


        }
    }
}
