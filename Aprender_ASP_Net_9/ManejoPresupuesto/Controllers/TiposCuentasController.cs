using ManejoPresupuesto.Models;
using Microsoft.AspNetCore.Mvc;

namespace ManejoPresupuesto.Controllers
{
    public class TiposCuentasController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Crear()
        {
            var Modelo = new TiposCuentas
            {
                Edad = 18
            };


            return View(Modelo);
        }

        [HttpPost]
        public IActionResult Crear(TiposCuentas tiposCuentas)
        {

            if (!ModelState.IsValid)
            {
                return View(tiposCuentas);
            }

            return View();
        }



    }
}
