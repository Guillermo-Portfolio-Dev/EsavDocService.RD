using EsavBe;
using System.Collections.Generic;
using System.ServiceModel;
using System.Threading.Tasks;

namespace EsavDocService
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IEsavService" en el código y en el archivo de configuración a la vez.
    [ServiceContract]
    public interface IEsavService
    {
        [OperationContract]
        List<beMenu> MenuEmisorListar(string idEmisor);

        [OperationContract]
        bool UsuarioValidar(string idEmisor, string username, byte[] password, out beUsuario outUsuario, out List<beSede> outSede, out List<beMenu> outMenu);

        [OperationContract]
        string getLogo(string idEmisor, string idSede);

        [OperationContract]
        bool SaveFactura(beFactura eComprobante, List<beFacturaDescuentoRecargo> lDescuentoRecargo,
            List<beFacturaFormaPago> lFormaPago, List<beFacturaImpuestoAdicional> lImpuestoAdicional,
            List<beFacturaPaginacion> lPaginacion,
            List<beFacturaDetalle> lDetalle, List<beFacturaDetalleCodigoItem> lDetalleCI,
            List<beFacturaDetalleImpuestoAdicional> lDetalleIA, List<beFacturaDetalleSubCantidad> lbDetalleSC,
            List<beFacturaDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero);

        [OperationContract]
        bool GuardarFacturaConsumo(beFacturaConsumo eComprobante, List<beFacturaConsumoDescuentoRecargo> lDescuentoRecargo,
            List<beFacturaConsumoFormaPago> lFormaPago, List<beFacturaConsumoImpuestoAdicional> lImpuestoAdicional,
            List<beFacturaConsumoPaginacion> lPaginacion,
            List<beFacturaConsumoDetalle> lDetalle, List<beFacturaConsumoDetalleCodigoItem> lDetalleCI,
            List<beFacturaConsumoDetalleImpuestoAdicional> lDetalleIA, List<beFacturaConsumoDetalleSubCantidad> lbDetalleSC,
            List<beFacturaConsumoDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero, string Guid);

        [OperationContract]
        //bool GuardarBus(string tipoDocumentoId, string objCola);
        bool GuardarBus(string tipoDocumentoId, string objCola, string idemisor, int numero);
        [OperationContract]
        bool GuardarNotaCredito(beNotaCredito eNotaCredito, List<beNotaCreditoDescuentoRecargo> lDescuentoRecargo, List<beNotaCreditoImpuestoAdicional> lImpuestoAdicional,
            List<beNotaCreditoPaginacion> lPaginacion,
            List<beNotaCreditoDetalle> lDetalle, List<beNotaCreditoDetalleCodigoItem> lDetalleCI,
            List<beNotaCreditoDetalleImpuestoAdicional> lDetalleIA, List<beNotaCreditoDetalleSubDescuentoRecargo> lDetalleSDR,
            List<beNotaCreditoDetalleSubCantidad> lDetalleSC, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero);

        [OperationContract]
        bool GuardarNotaDebito(beNotaDebito eNotaDebito, List<beNotaDebitoDescuentoRecargo> lDescuentoRecargo,
            List<beNotaDebitoFormaPago> lFormaPago, List<beNotaDebitoImpuestoAdicional> lImpuestoAdicional,
            List<beNotaDebitoPaginacion> lPaginacion,
            List<beNotaDebitoDetalle> lDetalle, List<beNotaDebitoDetalleCodigoItem> lDetalleCI,
            List<beNotaDebitoDetalleImpuestoAdicional> lDetalleIA, List<beNotaDebitoDetalleSubDescuentoRecargo> lDetalleSDR,
            List<beNotaDebitoDetalleSubCantidad> lDetalleSC, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero);

        [OperationContract]
        bool GuardarCotizacion(beCotizacion eCotizacion, List<beCotizacionDescuentoRecargo> lDescuentoRecargo,
            List<beCotizacionImpuestoAdicional> lImpuestoAdicional, List<beCotizacionDetalle> lDetalle,
            List<beCotizacionDetalleCodigoItem> lDetalleCI, List<beCotizacionDetalleImpuestoAdicional> lDetalleIA, List<beCotizacionDetalleSubCantidad> lbDetalleSC,
            List<beCotizacionDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero);

        [OperationContract]
        bool GuardarConduce(beConduce eConduce, List<beConduceDescuentoRecargo> lDescuentoRecargo, List<beConduceImpuestoAdicional> lImpuestoAdicional, List<beConduceDetalle> lDetalle,
            List<beConduceDetalleCodigoItem> lDetalleCI, List<beConduceDetalleImpuestoAdicional> lDetalleIA, List<beConduceDetalleSubCantidad> lbDetalleSC, List<beConduceDetalleSubDescuentoRecargo> lDetalleSDR, List<ConduceConductor> lConduceConductor, List<ConduceVehiculo> lConduceVehiculo,
            List<ConduceDocumentoRelacionado> lConduceDocumentoRelacionado, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero);

        [OperationContract]
        bool GuardarDocumentoCobranza(beDocumentoCobranza eDocumentoCobranza, List<beDocumentoCobranzaImpuestoAdicional> lImpuestoAdicional, List<beDocumentoCobranzaDetalle> lDetalle,
            List<beDocumentoCobranzaDetalleImpuestoAdicional> lDetalleIA, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero);

        [OperationContract]
        bool GuardarExportacion(beExportacion eComprobante, List<beExportacionDescuentoRecargo> lDescuentoRecargo, List<beExportacionFormaPago> lFormaPago,
            List<beExportacionPaginacion> lPaginacion,
            List<beExportacionDetalle> lDetalle, List<beExportacionDetalleCodigoItem> lDetalleCI,
            List<beExportacionDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero);

        [OperationContract]
        bool GuardarCompras(beCompras eComprobante, List<beComprasDescuentoRecargo> lDescuentoRecargo, List<beComprasFormaPago> lFormaPago,
            List<beComprasPaginacion> lPaginacion,
            List<beComprasDetalle> lDetalle, List<beComprasDetalleCodigoItem> lDetalleCI,
            List<beComprasDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero);

        [OperationContract]
        bool GuardarPagosExterior(bePagosExterior eComprobante, List<bePagosExteriorFormaPago> lFormaPago, List<bePagosExteriorPaginacion> lPaginacion,
            List<bePagosExteriorDetalle> lDetalle, List<bePagosExteriorDetalleCodigoItem> lDetalleCI, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero);

        [OperationContract]
        bool GuardarGastosMenores(beGastosMenores eComprobante, List<beGastosMenoresPaginacion> lPaginacion,
            List<beGastosMenoresDetalle> lDetalle, List<beGastosMenoresDetalleCodigoItem> lDetalleCI, List<beEmisorCampoAdicionalRegistro> lCampoAdicional,
            out int numero);

        [OperationContract]
        bool GuardarRegimenesEspeciales(beRegimenesEspeciales eComprobante, List<beRegimenesEspecialesDescuentoRecargo> lDescuentoRecargo,
            List<beRegimenesEspecialesFormaPago> lFormaPago, List<beRegimenesEspecialesImpuestoAdicional> lImpuestoAdicional,
            List<beRegimenesEspecialesPaginacion> lPaginacion,
            List<beRegimenesEspecialesDetalle> lDetalle, List<beRegimenesEspecialesDetalleCodigoItem> lDetalleCI,
            List<beRegimenesEspecialesDetalleImpuestoAdicional> lDetalleIA,
            List<beRegimenesEspecialesDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero);

        [OperationContract]
        bool GuardarGubernamental(beGubernamental eComprobante, List<beGubernamentalDescuentoRecargo> lDescuentoRecargo,
            List<beGubernamentalFormaPago> lFormaPago, List<beGubernamentalImpuestoAdicional> lImpuestoAdicional,
            List<beGubernamentalPaginacion> lPaginacion,
            List<beGubernamentalDetalle> lDetalle, List<beGubernamentalDetalleCodigoItem> lDetalleCI,
            List<beGubernamentalDetalleImpuestoAdicional> lDetalleIA, List<beGubernamentalDetalleSubCantidad> lbDetalleSC,
            List<beGubernamentalDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero);

        [OperationContract]
        bool GuardarEmisor(beEmisor oEmisor);

        [OperationContract]
        bool GuardarConfiguracionSucursal(beConfiguracionEmisor oConfiguracionEmisor);

        [OperationContract]
        bool ActualizarPasswordDescuentos(beConfiguracionEmisor config);

        [OperationContract]
        bool ValidarPasswordDescuento(string emisorId, string sedeId, string password);

        [OperationContract]
        bool GuardarSede(beSede oSede);

        [OperationContract]
        string EliminarSedexId(string id, string emisor_id, out bool status);

        [OperationContract]
        bool GuardarUsuario(beUsuario oUsuario);

        [OperationContract]
        bool GuardarSerie(beSerie oSerie);

        [OperationContract]
        bool GuardarSerieUsuario(beSerie oserieUsuario);

        [OperationContract]
        bool Usuario_ActualizarPassword(string idEmisor, string username, string credencial);

        [OperationContract]
        bool EliminarUsuario(string idEmisor, string username);

        [OperationContract]
        bool GuardarRol(beRol oRol);

        [OperationContract]
        bool EliminarMenuEmisorRol(string idEmisor, short rol_id);

        [OperationContract]
        bool GuardarInventario(List<beInventario> lInventario, string emisor_id, string sede, string accion);

        [OperationContract]
        bool ReducirStock(string rncEmisor, string sede, List<beInventario> producto, out string mensaje);

        [OperationContract]
        bool DevolverStock(string rncEmisor, List<beInventario> producto, string sede);

        [OperationContract]
        bool GuardarInventarioCompras(List<beInventarioCompras> lInventario, string emisor_id, string sede);

        [OperationContract]
        Task<bool> GuardarCategoriaInventario(List<beCategoriaInventario> lCategoriaInventario, string emisor_id, string sede);

        [OperationContract]
        bool GuardarACECF(List<beAprobacionComercial> lAC);

        [OperationContract]
        bool GuardarAnulacion(beAnulacion anulacion, List<beDetalleAnulacion> lDetalle, out int Id_Anulados);

        [OperationContract]
        bool FirmaGuardar(beFirma beFirma, string EmisorId, out string Respuesta);

        [OperationContract]
        List<beRegistroQR> GenerarQR(string emisorId, int inicioMesa, int totalMesas, string identificador, string sede_id);

        [OperationContract]
        bool GuardarInventarioCatalogo(List<beInventarioCatalogo> lCatalogo, string emisor_id, string sede_id);

        [OperationContract]
        bool GuardarCategoriaInventarioCatologo(List<beCategoriaInventario> lCategoriaInventario, string emisor_id);

        [OperationContract]
        bool GuardarComanda(beComanda Comanda, out string ticket);

        [OperationContract]
        bool ActualizarComanda(beComanda Comanda, string ticket);
        [OperationContract]
        string SolicitarReporteContable(string Desde, string Hasta, string tipoDoc, string IdEmisor, string IdUsuario);

        [OperationContract]
        bool EliminarSolicitud(string id, string nombre, string IdEmisor);

        [OperationContract]
        bool ActualizarStockCatalogo(List<beInventarioCatalogo> lCatalogo, string emisor_id, string sede_id);

        [OperationContract]
        bool EliminarPedido(string fechaRegistro, string ticket, string emisorId);

        [OperationContract]
        bool DividirCuenta(beComanda Comanda, out string ticket);

        [OperationContract]
        string VerificarPassPFX(beFirma oFirma, string EmisorId);

        [OperationContract]
        bool Guardar(string emisorId, List<beEmisionMasiva> lEmisionMasiva, string usuarioId);

        [OperationContract]
        bool ActualizarCierreTurno(string IdEmisor, string IdUsuario, int EstadoCierre, beCierreTurnoCaja turnoCaja);

        [OperationContract]
        bool GuardarHistorialPlanDocumentos(string emisorId, string razonSocial, bool aceptoCobroDocumentos, string usuarioCreacion, int cantidadDocumentoEmitido);

        [OperationContract]
        bool GuardarFacturacionConfigEmisor(beFacturacion data, string emisorId);

        [OperationContract]
        bool ActualizarFacturacionPago(beRegistroPagoFacturas pago);

        [OperationContract]
        bool GuardarEnvioWhatsapp(beWhatsapp mensaje, out string link);

        [OperationContract]
        bool ActualizarCorreoComprador(string idEmisor, int accion, List<beCorreo> correo);

        [OperationContract]
        bool GestionarBancoCaja(beBancoCaja bancoCaja, int accion);

        [OperationContract]
        bool GestionarActivos(beActivos activos, int accion);

        [OperationContract]
        bool ActualizarCxC(List<beCuentaxCobrar> cuentaxCobrar, string rncEmisor);

        [OperationContract]
        bool GuardarComprobanteEstadoCuenta(beEstadoCuentaObj Comprobante, out string Numero);

        [OperationContract]
        bool GuardarPdfEstadoCuenta(string archivo, string fechaEmision, string rnc, string correlativo);

        [OperationContract]
        bool GuardarHistorialCxC(beHistorialCxC historial);

        [OperationContract]
        Task<RespuestaServicio> GuardarProveedores(List<beProveedor> proveedores, int accion, bool esMasivo);

        [OperationContract]
        Task<beRespuesta> GuardarComprobanteManualCompra(beRCompras eComprobante, List<beRComprasDetalle> lDetalle);

        [OperationContract]
        Task<List<ResultadoSubidaResponse>> SubirArchivos(List<beArchivoRequest> archivos);

        [OperationContract]
        bool GuardarEstadoCobranzas(string RncCliente, string RazonSocial, short Estado, string Observacion, string UsuarioId);

        [OperationContract]
        Task<bool> AjusteInventario(beAjusteInventario inventario, string IdEmisor);

        [OperationContract]
        Task<bool> GuardarCanalVenta(string emisor, string sede, string canalVenta, string accion, string id_canal = null);

        [OperationContract]
        Task<bool> AsignarCanalVentaProducto(string emisor_id, string sede_id, List<beCanalVenta> canalVenta);

        [OperationContract]
        Task<bool> ActualizarCanalVentaProducto(string emisor_id, string sede_id, string producto_id, string canal_venta_id, decimal nuevo_precio, decimal monto_total, decimal porcentaje, int accion);

        [OperationContract]
        bool TransferenciaProductos(List<beInventario> productos, string IdEmisor, int estado, beSedeTraslado sede, string usuario, string observacion, string key, bool emitirCD, string fecha, string imagen, out string Numero);

        [OperationContract]
        bool GuardarPdfManual(string IdEmisor, beDocManual manual);

        [OperationContract]
        bool UsuarioRegistrarActividad(beUsuarioActividad actividad);

        [OperationContract]
        Task<bool> GuardarIndicardor2FAA(string emisor, bool activar);
    }
}
