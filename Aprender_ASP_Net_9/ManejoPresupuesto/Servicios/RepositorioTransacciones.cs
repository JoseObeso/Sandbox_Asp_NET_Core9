using Dapper;
using ManejoPresupuesto.Models;
using Microsoft.Data.SqlClient;

namespace ManejoPresupuesto.Servicios
{
    public interface IRepositorioTransacciones
    {
        Task Actualizar(Transaccion transaccion, decimal MontoAnterior, int CuentaIdAnterior);
        Task Crear(Transaccion transaccion);
      
        Task<IEnumerable<IndexTransaccionViewModel>> Listar();
    }


    public class RepositorioTransacciones :IRepositorioTransacciones
    {
        private readonly string coneccionString;

        public RepositorioTransacciones(IConfiguration configuration)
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

        public async Task Crear(Transaccion transaccion)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            var id = await conecction.QuerySingleAsync<int>(@"Transaccion_Insertar",
                new
                {
                    transaccion.FechaTransaccion,
                    transaccion.CategoriaId,
                    transaccion.Monto,
                    transaccion.Nota,
                    transaccion.CuentaId
                },
                commandType: System.Data.CommandType.StoredProcedure);
            conecction.Close();
            transaccion.Id = id;
        }


        

        public async Task Actualizar(Transaccion transaccion, decimal MontoAnterior, int CuentaIdAnterior)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            var id = await conecction.ExecuteAsync(@"Transaccion_Actualizar",
                new
                {
                    transaccion.Id,
                    transaccion.FechaTransaccion,
                    transaccion.CategoriaId,
                    transaccion.Monto,
                    transaccion.Nota,
                    transaccion.CuentaId,
                    MontoAnterior,
                    CuentaIdAnterior
                },
                commandType: System.Data.CommandType.StoredProcedure);
            conecction.Close();
            
        }

        public async Task<IEnumerable<IndexTransaccionViewModel>> Listar()
 
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            return await conecction.QueryAsync<IndexTransaccionViewModel>(@" select * from V_transaccion");
        }





    }










}
