using DA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IDepartmentBL:IBasicOperation<Department>
    {
        Department? GetByIdWithInstructors(int id);
    }
}
