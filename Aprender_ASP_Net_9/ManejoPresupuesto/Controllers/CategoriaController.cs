using ManejoPresupuesto.Models;
using ManejoPresupuesto.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ManejoPresupuesto.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly Irepositoriocategorias repositoriocategorias;

        public CategoriaController(Irepositoriocategorias repositoriocategorias)
        {
            this.repositoriocategorias = repositoriocategorias;
        }

        [HttpGet]
        public IActionResult Crear()
        {
            
            
            
            return View();

        }

        [HttpPost]
        public async Task<IActionResult> Crear(Categoria categoria)
        {

            if (!ModelState.IsValid)
            {
                return View(categoria);
            }

            await repositoriocategorias.Crear(categoria);

            return View("Index");

            



        }








        public IActionResult Index()
        {
            return View();
        }





    }
}
