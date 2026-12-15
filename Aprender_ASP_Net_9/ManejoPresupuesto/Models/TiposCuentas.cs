using ManejoPresupuesto.Validaciones;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ManejoPresupuesto.Models
{
    public class TiposCuentas
    {

        public int Id { get; set; }


        [Required (ErrorMessage = "El nombre del tipo de cuenta es obligatorio")]
        [Display(Name = "Nombre del Tipo de Cuenta")]
        [StringLength(maximumLength: 50, MinimumLength = 3, ErrorMessage = "El nombre {0} no puede tener más de {1} caracteres y menos de {2}")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "El nombre solo puede contener letras y espacios")]
        [PrimeraLetraMayuscula]
        [Remote(action: "VerificarExisteTipoCuenta", controller: "TiposCuentas")]
        public string Nombre { get; set; }
        public int UsuarioID { get; set; }
        public int Orden { get; set; }


        [EmailAddress(ErrorMessage ="No Valido")]
        [Required(ErrorMessage = "{0} es obligatorio")]
        public string Email{ get; set; }

        [Range(minimum:18, maximum:100, ErrorMessage = "{0} Minima {1}, maxima {2}")]
        [Required(ErrorMessage = "{0} es obligatorio")]
        public int Edad { get; set; }


        [Required(ErrorMessage = "{0} es obligatorio")]
        [Url(ErrorMessage ="{0} No es valida")]
        public string URL { get; set; }

        [CreditCard(ErrorMessage ="No es el numero correcto")]
        [Required(ErrorMessage ="{0} es obligatorio")]
        public string TarjetaCredito { get; set; }
            




    }
}
