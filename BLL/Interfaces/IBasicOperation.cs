using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IBasicOperation<T>
    {
        List<T> GetAll();
        public void Add(T item);
    }
}
