using CineApp.Models;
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
            cine.Empleados.Add(new Empleado("Juan", "12345"));
            cine.Empleados.Add(new Empleado("Maria", "abcd"));

            cine.Salas.Add(new Sala(1, 1, 230));
            cine.Salas.Add(new Sala(2, 2, 230));
            cine.Salas.Add(new Sala(3, 3, 230));

            cine.Peliculas.Add(new Pelicula(1, "Duna: Parte 2", "Ciencia Ficción", 166, "+13", "Español", 2024));
            cine.Peliculas.Add(new Pelicula(2, "Kung Fu Panda 4", "Animación", 94, "ATP", "Español", 2024));
            cine.Peliculas.Add(new Pelicula(3, "Godzilla vs Kong 2", "Acción", 115, "+13", "Ingles subtitulada", 2024));
            cine.Peliculas.Add(new Pelicula(4, "Inside Out 2", "Animación", 100, "ATP", "Español", 2024));
            cine.Peliculas.Add(new Pelicula(5, "Deadpool y Wolverine", "Acción", 128, "+16", "Español", 2024));
            cine.Peliculas.Add(new Pelicula(6, "El Planeta de los Simios", "Ciencia Ficción", 145, "+13", "Ingles subtitulada", 2024));
            cine.Peliculas.Add(new Pelicula(7, "Alien: Romulus", "Terror", 119, "+16", "Español", 2024));
            cine.Peliculas.Add(new Pelicula(8, "Beetlejuice Beetlejuice", "Comedia", 104, "+13", "Español", 2024));
            cine.Peliculas.Add(new Pelicula(9, "Transformers One", "Animación", 104, "ATP", "Español", 2024));
            cine.Peliculas.Add(new Pelicula(10, "Joker: Folie à Deux", "Drama", 138, "+16", "Español", 2024));

            cine.Funciones.Add(new Funcion(1, cine.Peliculas[0], cine.Salas[0], DateTime.Today, DateTime.Today.AddHours(2), 12000, 160));
            cine.Funciones.Add(new Funcion(2, cine.Peliculas[1], cine.Salas[1], DateTime.Today, DateTime.Today.AddHours(2), 12000, 180));
            cine.Funciones.Add(new Funcion(3, cine.Peliculas[2], cine.Salas[2], DateTime.Today,DateTime.Today.AddHours(2), 12000, 180));

            cine.Adicionales.Add(new Adicional(1, "Pochoclos", 9000, 34, "Comida"));
            cine.Adicionales.Add(new Adicional(2, "Gaseosa", 1900, 22, "Bebida"));
            cine.Adicionales.Add(new Adicional(3, "Nachos", 7000, 12, "Comida"));
        }

        public Cine ObtenerCine()
        {
            return cine;
        }
    }
}
