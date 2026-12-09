using System.ComponentModel.DataAnnotations;

namespace ManejoPresupuesto.Models
{
    public class TiposCuentas
    {

        public int Id { get; set; }


        [Required]
        [Display(Name = "Nombre del Tipo de Cuenta")]
        public string Nombre { get; set; }



        public int UsuarioID { get; set; }
        public int Orden { get; set; }

    }
}
