using System.Collections.Generic;

namespace EsavBe
{
    public class beInventario
    {
        public string emisor_id { get; set; }
        public string cod_id { get; set; }
        public string codigo { get; set; }
        public string codCategoriaInventario { get; set; }
        public string descripcion { get; set; }
        public string nombreItem { get; set; }
        public string standar { get; set; }
        public string unidad { get; set; }
        public string codigo_unidad { get; set; }
        public int stock { get; set; }
        public int stockInicial { get; set; } = -1;
        public decimal precio { get; set; }
        public int isc { get; set; }
        public beImpuestoAdicional impuestoAdicional { get; set; }
        public string cat07_id { get; set; }
        public string cat62_id { get; set; }
        public decimal montoProducto { get; set; }
        public string unidadReferencia { get; set; }
        public bool IndicadorConCodigo { get; set; }
        public bool indicadorPrecioUnitario { get; set; }/*AGREGADO 01-08-2023*/
        //cod_ id  codigo descripcion  standar  unidad   codigo_unidad

        public bool estadoPromocion { get; set; }
        public bool indicadorDiaSemana { get; set; }
        public decimal costoUnitarioProveedor { get; set; }
        public decimal pctGanancia { get; set; }
        public decimal montoGanancia { get; set; }
        public bool indicadorMontoGanancia { get; set; }
        public string fechaModificacion { get; set; }
        public string usuarioModifico { get; set; }
        public List<bePromocion> promocion { get; set; }
        public List<beCanalVenta> canalVenta { get; set; } = new List<beCanalVenta>();

    }
    public class beImpuestoAdicional
    {
        public string cat05_codigoE { get; set; }
        public decimal cat05_valorE { get; set; }
        public string cat05_codigoAV { get; set; }
        public decimal cat05_valorAV { get; set; }
        public string cat05_codigoT { get; set; }
        public decimal cat05_valorT { get; set; }
        public decimal gradosAlcohol { get; set; }
        public decimal cantidadReferencial { get; set; }
        public decimal cantidadMililitros { get; set; }
        public decimal precioUnitarioReferencia { get; set; }
    }
    public class beInventarioCompras
    {
        public string emisor_id { get; set; }
        public string cod_id { get; set; }
        public string codigo { get; set; }
        public string codCategoriaInventario { get; set; }
        public string descripcion { get; set; }
        public string nombreItem { get; set; }
        public string standar { get; set; }
        public string unidad { get; set; }
        public string codigo_unidad { get; set; }
        public int stock { get; set; }
        public decimal precio { get; set; }
        public string cat07_id { get; set; }
        public string cat62_id { get; set; }
        public decimal montoProducto { get; set; }
        public string unidadReferencia { get; set; }
        public bool IndicadorConCodigo { get; set; }
    }
    public class beInventarioCatalogo
    {
        public string emisor_id { get; set; }
        public string cod_id { get; set; }
        public string codigo { get; set; }
        public string codCategoriaInventario { get; set; }
        public string descripcion { get; set; }
        public string nombreItem { get; set; }
        public string standar { get; set; }
        public string unidad { get; set; }
        public string codigo_unidad { get; set; }
        public string cat03_idAbrev { get; set; }
        public int stock { get; set; }
        public decimal precio { get; set; }
        public int isc { get; set; }
        public beImpuestoAdicional impuestoAdicional { get; set; }
        public string cat07_id { get; set; }
        public string cat62_id { get; set; }
        public decimal montoProducto { get; set; }
        public string unidadReferencia { get; set; }
        public bool IndicadorConCodigo { get; set; }
        public string Imagen { get; set; }
        public List<string> lDiasPromocion { get; set; }
        public string horaInicioPromocion { get; set; }
        public string horaFinPromocion { get; set; }
        public bool estadoFechaPromocion { get; set; }
        public decimal precioPromocion { get; set; }
        public bool estadoProducto { get; set; }
        public int cantidadProducto { get; set; }
        public string moneda { get; set; }
        public string estadoProductoComanda { get; set; }
        public bool estadoProductoStock { get; set; }
        public string Observacion { get; set; }
        public bool IndicadorPrecioUnitario { get; set; }
        public string SasUriImagen { get; set; }
        public decimal monto_ISCe { get; set; }
        public decimal monto_ISCav { get; set; }
        public decimal monto_ISC { get; set; }
    }
    public class bePromocion
    {
        public string diasPromocion { get; set; }
        public string horaInicio { get; set; }
        public string horaFinal { get; set; }
        public decimal precioPromocion { get; set; }
        public string descripcion { get; set; }
        public string fechaInicio { get; set; }
        public string fechaFin { get; set; }
    }

    public enum EstadoTransferencia
    {
        PENDIENTE = 0,
        ACEPTADO = 1,
        RECHAZADO = 2
    }

}
