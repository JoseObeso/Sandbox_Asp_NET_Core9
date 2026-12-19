namespace ManejoPresupuesto.Models
{
    public class Categoria 
    {


        public int Id { get; set; }
        public string Nombre { get; set; }

        // public TipoOperacion TipoOperacionId { get; set; }
        public int TipoOperacionId { get; set; }


        public int UsuarioId { get; set; }





    }
}
