using DA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IInstructorBL:IBasicOperation<Instructor>
    {
        List<Instructor> GetAll(int DepartmentId);

        Instructor? GetById(int id);
    }
}
