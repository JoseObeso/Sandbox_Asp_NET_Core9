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
            return View();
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
