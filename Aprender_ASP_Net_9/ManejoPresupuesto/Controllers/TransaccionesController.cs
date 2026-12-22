using ManejoPresupuesto.Models;
using ManejoPresupuesto.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ClientModel.Primitives;

namespace ManejoPresupuesto.Controllers
{
    public class TransaccionesController : Controller
    {
        public IRepositorioTransacciones RepositorioTransacciones { get; }
        public IRepositorioCuentas Repositoriocuentas { get; }
        private readonly Irepositoriocategorias repositoriocategorias;


        public TransaccionesController(IRepositorioTransacciones repositorioTransacciones, IRepositorioCuentas repositoriocuentas, Irepositoriocategorias repositoriocategorias)
        {
            RepositorioTransacciones = repositorioTransacciones;
            Repositoriocuentas = repositoriocuentas;
            this.repositoriocategorias = repositoriocategorias;
        }



        public async Task<IActionResult> Index()
        {


            var modelo = await RepositorioTransacciones.Listar();

            return View(modelo);


        }

        
        private async Task<IEnumerable<SelectListItem>> ObtenerCuentas()
        {
            var cuentas = await Repositoriocuentas.Listar();
            return cuentas.Select(x => new SelectListItem(x.Nombre, x.Id.ToString()));
        }

        private async Task<IEnumerable<SelectListItem>> FiltrarCategorias(TipoOperacion tipoOperacionId)
        {
            var Categorias = await repositoriocategorias.ListarporCategorias(tipoOperacionId);
            return Categorias.Select(x => new SelectListItem(x.Nombre, x.Id.ToString()));
        }
         

        [HttpPost]
        public async Task<IActionResult> MostrarCategorias([FromBody] TipoOperacion tipoOperacion)
        {
            var categorias = await FiltrarCategorias(tipoOperacion);
            return Ok(categorias);
        }


        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            var modelo = new TransaccionViewModel();
            modelo.Cuentas = await ObtenerCuentas();
            modelo.Categorias = await FiltrarCategorias((TipoOperacion)modelo.TipoOperacionId);
            return View(modelo);
        }


        [HttpPost]
        public async Task<IActionResult> Crear(TransaccionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                modelo.Cuentas = await ObtenerCuentas();
                modelo.Categorias = await FiltrarCategorias((TipoOperacion)modelo.TipoOperacionId);
                return View(modelo);
            }
            var Cuentas = await ObtenerCuentas();
            if (Cuentas is null)
            {
                return RedirectToAction("Index");
            }
            var categorias = await FiltrarCategorias((TipoOperacion)modelo.TipoOperacionId);
            if (categorias is null)
            {
                return RedirectToAction("Index");
            }
            await RepositorioTransacciones.Crear(modelo);
            return RedirectToAction("Index");
        }







        public IActionResult Editar()
        {
            return View();
        }


        public IActionResult Borrar()
        {
            return View();
        }
    }
}
