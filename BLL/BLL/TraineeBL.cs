using BLL.Interfaces;
using DA;
using DA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.BLL
{
    public class TraineeBL(AppDbContext context) : ITraineeBL
    {
        public void Add(Trainee t)
        {
            context.Trainees.Add(t);
            context.SaveChanges();
        }

        public List<Trainee> GetAll()
        {
            return context.Set<Trainee>().ToList();
        }
    }
}
