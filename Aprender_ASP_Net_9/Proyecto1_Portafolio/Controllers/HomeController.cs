using Microsoft.AspNetCore.Mvc;
using Proyecto1_Portafolio.Models;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Proyecto1_Portafolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            PersonasModels persona = new()
            {
                Profesion = "Ingeniero de Sistemas",
                Nombre = "Jose Carlos Obeso Camones",
                Edad = 16,
                Resumen = "Ingeniero de Sistemas con experiencia en desarrollo de software y gestión de proyectos. Apasionado por la tecnología y la innovación, con habilidades en liderazgo y trabajo en equipo.",
                Tituloweb = "Portafolio de Jose Carlos Obeso Camones",
                Organizacion = "Universidad Nacional de Ingeniería"
            };


            return View(persona);
        }


        public IActionResult Index1()
        {
            var ProyectosLista = ObtenerProyectos().Take(2).ToList;
            var Modelo = new HomeIndexViewModel
            {
               // Proyectos = ProyectosLista
            };
            return View();
        }



        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        private  List<Proyecto> ObtenerProyectos()
        {
            // Aquí puedes obtener los proyectos desde una base de datos, un archivo o cualquier otra fuente de datos.
            // Por simplicidad, vamos a crear una lista de proyectos de ejemplo.
            var proyectos = new List<Proyecto>
            {
                new Proyecto
                {
                    Titulo = "Proyecto 1",
                    Descripcion = "Descripción del Proyecto 1",
                    ImagenURL = "/images/proyecto1.jpg",
                    Link = "https://www.ejemplo.com/proyecto1"
                },
                new Proyecto
                {
                    Titulo = "Proyecto 2",
                    Descripcion = "Descripción del Proyecto 2",
                    ImagenURL = "/images/proyecto2.jpg",
                    Link = "https://www.ejemplo.com/proyecto2"
                },
                new Proyecto
                {
                    Titulo = "Proyecto 3",
                    Descripcion = "Descripción del Proyecto 3",
                    ImagenURL = "/images/proyecto3.jpg",
                    Link = "https://www.ejemplo.com/proyecto3"
                }
            };
            return proyectos;
        }   




    }
}
