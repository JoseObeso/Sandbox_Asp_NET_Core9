using ManejoPresupuesto.Models;
using ManejoPresupuesto.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.RegularExpressions;



namespace ManejoPresupuesto.Controllers
{
    public class CuentasController : Controller
    {
        private IRepositorioTiposCuentas repositoriosTiposCuentas;
        private IRepositorioCuentas repositorioCuentas;

        public CuentasController(IRepositorioTiposCuentas repositoriosTiposCuentas, IRepositorioCuentas repositorioCuentas)
        {

            this.repositoriosTiposCuentas = repositoriosTiposCuentas;
            this.repositorioCuentas = repositorioCuentas;

        }





        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            var tiposcuentas = await repositoriosTiposCuentas.Obtener();
            var modelo = new CuentaCreacionViewModel
            {
                TiposCuentas = tiposcuentas.Select(x => new SelectListItem(x.Nombre, x.Id.ToString()))
            };
            return View(modelo);
        }



        [HttpPost]
        public async Task<IActionResult> Crear(CuentaCreacionViewModel cuenta)
        {


            if (cuenta == null)
            {
                RedirectToAction("Index", "Cuentas");

            }


            if (!ModelState.IsValid)
            {

                cuenta.TiposCuentas = await ObtenerTiposCuentas();
                return View(cuenta);
            }

            await repositorioCuentas.Crear(cuenta);
            return RedirectToAction("Index");



        }

        private async Task<IEnumerable<SelectListItem>> ObtenerTiposCuentas()
        {
            var tiposcuentas = await repositoriosTiposCuentas.Obtener();
            var modelo = new CuentaCreacionViewModel
            {
                TiposCuentas = tiposcuentas.Select(x => new SelectListItem(x.Nombre, x.Id.ToString()))
            };

            return tiposcuentas.Select(x => new SelectListItem(x.Nombre, x.Id.ToString()));
        }


        public async Task<IActionResult> Index()
        {
           // var cuentasConTipoCuentas = await repositorioCuentas.Listar();

        
            
            var modelo = await repositorioCuentas.Listar();

            return View(modelo);
        }

    }
}
