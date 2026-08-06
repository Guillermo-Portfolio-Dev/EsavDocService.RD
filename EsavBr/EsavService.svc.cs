using EsavBe;
using EsavBr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EsavDocService
{
    public class EsavService : IEsavService
    {
        public string getLogo(string idEmisor, string idSede)
        {
            return new brSede().getLogo(idEmisor, idSede);
        }

        public List<beMenu> MenuEmisorListar(string idEmisor)
        {
            return new brMenu().Listar(idEmisor);
        }

        public bool SaveFactura(beFactura eComprobante, List<beFacturaDescuentoRecargo> lDescuentoRecargo, List<beFacturaFormaPago> lFormaPago,
            List<beFacturaImpuestoAdicional> lImpuestoAdicional, List<beFacturaPaginacion> lPaginacion,
            List<beFacturaDetalle> lDetalle, List<beFacturaDetalleCodigoItem> lDetalleCI,
            List<beFacturaDetalleImpuestoAdicional> lDetalleIA, List<beFacturaDetalleSubCantidad> lbDetalleSC, List<beFacturaDetalleSubDescuentoRecargo>
            lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            return new brFactura().Save(eComprobante, lDescuentoRecargo, lFormaPago, lImpuestoAdicional, lPaginacion, lDetalle, lDetalleCI, lDetalleIA, lbDetalleSC, lDetalleSDR, lCampoAdicional, out numero);
        }
        public bool GuardarFacturaConsumo(beFacturaConsumo eComprobante, List<beFacturaConsumoDescuentoRecargo> lDescuentoRecargo, List<beFacturaConsumoFormaPago> lFormaPago,
            List<beFacturaConsumoImpuestoAdicional> lImpuestoAdicional, List<beFacturaConsumoPaginacion> lPaginacion,
            List<beFacturaConsumoDetalle> lDetalle, List<beFacturaConsumoDetalleCodigoItem> lDetalleCI,
            List<beFacturaConsumoDetalleImpuestoAdicional> lDetalleIA, List<beFacturaConsumoDetalleSubCantidad> lbDetalleSC, List<beFacturaConsumoDetalleSubDescuentoRecargo>
            lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero, string Guid)
        {
            return new brFacturaConsumo().Guardar(eComprobante, lDescuentoRecargo, lFormaPago, lImpuestoAdicional, lPaginacion, lDetalle, lDetalleCI, lDetalleIA, lbDetalleSC, lDetalleSDR, lCampoAdicional, out numero, Guid);
        }
        public bool GuardarNotaCredito(beNotaCredito eNotaCredito, List<beNotaCreditoDescuentoRecargo> lDescuentoRecargo, List<beNotaCreditoImpuestoAdicional> lImpuestoAdicional,
            List<beNotaCreditoPaginacion> lPaginacion,
            List<beNotaCreditoDetalle> lDetalle, List<beNotaCreditoDetalleCodigoItem> lDetalleCI,
            List<beNotaCreditoDetalleImpuestoAdicional> lDetalleIA, List<beNotaCreditoDetalleSubDescuentoRecargo> lDetalleSDR,
            List<beNotaCreditoDetalleSubCantidad> lDetalleSC, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            return new brNotaCredito().Guardar(eNotaCredito, lDescuentoRecargo, lImpuestoAdicional, lPaginacion, lDetalle, lDetalleCI, lDetalleIA, lDetalleSDR, lDetalleSC, lCampoAdicional, out numero);
        }
        public bool GuardarBus(string tipoDocumentoId, string objCola, string idemisor, int numero)
        {
            return new brBus().GuardarBus(tipoDocumentoId, objCola, idemisor, numero);
        }
        public bool GuardarNotaDebito(beNotaDebito eNotaDebito, List<beNotaDebitoDescuentoRecargo> lDescuentoRecargo,
            List<beNotaDebitoFormaPago> lFormaPago, List<beNotaDebitoImpuestoAdicional> lImpuestoAdicional,
            List<beNotaDebitoPaginacion> lPaginacion,
            List<beNotaDebitoDetalle> lDetalle, List<beNotaDebitoDetalleCodigoItem> lDetalleCI,
            List<beNotaDebitoDetalleImpuestoAdicional> lDetalleIA, List<beNotaDebitoDetalleSubDescuentoRecargo> lDetalleSDR,
            List<beNotaDebitoDetalleSubCantidad> lDetalleSC, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            return new brNotaDebito().Guardar(eNotaDebito, lDescuentoRecargo, lFormaPago, lImpuestoAdicional, lPaginacion, lDetalle, lDetalleCI, lDetalleIA, lDetalleSDR, lDetalleSC, lCampoAdicional, out numero);
        }

        public bool GuardarCotizacion(beCotizacion eCotizacion, List<beCotizacionDescuentoRecargo> lDescuentoRecargo,
            List<beCotizacionImpuestoAdicional> lImpuestoAdicional, List<beCotizacionDetalle> lDetalle,
            List<beCotizacionDetalleCodigoItem> lDetalleCI, List<beCotizacionDetalleImpuestoAdicional> lDetalleIA, List<beCotizacionDetalleSubCantidad> lbDetalleSC,
            List<beCotizacionDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            return new brCotizacion().Guardar(eCotizacion, lDescuentoRecargo, lImpuestoAdicional, lDetalle, lDetalleCI, lDetalleIA, lbDetalleSC, lDetalleSDR, lCampoAdicional, out numero);
        }
        /*CONDUCE*/
        public bool GuardarConduce(beConduce eConduce, List<beConduceDescuentoRecargo> lDescuentoRecargo, List<beConduceImpuestoAdicional> lImpuestoAdicional, List<beConduceDetalle> lDetalle,
            List<beConduceDetalleCodigoItem> lDetalleCI, List<beConduceDetalleImpuestoAdicional> lDetalleIA, List<beConduceDetalleSubCantidad> lbDetalleSC, List<beConduceDetalleSubDescuentoRecargo> lDetalleSDR, List<ConduceConductor> lConduceConductor, List<ConduceVehiculo> lConduceVehiculo,
            List<ConduceDocumentoRelacionado> lConduceDocumentoRelacionado, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            return new brConduce().Guardar(eConduce, lDescuentoRecargo, lImpuestoAdicional, lDetalle, lDetalleCI, lDetalleIA, lbDetalleSC, lDetalleSDR, lConduceConductor, lConduceVehiculo, lConduceDocumentoRelacionado, lCampoAdicional, out numero);
        }

        public bool GuardarDocumentoCobranza(beDocumentoCobranza eDocumentoCobranza, List<beDocumentoCobranzaImpuestoAdicional> lImpuestoAdicional, List<beDocumentoCobranzaDetalle> lDetalle,
            List<beDocumentoCobranzaDetalleImpuestoAdicional> lDetalleIA, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            return new brDocumentoCobranza().Guardar(eDocumentoCobranza, lImpuestoAdicional, lDetalle, lDetalleIA, lCampoAdicional, out numero);
        }
        public bool GuardarExportacion(beExportacion eComprobante, List<beExportacionDescuentoRecargo> lDescuentoRecargo, List<beExportacionFormaPago> lFormaPago,
            List<beExportacionPaginacion> lPaginacion,
            List<beExportacionDetalle> lDetalle, List<beExportacionDetalleCodigoItem> lDetalleCI,
            List<beExportacionDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            return new brExportacion().Guardar(eComprobante, lDescuentoRecargo, lFormaPago, lPaginacion, lDetalle, lDetalleCI, lDetalleSDR, lCampoAdicional, out numero);
        }
        public bool GuardarCompras(beCompras eComprobante, List<beComprasDescuentoRecargo> lDescuentoRecargo, List<beComprasFormaPago> lFormaPago,
            List<beComprasPaginacion> lPaginacion,
            List<beComprasDetalle> lDetalle, List<beComprasDetalleCodigoItem> lDetalleCI,
            List<beComprasDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            return new brCompras().Guardar(eComprobante, lDescuentoRecargo, lFormaPago, lPaginacion, lDetalle, lDetalleCI, lDetalleSDR, lCampoAdicional, out numero);
        }
        public bool GuardarPagosExterior(bePagosExterior eComprobante, List<bePagosExteriorFormaPago> lFormaPago,
            List<bePagosExteriorPaginacion> lPaginacion,
            List<bePagosExteriorDetalle> lDetalle, List<bePagosExteriorDetalleCodigoItem> lDetalleCI, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            return new brPagosExterior().Guardar(eComprobante, lFormaPago, lPaginacion, lDetalle, lDetalleCI, lCampoAdicional, out numero);
        }
        public bool GuardarGastosMenores(beGastosMenores eComprobante, List<beGastosMenoresPaginacion> lPaginacion,
            List<beGastosMenoresDetalle> lDetalle, List<beGastosMenoresDetalleCodigoItem> lDetalleCI, List<beEmisorCampoAdicionalRegistro> lCampoAdicional,
            out int numero)
        {
            return new brGastosMenores().Guardar(eComprobante, lPaginacion, lDetalle, lDetalleCI, lCampoAdicional, out numero);
        }
        public bool GuardarRegimenesEspeciales(beRegimenesEspeciales eComprobante, List<beRegimenesEspecialesDescuentoRecargo> lDescuentoRecargo,
            List<beRegimenesEspecialesFormaPago> lFormaPago, List<beRegimenesEspecialesImpuestoAdicional> lImpuestoAdicional,
            List<beRegimenesEspecialesPaginacion> lPaginacion,
            List<beRegimenesEspecialesDetalle> lDetalle, List<beRegimenesEspecialesDetalleCodigoItem> lDetalleCI,
            List<beRegimenesEspecialesDetalleImpuestoAdicional> lDetalleIA,
            List<beRegimenesEspecialesDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            return new brRegimenesEspeciales().Guardar(eComprobante, lDescuentoRecargo, lFormaPago, lImpuestoAdicional, lPaginacion, lDetalle, lDetalleCI, lDetalleIA, lDetalleSDR, lCampoAdicional, out numero);
        }
        public bool GuardarGubernamental(beGubernamental eComprobante, List<beGubernamentalDescuentoRecargo> lDescuentoRecargo,
            List<beGubernamentalFormaPago> lFormaPago, List<beGubernamentalImpuestoAdicional> lImpuestoAdicional,
            List<beGubernamentalPaginacion> lPaginacion,
            List<beGubernamentalDetalle> lDetalle, List<beGubernamentalDetalleCodigoItem> lDetalleCI,
            List<beGubernamentalDetalleImpuestoAdicional> lDetalleIA, List<beGubernamentalDetalleSubCantidad> lbDetalleSC,
            List<beGubernamentalDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            return new brGubernamental().Guardar(eComprobante, lDescuentoRecargo, lFormaPago, lImpuestoAdicional, lPaginacion, lDetalle, lDetalleCI, lDetalleIA, lbDetalleSC, lDetalleSDR, lCampoAdicional, out numero);
        }
        public bool UsuarioValidar(string idEmisor, string username, byte[] password, out beUsuario outUsuario, out List<beSede> outSede, out List<beMenu> outMenu)
        {
            return new brUsuario().Validar(idEmisor, username, password, out outUsuario, out outSede, out outMenu);
        }

        public bool GuardarEmisor(beEmisor oEmisor)
        {
            return new brEmisor().Guardar(oEmisor);
        }
        public bool GuardarConfiguracionSucursal(beConfiguracionEmisor oConfiguracionEmisor)
        {
            return new brConfiguracionEmisor().Guardar(oConfiguracionEmisor);
        }

        public bool ActualizarPasswordDescuentos(beConfiguracionEmisor config)
        {
            return new brConfiguracionEmisor().ActualizarPasswordDescuentos(config);
        }

        public bool ValidarPasswordDescuento(string emisorId, string sedeId, string password)
        {
            return new brConfiguracionEmisor().ValidarPasswordDescuento(emisorId, sedeId, password);
        }
        public bool GuardarSede(beSede oSede)
        {
            return new brSede().Guardar(oSede);
        }
        public string EliminarSedexId(string id, string emisor_id, out bool status)
        {
            return new brSede().Eliminar(id, emisor_id, out status);
        }
        public bool GuardarUsuario(beUsuario oUsuario)
        {
            return new brUsuario().Guardar(oUsuario);
        }
        public bool GuardarSerie(beSerie oSerie)
        {
            return new brSerie().Guardar(oSerie);
        }
        public bool GuardarSerieUsuario(beSerie oserieUsuario)
        {
            return new brSerie().GuardarSerieUsuario(oserieUsuario);
        }
        public bool Usuario_ActualizarPassword(string idEmisor, string username, string credencial)
        {
            beResumen oResumen = null;
            bool seActualizo = false;
            seActualizo = new brUsuario().ActualizarPassword(idEmisor, username, credencial);
            //if (seActualizo)
            //{
            //    brGenerico generico = new brGenerico();
            //    //generico.DeleteEntityAsync("SolicitudesCambioContrasena", "codigo", oResumen.codigo);
            //}
            return seActualizo;
        }
        public bool EliminarUsuario(string idEmisor, string username)
        {
            return new brUsuario().EliminarUsuario(idEmisor, username);
        }
        public bool GuardarRol(beRol oRol)
        {
            return new brRol().Guardar(oRol);
        }
        public bool EliminarMenuEmisorRol(string idEmisor, short rol_id)
        {
            return new brRol().EliminarMenuEmisorRol(idEmisor, rol_id);
        }
        public bool GuardarInventario(List<beInventario> lInventario, string emisor_id, string accion)
        {
            return new brInventario().GuardarInventarioStorage(lInventario, emisor_id, accion);
        }
        public bool ReducirStock(string rncEmisor, List<beInventario> producto, out string mensaje)
        {
            return new brInventario().UpdateCantidad(rncEmisor, producto, out mensaje);
        }
        public bool DevolverStock(string rncEmisor, List<beInventario> producto)
        {
            return new brInventario().DevolverCantidad(rncEmisor, producto);
        }
        public bool GuardarInventarioCompras(List<beInventarioCompras> lInventario, string emisor_id)
        {
            return new brInventario().GuardarCompras(lInventario, emisor_id);
        }
        public async Task<bool> GuardarCategoriaInventario(List<beCategoriaInventario> lCategoriaInventario, string emisor_id)
        {
            return await new brCategoriaInventario().Guardar(lCategoriaInventario, emisor_id);
        }
        public bool GuardarACECF(List<beAprobacionComercial> lAC)
        {
            return new brAprobacionComercial().Guardar(lAC);
        }
        public bool GuardarAnulacion(beAnulacion anulacion, List<beDetalleAnulacion> lDetalle, out int Id_Anulados)
        {
            return new brAnulacion().Guardar(anulacion, lDetalle, out Id_Anulados);
        }
        public bool FirmaGuardar(beFirma beFirma, string EmisorId, out string Respuesta)
        {
            return new brFirma().FirmaGuardar(beFirma, EmisorId, out Respuesta);
        }
        public List<beRegistroQR> GenerarQR(string emisorId, int inicioMesa, int totalMesas, string identificador, string sede_id)
        {
            return new brRegistroQR().GenerarQR(emisorId, inicioMesa, totalMesas, identificador, sede_id);
        }
        public bool GuardarInventarioCatalogo(List<beInventarioCatalogo> lCatalogo, string emisor_id, string sede_id)
        {
            return new brInventario().GuardarCatalogo(lCatalogo, emisor_id, sede_id);
        }
        public bool GuardarCategoriaInventarioCatologo(List<beCategoriaInventario> lCategoriaInventario, string emisor_id)
        {
            return new brCategoriaInventario().GuardarCatalogo(lCategoriaInventario, emisor_id);
        }
        public bool GuardarComanda(beComanda Comanda, out string ticket)
        {
            return new brComanda().Guardar(Comanda, out ticket);
        }
        public bool ActualizarComanda(beComanda Comanda, string ticket)
        {
            return new brComanda().Actualizar(Comanda, ticket);
        }
        public string SolicitarReporteContable(string Desde, string Hasta, string tipoDoc, string IdEmisor, string IdUsuario)
        {
            return new brReporte().SolicitarReporteContable(Desde, Hasta, tipoDoc, IdEmisor, IdUsuario);
        }
        public bool EliminarSolicitud(string id, string nombre, string IdEmisor)
        {
            return new brReporte().EliminarSolicitud(id, nombre, IdEmisor);
        }
        public bool ActualizarStockCatalogo(List<beInventarioCatalogo> lCatalogo, string emisor_id, string sede_id)
        {
            return new brInventario().ActualizarStockCatalogo(lCatalogo, emisor_id, sede_id);
        }
        public bool EliminarPedido(string fechaRegistro, string ticket, string emisorId)
        {
            return new brComanda().Eliminar(fechaRegistro, ticket, emisorId);
        }
        public bool DividirCuenta(beComanda Comanda, out string ticket)
        {
            return new brComanda().DividirCuenta(Comanda, out ticket);
        }
        public string VerificarPassPFX(beFirma oFirma, string EmisorId)
        {
            return new brFirma().VerificarPassPFX(oFirma, EmisorId);
        }
        public bool Guardar(string emisorId, List<beEmisionMasiva> lEmisionMasiva, string usuarioId)
        {
            return new brEmisionMasiva().Guardar(emisorId, lEmisionMasiva, usuarioId);
        }

        //public bool UsuarioValidar(string Ruc, string Usuario, byte[] Clave, out beUsuario OutUsuario)
        //{
        //    return new brUsuario().ValidarUsuario(Ruc, Usuario, Clave, out OutUsuario);
        //}
        public bool ActualizarCierreTurno(string IdEmisor, string IdUsuario, int EstadoCierre, beCierreTurnoCaja turnoCaja)
        {
            return new brUsuario().ActualizarCierreTurno(IdEmisor, IdUsuario, EstadoCierre, turnoCaja);
        }

        public bool GuardarHistorialPlanDocumentos(string emisorId, string razonSocial, bool aceptoCobroDocumentos, string usuarioCreacion, int cantidadDocumentoEmitido)
        {
            return new brHistorialPlanDocumento().GuardarHistorial(emisorId, razonSocial, aceptoCobroDocumentos, usuarioCreacion, cantidadDocumentoEmitido);
        }

        public bool GuardarFacturacionConfigEmisor(beFacturacion data, string emisorId)
        {
            return new brFacturacion().GuardarFacturacionConfig(data, emisorId);
        }

        public bool ActualizarFacturacionPago(beRegistroPagoFacturas pago)
        {
            return new brFacturacion().ActualizarFacturacionPagoStorage(pago);
        }

        public bool GuardarEnvioWhatsapp(beWhatsapp mensaje, out string link)
        {
            return new brWhatsapp().GuardarEnvioWhatsapp(mensaje, out link);
        }

        public bool ActualizarCorreoComprador(string idEmisor, int accion, List<beCorreo> correo)
        {
            return new brCorreo().ActualizarCorreoComprador(idEmisor, accion, correo);
        }

        public bool GestionarBancoCaja(beBancoCaja bancoCaja, int accion)
        {
            return new brGestionar().GestionarBancoCaja(bancoCaja, accion);
        }

        public bool GestionarActivos(beActivos activos, int accion)
        {
            return new brGestionar().GestionarActivos(activos, accion);
        }

        public bool ActualizarCxC(List<beCuentaxCobrar> cuentaxCobrar, string rncEmisor)
        {
            return new brCuentaxCobrar().ActualizarCxC(cuentaxCobrar, rncEmisor);
        }

        public bool GuardarComprobanteEstadoCuenta(beEstadoCuentaObj Comprobante, out string Numero)
        {
            return new brComprobanteEstadoCuenta().Guardar(Comprobante, out Numero);
        }

        public bool GuardarPdfEstadoCuenta(string archivo, string fechaEmision, string rnc, string correlativo)
        {
            return new brComprobanteEstadoCuenta().GuardarPdf(archivo, fechaEmision, rnc, correlativo);
        }

        public bool GuardarHistorialCxC(beHistorialCxC historial)
        {
            return new brCuentaxCobrar().GuardarHistorialCxC(historial);
        }

        public async Task<RespuestaServicio> GuardarProveedores(List<beProveedor> proveedores, int accion, bool esMasivo)
        {
            var respuesta = new RespuestaServicio();

            try
            {
                if (esMasivo)
                {
                    foreach (var p in proveedores)
                    {
                        if (p.TipoDocProveedor.Trim() == "2")
                        {
                            var padron = await new brPadron().Obtener(p.RncProveedor);
                            if (!padron.status)
                            {
                                respuesta.Exito = false;
                                respuesta.Mensaje = $"{p.RncProveedor}";
                                respuesta.CodigoError = 400;
                                return respuesta;
                            }
                            else
                            {
                                p.RazonSocialProveedor = padron.RazonSocial;
                            }
                        }
                    }
                }

                bool guardado = await new brProveedores().GuardarProveedores(proveedores, accion);

                if (guardado)
                {
                    respuesta.Exito = true;
                    respuesta.Mensaje = accion == 1 ? "Se Guardo Proveedor(es)" : accion == 2 ? "Se actualizo Proveedor(es)" : "Se elimino Proveedor(es)";
                    respuesta.CodigoError = 0;
                }
                else
                {
                    respuesta.Exito = false;
                    respuesta.Mensaje = "Error al guardar los proveedores";
                    respuesta.CodigoError = 500;
                }
            }
            catch (Exception ex)
            {
                respuesta.Exito = false;
                respuesta.Mensaje = $"Error: {ex.Message}";
                respuesta.CodigoError = 500;
            }

            return respuesta;
        }

        public async Task<beRespuesta> GuardarComprobanteManualCompra(beRCompras eComprobante, List<beRComprasDetalle> lDetalle)
        {
            beRespuesta respuesta = new beRespuesta();

            try
            {
                var repo = new brRCompras();

                var existe = await repo.ExisteComprobante(
                    eComprobante.rncComprador,
                    eComprobante.rncProveedor,
                    eComprobante.serie,
                    eComprobante.numero.ToString()
                );

                var existeCliente = await repo.ExisteCliente(eComprobante.rncComprador);
                if (!existeCliente)
                {
                    respuesta.Estado = false;
                    respuesta.Mensaje = $"El proveedor {eComprobante.rncProveedor} no es cliente registrado en JDM. ";
                    return respuesta;
                }

                if (!existe)
                {                    
                    var seGuardo = await repo.Save(eComprobante, lDetalle);
                    var existeProveedor = await repo.ExisteProveedorAsync(eComprobante.rncComprador,eComprobante.rncProveedor);
                    if (seGuardo && !existeProveedor)
                    {
                        _ = new brProveedores().GuardarProveedores(new List<beProveedor>()
                    {
                        new beProveedor()
                        {
                            RncComprador = eComprobante.rncComprador ?? string.Empty,
                            RazonSocialProveedor = eComprobante.razonSocialProveedor ?? string.Empty,
                            RncProveedor = eComprobante.rncProveedor ?? string.Empty,
                            CorreoPrincial = string.Empty,
                            Telefono =string.Empty,
                            Cuenta = new brBus().ListarBancoCaja(eComprobante.rncComprador ?? string.Empty).Where(x => x.Banc_EsCuentaPrincipal == true)?.Select(x => x.Banc_Id).FirstOrDefault(),
                            TipoDocProveedor = "2"
                        }
                    }, 1);
                    }

                    if (seGuardo)
                    {
                        respuesta.Estado = true;
                        respuesta.Mensaje = "Se registró el comprobante correctamente";
                        return respuesta;
                    }

                    respuesta.Estado = false;
                    respuesta.Mensaje = "Hubo problemas al registrar el comprobante";
                    return respuesta;
                }
                else
                {
                    respuesta.Estado = false;
                    respuesta.Mensaje = $"Ya se encuentra registrado el comprobante {eComprobante.serie} - {eComprobante.numero}";
                    return respuesta;
                }
            }
            catch (Exception ex)
            {
                return new beRespuesta
                {
                    Estado = false,
                    Mensaje = $"Error interno: {ex.Message}"
                };
            }
        }

        public async Task<List<ResultadoSubidaResponse>> SubirArchivos(List<beArchivoRequest> request)
        {
            return await new brSubirArchivos().SubirArchivos(request);
        }
        public bool GuardarEstadoCobranzas(string RncCliente, string RazonSocial, short Estado, string Observacion, string UsuarioId)
        {
            return new brJdm().GuardarEstadoCobranzas(RncCliente, RazonSocial, Estado, Observacion, UsuarioId);
        }
    }
}
