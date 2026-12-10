using Dapper;
using ManejoPresupuesto.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ManejoPresupuesto.Controllers
{
    public class TiposCuentasController : Controller
    {

        private readonly string ConexionSQL;


        public TiposCuentasController(IConfiguration configuration)
        {

            ConexionSQL = configuration.GetConnectionString("DefaultConnection");


        }

        public IActionResult Index()
        {

            
            using (var Conexion = new SqlConnection(ConexionSQL))
            {
                var query  = Conexion.Query("Select 1").FirstOrDefault();

            }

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
