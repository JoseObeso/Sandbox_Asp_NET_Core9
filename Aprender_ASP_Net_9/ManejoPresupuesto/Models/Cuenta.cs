using ManejoPresupuesto.Validaciones;
using System.ComponentModel.DataAnnotations;

namespace ManejoPresupuesto.Models
{
    public class Cuenta
    {
        private const int V = 2;

        public int Id { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(maximumLength:50)]
        [PrimeraLetraMayuscula]
        public string Nombre { get; set; }

        [Display(Name = "Tipo Cuenta")]
        public string TipocuentaId { get; set; }

        
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal Balance { get; set; }

        [StringLength(maximumLength:1000)]
        public string Descripcion { get; set; }


    

        public string TipoCuenta { get; set; }

        public decimal BalanceTotal { get; set; } = 0;





    }
}
