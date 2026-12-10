using Dapper;
using ManejoPresupuesto.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ManejoPresupuesto.Servicios
{

    public interface IRepositorioTiposCuentas
    {
        Task Crear(TiposCuentas tiposCuentas);
    }


    public class RepositorioTiposCuentas : IRepositorioTiposCuentas
    {
        private readonly string coneccionString;
        public RepositorioTiposCuentas(IConfiguration configuration)
        {
            coneccionString = configuration.GetConnectionString("DefaultConnectionServer95");
        }

        public async Task Crear(TiposCuentas tiposCuentas)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            var id = await conecction.QuerySingleAsync<dynamic>(@" INSERT INTO TiposCuentas(Nombre) VALUES (@Nombre); SELECT SCOPE_IDENTITY()", tiposCuentas);
            conecction.Close();
        }
    }
}
