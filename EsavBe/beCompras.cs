using System;

namespace EsavBe
{
    public class beCompras : beComprobante
    {
        public DateTime fechaVencSecuencia { get; set; }
        public string cat16_id { get; set; }
        public string cat60_id { get; set; }
        public DateTime fechaLimitePago { get; set; }
        public string terminoPago { get; set; }
        public string cat61_id { get; set; }
        public string numeroCuentaPago { get; set; }
        public string bancoPago { get; set; }
        public string actividadEconomica { get; set; }
        public string numeroComprasInterna { get; set; }
        public string numeroPedidoInterno { get; set; }
        public string infoAdicionalEmisor { get; set; }
        public DateTime fechaEmision { get; set; }
        public DateTime fechaVencimiento { get; set; }
        public string idProveedor { get; set; }
        public string cat06_idProveedor { get; set; }
        public string razonSocialProveedor { get; set; }
        public string contactoProveedor { get; set; }
        public string emailProveedor { get; set; }
        public string direccionProveedor { get; set; }
        public string ubigeoProveedor { get; set; }
        public string distritoProveedor { get; set; }
        public string municipioProveedor { get; set; }
        public string provinciaProveedor { get; set; }
        public string infoAdicionalProveedor { get; set; }
        public string codigoInternoProveedor { get; set; }
        public string responsablePago { get; set; }
        public decimal montoGravadoTotal { get; set; }
        public decimal montoGravadoI1 { get; set; }
        public decimal montoGravadoI2 { get; set; }
        public decimal montoGravadoI3 { get; set; }
        public decimal montoExento { get; set; }
        public decimal ITBISt1 { get; set; }
        public decimal ITBISt2 { get; set; }
        public decimal ITBISt3 { get; set; }
        public decimal TotalITBIS { get; set; }
        public decimal TotalITBISt1 { get; set; }
        public decimal TotalITBISt2 { get; set; }
        public decimal TotalITBISt3 { get; set; }
        public decimal montoPeriodo { get; set; }
        public decimal saldoAnterior { get; set; }
        public decimal montoAvancePago { get; set; }
        public decimal ValorPagar { get; set; }
        public decimal TotalMontoITBISRetenido { get; set; }
        public decimal TotalMontoRetencionRenta { get; set; }
        public decimal TotalMontoITBISPercibido { get; set; }
        public decimal TotalMontoPercepcionRenta { get; set; }
        public int correlativoFinal { get; set; }
        public decimal MontoRecibido { get; set; }
        public decimal Vuelto { get; set; }
    }
    public class beComprasDescuentoRecargo
    {
        public string emisor_id { get; set; }
        public string serie_id { get; set; }
        public int numero { get; set; }
        public string cat01_id { get; set; }
        public string cat63_id { get; set; }
        public int indicadorNorma1007 { get; set; }
        public string descripcion { get; set; }
        public string tipoValor { get; set; }
        public decimal pctdescuentoRecargo { get; set; }
        public decimal montoDescuentoRecargo { get; set; }
        public string cat07_id { get; set; }

    }
    public class beComprasFormaPago
    {
        public string emisor_id { get; set; }
        public string serie_id { get; set; }
        public int numero { get; set; }
        public string cat01_id { get; set; }
        public string cat59_id { get; set; }
        public decimal monto { get; set; }
    }
    public class beComprasPaginacion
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
