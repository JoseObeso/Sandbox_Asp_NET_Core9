using Dapper;
using ManejoPresupuesto.Models;
using ManejoPresupuesto.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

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



        public IActionResult Index()
        {
            return View();
        }


        public async Task<IActionResult> Crear(TiposCuentas tipos)
        {

            if (!ModelState.IsValid)
            {
                // return View();
                tipos.Nombre = "Patricia Carrascal";
                await repositorioTiposCuentas.Crear(tipos);
            }
            return View();
        }






        //[HttpPost]
        //public async Task<IActionResult> Crear(TiposCuentas tiposCuentas)
        //{

        //    //var Modelo = new TiposCuentas
        //    //{
        //    //    Edad = 18
        //    //};
        //    //return View(Modelo);
        //    if (!ModelState.IsValid)
        //    {
        //        return View(tiposCuentas);
        //    }
        //    return View();
        //}

        


    }
}
