using System;
using CineApp.Models;
using CineApp.Controllers;
using CineApp.Views;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineApp.Views
{
    public class EntradaView
    {
        private EntradaController controller;

        private List<Funcion> funciones;

        public EntradaView(List<Entrada> entradas, List<Funcion> funciones)
        {
            controller = new EntradaController(entradas);
            this.funciones = funciones;
        }
    }
}
