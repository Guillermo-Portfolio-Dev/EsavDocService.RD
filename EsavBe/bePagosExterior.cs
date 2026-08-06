using System;

namespace EsavBe
{
    public class bePagosExterior : beComprobante
    {
        public DateTime fechaVencSecuencia { get; set; }
        public string cat16_id { get; set; }
        public string cat60_id { get; set; }
        public DateTime fechaLimitePago { get; set; }
        public string terminoPago { get; set; }
        public string cat61_id { get; set; }
        public string numeroCuentaPago { get; set; }
        public string bancoPago { get; set; }
        public DateTime fechaDesde { get; set; }
        public DateTime fechaHasta { get; set; }
        public string actividadEconomica { get; set; }
        public string numeroFacturaInterna { get; set; }
        public string numeroPedidoInterno { get; set; }
        public string infoAdicionalEmisor { get; set; }
        public DateTime fechaEmision { get; set; }
        public DateTime fechaVencimiento { get; set; }
        public decimal montoExento { get; set; }
        public decimal montoPeriodo { get; set; }
        public decimal saldoAnterior { get; set; }
        public decimal TotalMontoRetencionRenta { get; set; }
        public decimal montoAvancePago { get; set; }
        public decimal ValorPagar { get; set; }
        public int correlativoFinal { get; set; }
    }
    public class bePagosExteriorFormaPago
    {
        public string emisor_id { get; set; }
        public string serie_id { get; set; }
        public int numero { get; set; }
        public string cat01_id { get; set; }
        public string cat59_id { get; set; }
        public decimal monto { get; set; }
    }
    public class bePagosExteriorPaginacion
    {
        public string emisor_id { get; set; }
        public string serie_id { get; set; }
        public int numero { get; set; }
        public string cat01_id { get; set; }
        public int NroPagina { get; set; }
        public int InicioDetalle { get; set; }
        public int FinDetalle { get; set; }
        public decimal SubtotalMontoGravadoTotal { get; set; }
        public decimal SubtotalMontoGravadoI1 { get; set; }
        public decimal SubtotalMontoGravadoI2 { get; set; }
        public decimal SubtotalMontoGravadoI3 { get; set; }
        public decimal SubtotalMontoExento { get; set; }
        public decimal SubtotalITBIS { get; set; }
        public decimal SubtotalITBISI1 { get; set; }
        public decimal SubtotalITBISI2 { get; set; }
        public decimal SubtotalITBISI3 { get; set; }
        public decimal SubtotalImpuestoAdicional { get; set; }
        public decimal SubtotalImpuestoSelectivo { get; set; }
        public decimal SubtotalOtrosImpuestos { get; set; }
        public decimal MontoSubtotal { get; set; }
        public decimal SubtotalMontoNoFacturable { get; set; }
        public string created_by { get; set; }
    }
}
