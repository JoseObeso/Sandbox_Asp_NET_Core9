using AprenderAspNET9_Bootstrap.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AprenderAspNET9_Bootstrap.Controllers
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



        public IActionResult Columnas()
        {
            return View();
        }



        public IActionResult Imagenes()
        {
            return View();
        }


        public IActionResult Colores()
        {
            return View();
        }

        public IActionResult Tablas()
        {
            return View();
        }


        public IActionResult Tamanios()
        {
            return View();
        }


        public IActionResult Formularios()
        {
            return View();
        }


        public IActionResult Espacios()
        {
            return View();
        }


        public IActionResult Texto()
        {
            return View();
        }

        public IActionResult Accordion()
        {
            return View();
        }

        public IActionResult Alertas()
        {
            return View();
        }

        public IActionResult Carrusel()
        {
            return View();
        }


        public IActionResult Menulateral()
        {
            return View();
        }


        public IActionResult Botones()
        {
            return View();
        }



    }
}
