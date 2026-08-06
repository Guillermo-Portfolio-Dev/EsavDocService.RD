using System;

namespace EsavBe
{
    public class bePagosExteriorDetalle
    {
        public string emisor_id { get; set; }
        public string serie_id { get; set; }
        public int numero { get; set; }
        public string cat01_id { get; set; }
        public int item { get; set; }
        public string cat23_id { get; set; }
        public string cat07_id { get; set; }
        public decimal montoRetencionRenta { get; set; }
        public string nombreItem { get; set; }
        public string cat62_id { get; set; }
        public string descripcionAdicional { get; set; }
        public decimal cantidad { get; set; }
        public string cat03_id { get; set; }
        public string cat03_idAbrev { get; set; }
        public string cat03_idReferencial { get; set; }
        public DateTime fechaElaboracion { get; set; }
        public DateTime fechaVencimiento { get; set; }
        public decimal precioUnitario { get; set; }
        public string cat02_id { get; set; }
        public decimal monto { get; set; }
        public bool IndicadorConCodigo { get; set; }
        public decimal itbis { get; set; }
        public string identificadorPromocion { get; set; }
        public string descripcionPromocion { get; set; }
    }
    public class bePagosExteriorDetalleCodigoItem
    {
        public string emisor_id { get; set; }
        public string serie_id { get; set; }
        public int numero { get; set; }
        public string cat01_id { get; set; }
        public int item { get; set; }
        public string cat64_id { get; set; }
        public string codigo { get; set; }
    }
}
