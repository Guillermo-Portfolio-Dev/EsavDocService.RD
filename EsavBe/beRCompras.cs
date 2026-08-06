using System;

namespace EsavBe
{
    public class beRCompras
    {
        public string rncComprador { get; set; }
        public string serie { get; set; }
        public string serieModifica { get; set; }
        public int numero { get; set; }
        public DateTime fechaEmision { get; set; }
        public string Cat06_idProveedorr { get; set; }
        public string rncProveedor { get; set; }
        public string razonSocialProveedor { get; set; }
        public string cat02_id { get; set; }
        public string cat01_id { get; set; }
        public double montoTotal { get; set; }
        public double TotalITBISt1 { get; set; }
        public double TotalITBISt2 { get; set; }
        public double TotalITBISt3 { get; set; }
        public double MontoGravadoTotal { get; set; }
        public double MontoGravadoI1 { get; set; }
        public double MontoGravadoI2 { get; set; }
        public double MontoGravadoI3 { get; set; }
        public double MontoExento { get; set; }
        public double MontoImpuestoAdicional { get; set; }
        public double MontoNoFacturable { get; set; }
        public double MontoPeriodo { get; set; }
        public double ValorPagar { get; set; }
        public double ItbisRetenido { get; set; }
        public double ItbisPercibido { get; set; }
        public DateTime fechaRepcepcion { get; set; } = DateTime.Now;
        public string created_by { get; set; }
    }

    public class beRComprasDetalle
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
}
