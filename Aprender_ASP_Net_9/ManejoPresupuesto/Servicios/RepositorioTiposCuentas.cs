using Dapper;
using ManejoPresupuesto.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ManejoPresupuesto.Servicios
{

    public interface IRepositorioTiposCuentas
    {
        Task<IEnumerable<TiposCuentas>> Actualizar(TiposCuentas tiposCuentas);
        Task<int> Borrar(int Id);
        Task Crear(TiposCuentas tiposCuentas);
        Task<bool> Existe(string Nombre);
        Task<IEnumerable<TiposCuentas>> Obtener();
        Task<string> ObtenerDatos(int Id);
        Task Ordenar(IEnumerable<TiposCuentas> tipocuentaOrdenados);
    }


    public class RepositorioTiposCuentas : IRepositorioTiposCuentas
    {
        private readonly string coneccionString;

        public RepositorioTiposCuentas(IConfiguration configuration)
        {
            try
            {
                using var Coneccion = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
                coneccionString = configuration.GetConnectionString("DefaultConnection");
            }
            catch (Exception)
            {
                using var Coneccion = new SqlConnection(configuration.GetConnectionString("DefaultConnectionServer95"));
                coneccionString = configuration.GetConnectionString("DefaultConnectionServer95");
            }
        }

        public async Task Crear(TiposCuentas tiposCuentas)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            var id = await conecction.QuerySingleAsync<dynamic>(@" INSERT INTO TiposCuentas(Nombre) VALUES (@Nombre); SELECT SCOPE_IDENTITY()", tiposCuentas);
            conecction.Close();
        }



        public async Task<bool> Existe(string Nombre)
        {
            using var Coneccion = new SqlConnection(coneccionString);
            var existe = await Coneccion.QueryFirstOrDefaultAsync<string>("select 1 from tiposcuentas where Nombre = @Nombre", new { Nombre });
            return existe == "1";
        }


        public async Task<IEnumerable<TiposCuentas>> Obtener()
        {
            using var conecction = new SqlConnection(coneccionString);
            return await conecction.QueryAsync<TiposCuentas>(@"select Id, Nombre from TiposCuentas");


        }


        public async Task<string> ObtenerDatos(int Id)
        {
            using var conecction = new SqlConnection(coneccionString);
            return await conecction.QueryFirstOrDefaultAsync<string>(
                @"select Nombre from TiposCuentas where Id = @id", new { id = Id });
        }   



        public async Task<IEnumerable<TiposCuentas>> Actualizar(TiposCuentas tiposCuentas)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            return await conecction.QueryAsync<TiposCuentas>(@"update TiposCuentas set Nombre = @Nombre where Id = @Id", tiposCuentas);

        }

        public async Task<int> Borrar(int Id)
        {
            using var conecction = new SqlConnection(coneccionString);
            return await conecction.ExecuteAsync("delete from TiposCuentas where Id = @id", new { id = Id });
        }

        public async Task Ordenar(IEnumerable<TiposCuentas> tipocuentaOrdenados)
        {
            using var conecction = new SqlConnection(coneccionString);
            var Query = "Update TiposCuentas set Orden = @Orden where Id = @Id";
            await conecction.ExecuteAsync(Query, tipocuentaOrdenados);

        }






    }
}
