using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;



namespace PruebaConexion
{
    class conexionSQLServer
    {

        public conexionSQLServer()
        {
            SqlCommand sqlCommand = null;
            SqlDataReader dataReader = null;

            try
            {

                SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=asistencia;Persist Security Info=True;User ID=sa; Password=12345678");
                conn.Open();
                Console.WriteLine("Conexion OK");
                

            }
            catch (Exception ex)
            {

                Console.WriteLine("Fallo conexion", ex.Message.ToString());
                throw;
            }




        }



    }
}
