using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ManejoPresupuesto.Models
{
    public class IndexTransaccionViewModel
    {

        public int Id { get; set; }

        public string Vfecha { get; set; }

        public decimal Monto { get; set; }

        public int CategoriaId { get; set; }

        public string Nota { get; set; }

        public int CuentaId { get; set; }


        public int TipoOperacionId { get; set; }

        public string Categoria { get; set; }
        public string Cuenta { get; set; }

        public string Tipooperacion { get; set; }


    }
}
