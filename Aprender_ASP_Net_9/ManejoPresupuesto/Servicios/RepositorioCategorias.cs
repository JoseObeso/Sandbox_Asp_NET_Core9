using Dapper;
using ManejoPresupuesto.Models;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;

namespace ManejoPresupuesto.Servicios
{
    public interface Irepositoriocategorias
    {
        Task Crear(Categoria categoria);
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
            var id = await conecction.QuerySingleAsync<int>(@" insert into Categorias(Nombre, TipoOperacionId, UsuarioId) values (@Nombre, @TipoOperacionId, @UsuarioId) SELECT SCOPE_IDENTITY()", categoria);
            conecction.Close();
            categoria.Id = id;
        }



    }
}
