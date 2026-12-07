using Microsoft.AspNetCore.Mvc;
using Proyecto1_Portafolio.Models;
using System.Diagnostics;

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

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
