using Dapper;
using ManejoPresupuesto.Models;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;

namespace ManejoPresupuesto.Servicios
{
    public interface Irepositoriocategorias
    {
        Task ActualizarCategoria(Categoria categoria);
        Task BorrarCategoria(int Id);
        Task Crear(Categoria categoria);
        Task<IEnumerable<Categoria>> Listar();
        Task<IEnumerable<Categoria>> ListarporCategorias(TipoOperacion tipoOperacionId);
        Task<Categoria> ObtenerParaActualizar(int Id);
    }


    public class RepositorioCategorias : Irepositoriocategorias
    {
        private readonly string coneccionString;

        public RepositorioCategorias(IConfiguration configuration)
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


        public async Task Crear(Categoria categoria)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            var id = await conecction.QuerySingleAsync<int>(@" insert into Categorias(Nombre, TipoOperacionId, UsuarioId) values (UPPER(@Nombre), @TipoOperacionId, @UsuarioId) SELECT SCOPE_IDENTITY()", categoria);
            conecction.Close();
            categoria.Id = id;
        }

        public async Task<IEnumerable<Categoria>> Listar()
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            return await conecction.QueryAsync<Categoria>(@"  SELECT Id, Nombre, TipoOperacionId, case when TipoOperacionId = 1 then 'Ingreso' else 'Gasto' end as Tipooperacion  FROM Categorias   where habilitado = 1");
        }


        public async Task<Categoria> ObtenerParaActualizar(int Id)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            return await conecction.QueryFirstOrDefaultAsync<Categoria>(@"SELECT  * FROM Categorias  where ID = @Id;", new { id = Id });
        }

        public async Task ActualizarCategoria(Categoria categoria)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            await conecction.ExecuteAsync(@" update categorias set Nombre = UPPER(@Nombre), TipoOperacionId = @TipoOperacionId, Dfechaedicion = getdate() where Id = @id;", categoria);
        }

        public async Task BorrarCategoria(int Id)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            await conecction.ExecuteAsync(@"update categorias set Habilitado = '0'  where Id = @id;", new { id = Id });
        }


        public async Task<IEnumerable<Categoria>> ListarporCategorias(TipoOperacion tipoOperacionId)
        {
            using var conecction = new SqlConnection(coneccionString);
            conecction.Open();
            return await conecction.QueryAsync<Categoria>(@"  SELECT Id, Nombre, TipoOperacionId, case when TipoOperacionId = 1 then 'Ingreso' else 'Gasto' end as Tipooperacion FROM Categorias   where habilitado = 1 and TipoOperacionId = @tipoOperacionId", new { tipoOperacionId });
        }

       

    }
}
