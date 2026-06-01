using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineApp.Interfaces
{
    public interface IReportable
    {
        string Listar();
        string Buscar(string nombre);
    }
}
