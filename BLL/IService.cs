using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.BLL
{
    public interface IService<T>
    {
        List<T> GetAll();
        T GetById(int id);
    }
}
