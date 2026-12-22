using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Aprender_Conexion_ConsoleSQLServer
{
    internal class ConexionDAL
    {
        public ConexionDAL()
        {



 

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
