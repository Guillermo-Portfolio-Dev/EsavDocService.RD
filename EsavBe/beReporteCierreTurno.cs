using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBe
{
    public class beReporteCierreTurno
    {
        public string Producto { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioTotal { get; set; }
        public string FechaInicio { get; set; }
        public string FechaCierre { get; set; }
    }
}
