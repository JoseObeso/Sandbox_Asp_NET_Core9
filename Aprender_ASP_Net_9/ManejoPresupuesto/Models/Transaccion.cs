using System;
using System.ComponentModel.DataAnnotations;

namespace ManejoPresupuesto.Models
{
    public class Transaccion
    {
        public int Id { get; set; }

        [Display(Name = "Fecha de Transaccion ")]
        [DataType(DataType.Date)]
        public DateTime FechaTransaccion { get; set; } = DateTime.Today;

       
        [Range(1, maximum: int.MaxValue, ErrorMessage = "Debe seleccionar una Cuenta")]
        [Display(Name ="Seleccione Categoria ")]
        public int CategoriaId { get; set; }

        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal Monto { get; set; }

        [Display(Name = "Describa una Nota ")]
        [StringLength(maximumLength:200, ErrorMessage ="La Nota no puede pasar de {1} caracteres")]
        public string Nota { get; set; }

        [Display(Name = "Seleccione Cuenta ")]
        [Range(1, maximum: int.MaxValue, ErrorMessage = "Debe seleccionar una Cuenta")]
        public int CuentaId { get; set; }

        [Display(Name = "Seleccione Tipo de Operacion")]
        public TipoOperacion TipoOperacionId { get; set; } = TipoOperacion.Ingreso;



    }
}
