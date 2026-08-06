using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBe
{
    public class beFacturaDetalle
    {
        public string emisor_id { get; set; }
        public string serie_id { get; set; }
        public int numero { get; set; }
        public string cat01_id { get; set; }
        public int item { get; set; }
        public string cat07_id { get; set; }
        public string cat23_id { get; set; }
        public decimal montoITBISRetenido { get; set; }
        public decimal montoRetencionRenta { get; set; }
        public string nombreItem { get; set; }
        public string cat62_id { get; set; }
        public string descripcionAdicional { get; set; }
        public decimal cantidad { get; set; }
        public string cat03_id { get; set; }
        public string cat03_idAbrev { get; set; }
        public decimal cantidadReferencial { get; set; }
        public string cat03_idReferencial { get; set; }
        public decimal gradosAlcohol { get; set; }
        public decimal cantidadMililitros { get; set; }
        public decimal precioUnitarioReferencia { get; set; }
        public DateTime fechaElaboracion { get; set; }
        public DateTime fechaVencimiento { get; set; }
        public decimal precioUnitario { get; set; }
        public decimal montoDescuento { get; set; }
        public decimal montoRecargo { get; set; }
        public string cat02_id { get; set; }
        public decimal monto { get; set; }
        public bool IndicadorConCodigo { get; set; }
        public decimal itbis { get; set; }
        public string identificadorPromocion { get; set; }
        public string descripcionPromocion { get; set; }
    }
    public class beFacturaDetalleCodigoItem
    {
        public string emisor_id { get; set; }
        public string serie_id { get; set; }
        public int numero { get; set; }
        public string cat01_id { get; set; }
        public int item { get; set; }
        public string cat64_id { get; set; }
        public string codigo { get; set; }
    }
    public class beFacturaDetalleImpuestoAdicional
    {
        public string emisor_id { get; set; }
        public string serie_id { get; set; }
        public int numero { get; set; }
        public string cat01_id { get; set; }
        public int item { get; set; }
        public string cat05_id { get; set; }
        public decimal Fact_ISCEspecifico { get; set; }
        public decimal Fact_ISCAdValorem { get; set; }
        public decimal Fact_ISCOtros { get; set; }
        public string tipo { get; set; }
    }
    public class beFacturaDetalleSubCantidad
    {
        public string emisor_id { get; set; }
        public string serie_id { get; set; }
        public int numero { get; set; }
        public string cat01_id { get; set; }
        public int item { get; set; }
        public string cat03_id { get; set; }
        public decimal subCantidad { get; set; }
    }
    public class beFacturaDetalleSubDescuentoRecargo
    {
        public string emisor_id { get; set; }
        public string serie_id { get; set; }
        public int numero { get; set; }
        public string cat01_id { get; set; }
        public string cat63_id { get; set; }
        public int item { get; set; }
        public string tipo { get; set; }
        public string tipoDescuentoRecargo { get; set; }
        public decimal porcentaje { get; set; }
        public decimal monto { get; set; }
    }
}
