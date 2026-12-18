using Dapper;
using ManejoPresupuesto.Models;
using Microsoft.Data.SqlClient;

namespace ManejoPresupuesto.Servicios
{

    public interface IRepositorioCuentas
    {
        Task Crear(Cuenta cuenta);
        Task<IEnumerable<Cuenta>> Listar();
      //  Task<IEnumerable<Cuenta>> ListarTotal();
    }

    public class RepositorioCuentas : IRepositorioCuentas
    {
        private readonly string coneccionString;

        public RepositorioCuentas(IConfiguration configuration)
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

        public async Task Crear(Cuenta cuenta)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            var id = await conecction.QuerySingleAsync<int>(@" INSERT INTO CUENTAS (Nombre, TipocuentaID, Balance, Descripcion) VALUES (@Nombre, @TipocuentaId, @Balance, @Descripcion); SELECT SCOPE_IDENTITY()", cuenta);
            conecction.Close();
            cuenta.Id = id;
        }


        public async Task<IEnumerable<Cuenta>> Listar()
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            return await conecction.QueryAsync<Cuenta>(@"SELECT CUENTAS.Id, CUENTAS.Nombre, TC.Nombre as TipoCuenta, CUENTAS.Balance, Descripcion FROM CUENTAS INNER JOIN TIPOSCUENTAS TC ON TC.ID = CUENTAS.TIPOCUENTAID;");
        }


        //public async Task<IndiceCuentaViewModel> ListarTotal()
        //{
        //    using var conecction = new SqlConnection(coneccionString);
        //    conecction.Open();
        //    return await conecction.QueryFirstAsync<IndiceCuentaViewModel>(@" SELECT SUM(CUENTAS.Balance) as BalanceTotal FROM CUENTAS  INNER JOIN TIPOSCUENTAS TC  ON TC.ID = CUENTAS.TIPOCUENTAID;");
        //}



    }
}
