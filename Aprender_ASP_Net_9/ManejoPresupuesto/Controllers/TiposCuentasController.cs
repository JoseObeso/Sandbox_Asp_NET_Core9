using Dapper;
using ManejoPresupuesto.Models;
using ManejoPresupuesto.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace ManejoPresupuesto.Controllers
{
    public class TiposCuentasController : Controller
    {
        private IRepositorioTiposCuentas repositorioTiposCuentas;

        //private readonly string ConexionSQL;
        //private List<dynamic> QueryList;


        //public TiposCuentasController(IConfiguration configuration)
        //{

        //    ConexionSQL = configuration.GetConnectionString("DefaultConnectionServer95");


        //}

        //public IActionResult Index()
        //{



        //    using (var Conexion = new SqlConnection(ConexionSQL))
        //    {
        //        QueryList = Conexion.Query("Select Id, Nombre from TiposCuentas").ToList();

        //    }

        //    return View(QueryList);
        //}



        public TiposCuentasController(IRepositorioTiposCuentas repositorioTiposCuentas)
        {
            this.repositorioTiposCuentas = repositorioTiposCuentas;
        }



        public async Task<IActionResult> Index()
        {

            var tiposCuentas = await repositorioTiposCuentas.Obtener();
            return View(tiposCuentas);


           
        }


        [HttpGet]
        public async Task<IActionResult> Crear()
        {


            return View();
        }




        public async Task<IActionResult> Crear(TiposCuentas tipos)
        {


            //  var Yaexiste = await repositorioTiposCuentas.Existe(tipos.Nombre);
            var Yaexiste = await repositorioTiposCuentas.Existe(tipos.Nombre);
            if (Yaexiste)
            {
                ModelState.AddModelError(nameof(tipos.Nombre),
                    $"El nombre {tipos.Nombre} ya existe");
                return View(tipos);
            }

            else
            {
                if (!ModelState.IsValid)
                {
                    // return View();
                    //tipos.Nombre = ("Credito").ToUpper();
                    if (tipos.Nombre is not null)
                    {
                        await repositorioTiposCuentas.Crear(tipos);
                    }
                    
                }


            }
                return View();
        }



        [HttpGet]

        public async Task<IActionResult> VerificarExisteTipoCuenta(string nombre)
        {
            var yaExisteTipocuenta = await repositorioTiposCuentas.Existe(nombre);
            if (yaExisteTipocuenta)
            {
                return Json($"El nombre {nombre} ya existe");
            }
            return Json(true);



        }


        [HttpGet]
        public async Task<IActionResult> Editar(int Id)
        {

            var tipocuenta = new TiposCuentas();
          

            if (tipocuenta is null)
                            
            {
                return RedirectToAction("Index");


            }

            tipocuenta.Nombre = await repositorioTiposCuentas.ObtenerDatos(Id);

            return View(tipocuenta);
        }




        [HttpPost]
        public async Task<IActionResult> Editar(TiposCuentas tiposCuentas)
        {
            if (tiposCuentas is null)
            {
                return RedirectToAction("Index");
            }
            await repositorioTiposCuentas.Actualizar(tiposCuentas);
            return RedirectToAction("Index");
        }



        [HttpGet]
        public async Task<IActionResult> Borrar(int Id)
        {

            var tipocuenta = new TiposCuentas();


            if (tipocuenta is null)

            {
                return RedirectToAction("Index");


            }

            tipocuenta.Nombre = await repositorioTiposCuentas.ObtenerDatos(Id);

            return View(tipocuenta);
        }



        [HttpPost]
        public async Task<IActionResult> Borrar(TiposCuentas tiposCuentas)
        {
            if (tiposCuentas is null)
            {
                return RedirectToAction("Index");
            }
            await repositorioTiposCuentas.Borrar(tiposCuentas.Id);
            return RedirectToAction("Index");
        }


        public  async Task<IActionResult> Ordenar([FromBody] int[] Ids)
        {
            return Ok();
        }









    }
}
