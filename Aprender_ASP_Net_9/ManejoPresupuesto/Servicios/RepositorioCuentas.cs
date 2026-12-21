using Dapper;
using ManejoPresupuesto.Models;
using Microsoft.Data.SqlClient;

namespace ManejoPresupuesto.Servicios
{

    public interface IRepositorioCuentas
    {
       
        Task ActualizarCuenta(Cuenta cuenta);
        Task BorrarCuenta(int Id);
        Task Crear(Cuenta cuenta);

        Task<IEnumerable<Cuenta>> Listar();

        Task<Cuenta> ObtenerParaActualizar(int Id);
      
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
            return await conecction.QueryAsync<Cuenta>(@"SELECT CUENTAS.Id, CUENTAS.Nombre, TC.Nombre as TipoCuenta, CUENTAS.Balance, Descripcion FROM CUENTAS INNER JOIN TIPOSCUENTAS TC ON TC.ID = CUENTAS.TIPOCUENTAID WHERE CUENTAS.Habilitado = '1'");
        }



        public async Task<Cuenta> ObtenerParaActualizar(int Id)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            return await conecction.QueryFirstOrDefaultAsync<Cuenta>(@"SELECT  Nombre, Balance, TipocuentaId, Descripcion FROM CUENTAS  where ID = @Id;", new { id = Id });
        }


        public async Task ActualizarCuenta(Cuenta cuenta)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            await conecction.ExecuteAsync(@" update Cuentas set Nombre = @Nombre, TipocuentaId = @TipocuentaId, Balance = @Balance, Descripcion = @Descripcion, Dfechaedicion = getdate() where Id = @id;", cuenta);
        }



        public async Task BorrarCuenta(int Id)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            await conecction.ExecuteAsync(@"update Cuentas set Habilitado = '0'  where Id = @id;", new { id = Id });
        }


    }
}
