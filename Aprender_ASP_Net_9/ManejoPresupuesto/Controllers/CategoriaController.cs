using AutoMapper;
using ManejoPresupuesto.Models;
using ManejoPresupuesto.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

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
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Index()
        {
            var modelo = await repositoriocategorias.Listar();
            return View(modelo);
        }




        [HttpGet]
        public async Task<IActionResult> Editar(int Id)
        {
            var categoria = new Categoria();
            if (categoria is null)
            {
                return RedirectToAction("Index");
            }
            categoria = await repositoriocategorias.ObtenerParaActualizar(Id);
            return View(categoria);
        }


        [HttpPost]
        public async Task<IActionResult> Editar(Categoria categoria)
        {
            if (categoria is null)
            {
                return RedirectToAction("Index");
            }
            await repositoriocategorias.ActualizarCategoria(categoria);
            return RedirectToAction("Index");
        }





        [HttpGet]
        public async Task<IActionResult> Eliminar(int Id)
        {
            var categoria = new Categoria();
            if (categoria is null)
            {
                return RedirectToAction("Index");
            }
            categoria = await repositoriocategorias.ObtenerParaActualizar(Id);
            return View(categoria);
        }


        [HttpPost]
        public async Task<IActionResult> Eliminar(Categoria categoria)
        {
            
            await repositoriocategorias.BorrarCategoria(categoria.Id);
            return RedirectToAction("Index");
        }

    }
}
