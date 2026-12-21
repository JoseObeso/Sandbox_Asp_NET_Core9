using System.ComponentModel.DataAnnotations;

namespace ManejoPresupuesto.Models
{
    public class Categoria 
    {


        public int Id { get; set; }

        [Display(Name = "Describra el Nombre de la Categoria")]
        public string Nombre { get; set; }


        [Display(Name ="Tipo de Operacion")]
        public TipoOperacion TipoOperacionId { get; set; }

         


        public int UsuarioId { get; set; }





    }
}
