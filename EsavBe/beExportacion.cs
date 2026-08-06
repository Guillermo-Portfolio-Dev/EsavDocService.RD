using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBe
{
    public class beExportacion : beComprobante
    {
        public DateTime fechaVencSecuencia { get; set; }
        public bool envioDiferido { get; set; }
        public string cat16_id { get; set; }
        public string cat51_id { get; set; }
        public string cat60_id { get; set; }
        public DateTime fechaLimitePago { get; set; }
        public string terminoPago { get; set; }
        public string cat61_id { get; set; }
        public string numeroCuentaPago { get; set; }
        public string bancoPago { get; set; }
        public DateTime fechaDesde { get; set; }
        public DateTime fechaHasta { get; set; }
        public string actividadEconomica { get; set; }
        public string codigoVendedor { get; set; }
        public string numeroFacturaInterna { get; set; }
        public string numeroPedidoInterno { get; set; }
        public string zonaVenta { get; set; }
        public string rutaVenta { get; set; }
        public string infoAdicionalEmisor { get; set; }
        public DateTime fechaEmision { get; set; }
        public DateTime fechaVencimiento { get; set; }
        public DateTime fechaEntrega { get; set; }
        public string contactoEntrega { get; set; }
        public string direccionEntrega { get; set; }
        public string telefonoEntrega { get; set; }
        public DateTime fechaOrdenCompra { get; set; }
        public string numeroOrdenCompra { get; set; }
        public string codigoInternoComprador { get; set; }
        public string responsablePago { get; set; }
        public DateTime fechaEmbarque { get; set; }
        public string numeroEmbarque { get; set; }
        public string numeroPuertoEmbarque { get; set; }
        public string condicionesEntrega { get; set; }
        public decimal totalFob { get; set; }
        public decimal seguro { get; set; }
        public decimal flete { get; set; }
        public decimal totalCif { get; set; }
        public string regimenAduanero { get; set; }
        public string nombrePuertoSalida { get; set; }
        public string nombrePuertoDesembarque { get; set; }
        public int numeroContenedor { get; set; }
        public int numeroReferencia { get; set; }
        public decimal pesoBruto { get; set; }
        public decimal pesoNeto { get; set; }
        public string cat03_idPesoBruto { get; set; }
        public string cat03_idPesoNeto { get; set; }
        public decimal cantidadBulto { get; set; }
        public string cat03_idBulto { get; set; }
        public decimal volumenBulto { get; set; }
        public string cat03_idVolumenBulto { get; set; }
        public string conductor { get; set; }
        public string documentoTransporte { get; set; }
        public string ficha { get; set; }
        public string placa { get; set; }
        public string rutaTransporte { get; set; }
        public string zonaTransporte { get; set; }
        public string numeroAlbaran { get; set; }
        public decimal montoGravadoTotal { get; set; }
        public decimal montoGravadoI3 { get; set; }
        public decimal ITBISt3 { get; set; }
        public decimal TotalITBIS { get; set; }
        public decimal TotalITBISt3 { get; set; }
        public decimal montoNoFacturable { get; set; }
        public decimal montoPeriodo { get; set; }
        public decimal saldoAnterior { get; set; }
        public decimal montoAvancePago { get; set; }
        public decimal ValorPagar { get; set; }
        public int correlativoFinal { get; set; }
        public string FormaPago { get; set; }
        public decimal MontoRecibido { get; set; }
        public decimal Vuelto { get; set; }

    }
    public class beExportacionDescuentoRecargo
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
    public class beExportacionFormaPago
    {
        public string emisor_id { get; set; }
        public string serie_id { get; set; }
        public int numero { get; set; }
        public string cat01_id { get; set; }
        public string cat59_id { get; set; }
        public decimal monto { get; set; }
    }
    public class beExportacionPaginacion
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
