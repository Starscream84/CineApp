using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineApp.Models
{
    public class Cine
    {
        public string Nombre { get; set; }
        public List<Empleado> Empleados { get; set; }
        public List<Sala> Salas { get; set; }
        public List<Pelicula> Peliculas { get; set; }
        public List<Funcion> Funciones { get; set; }
        public List<Entrada> Entradas{ get; set; }
        public List<Venta> Ventas { get; set; }
        public List<Adicional> Adicionales { get; set; }

        public Cine(string nombre)
        {
            Nombre = nombre;
            Empleados = new List<Empleado>();
            Salas = new List<Sala>();
            Peliculas = new List<Pelicula>();
            Funciones = new List<Funcion>();
            Entradas = new List<Entrada>();
            Ventas = new List<Venta>();
            Adicionales = new List<Adicional>();
        }

        
    }
}
