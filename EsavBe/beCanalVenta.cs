using System.Collections.Generic;

namespace EsavBe
{
    public class beCanalVenta
    {
        public string producto_id { get; set; }
        public List<beCanalVentaItem> canalVentaItems { get; set; }

    }
    public class beCanalVentaItem
    {
        public string canal_id { get; set; }
        public string descripcion { get; set; }
        public decimal precio_venta { get; set; }
        public decimal monto_total { get; set; }
        public decimal porcentaje { get; set; }
    }
}
