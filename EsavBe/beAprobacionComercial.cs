using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBe
{
    public class beAprobacionComercial
    {
        public string Emisor_id { get; set; }
        public string eCF { get; set; }
        public string FechaEmision { get; set; }
        public decimal MontoTotal { get; set; }
        public string Comprador_id { get; set; }
        public int estado { get; set; }
        public string MotivoRechazo { get; set; }

    }
}
