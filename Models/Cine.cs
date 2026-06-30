using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CineApp.Interfaces;

namespace CineApp.Models
{
    public class Cine : IEntidad
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public Cine(string nombre)
        {
            Nombre = nombre;
        }   
    }
}
