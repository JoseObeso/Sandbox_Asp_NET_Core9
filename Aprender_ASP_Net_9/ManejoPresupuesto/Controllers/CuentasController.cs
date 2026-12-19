using AutoMapper;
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
        private readonly IMapper mapper;

        public CuentasController(IRepositorioTiposCuentas repositoriosTiposCuentas, IRepositorioCuentas repositorioCuentas, IMapper mapper)
        {

            this.repositoriosTiposCuentas = repositoriosTiposCuentas;
            this.repositorioCuentas = repositorioCuentas;
            this.mapper = mapper;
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
            var modelo = await repositorioCuentas.Listar();
            return View(modelo);
        }


        [HttpGet]
        public async Task<IActionResult> Editar(int Id)
        {
            var cuenta = new Cuenta();
            if (cuenta is null)
            {
                return RedirectToAction("Index");
            }
            cuenta = await repositorioCuentas.ObtenerParaActualizar(Id);
            //var modelo = new CuentaCreacionViewModel()
            //{
            //    Id = cuenta.Id,
            //    Nombre = cuenta.Nombre,
            //    Balance = cuenta.Balance,
            //    Descripcion = cuenta.Descripcion,
            //    TipocuentaId = cuenta.TipocuentaId
            //};

            // para simplificar se usa la utilidad mapper
            var modelo = mapper.Map<CuentaCreacionViewModel>(cuenta);

            var tiposcuentas = await repositoriosTiposCuentas.Obtener();
            modelo.TiposCuentas = tiposcuentas.Select(x => new SelectListItem(x.Nombre, x.Id.ToString()));
            return View(modelo);
        }



        [HttpPost]
        public async Task<IActionResult> Editar(Cuenta cuenta)
        {
            if (cuenta is null)
            {
                return RedirectToAction("Index");
            }
            await repositorioCuentas.ActualizarCuenta(cuenta);
            return RedirectToAction("Index");
        }





        public async Task<IActionResult> Borrar(int Id)
        {
            var cuenta = new Cuenta();
            if (cuenta is null)
            {
                return RedirectToAction("Index");
            }
            cuenta = await repositorioCuentas.ObtenerParaActualizar(Id);
            var modelo = mapper.Map<CuentaCreacionViewModel>(cuenta);
            var tiposcuentas = await repositoriosTiposCuentas.Obtener();
            modelo.TiposCuentas = tiposcuentas.Select(x => new SelectListItem(x.Nombre, x.Id.ToString()));
            return View(modelo);


        }

        [HttpPost]
        public async Task<IActionResult> BorrarCuenta(int Id)
        {

            await repositorioCuentas.BorrarCuenta(Id);
            return RedirectToAction("Index");
        }


    }
}
