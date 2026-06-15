using CineApp.Models;
using CineApp.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineApp.Controllers
{
    public class CineController
    {
        private Cine cine;

        public CineController(Cine cine)
        {
            this.cine = cine;
            CargarDatos();
        }

        private void CargarDatos()
        {
        }

        public Cine ObtenerCine()
        {
            return cine;
        }
    }
}
