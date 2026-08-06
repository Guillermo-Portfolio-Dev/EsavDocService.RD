using EsavBe;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavDa
{
    public class daRegimenesEspeciales
    {
        public bool Guardar(SqlConnection cnn, beRegimenesEspeciales eRegimenesEspeciales, out int outNumero)
        {
            bool status = false;
            outNumero = 0;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_RegimenesEspeciales_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@serie_id", eRegimenesEspeciales.serie_id);
                cmd.Parameters.AddWithValue("@version", eRegimenesEspeciales.version);
                cmd.Parameters.AddWithValue("@cat01_id", eRegimenesEspeciales.cat01_id);
                if (eRegimenesEspeciales.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", eRegimenesEspeciales.fechaVencSecuencia);
                cmd.Parameters.AddWithValue("@envioDiferido", eRegimenesEspeciales.envioDiferido);
                cmd.Parameters.AddWithValue("@cat16_id", eRegimenesEspeciales.cat16_id);
                cmd.Parameters.AddWithValue("@cat51_id", eRegimenesEspeciales.cat51_id);
                cmd.Parameters.AddWithValue("@cat60_id", eRegimenesEspeciales.cat60_id);
                if (eRegimenesEspeciales.fechaLimitePago != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaLimitePago", eRegimenesEspeciales.fechaLimitePago);
                cmd.Parameters.AddWithValue("@terminoPago", eRegimenesEspeciales.terminoPago);
                cmd.Parameters.AddWithValue("@cat61_id", eRegimenesEspeciales.cat61_id);
                cmd.Parameters.AddWithValue("@numeroCuentaPago", eRegimenesEspeciales.numeroCuentaPago);
                cmd.Parameters.AddWithValue("@bancoPago", eRegimenesEspeciales.bancoPago);
                if (eRegimenesEspeciales.fechaDesde != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDesde", eRegimenesEspeciales.fechaDesde);
                if (eRegimenesEspeciales.fechaHasta != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaHasta", eRegimenesEspeciales.fechaHasta);
                cmd.Parameters.AddWithValue("@totalPaginas", eRegimenesEspeciales.totalPaginas);
                cmd.Parameters.AddWithValue("@sede_id", eRegimenesEspeciales.sede_id);
                cmd.Parameters.AddWithValue("@emisor_id", eRegimenesEspeciales.emisor_id);
                cmd.Parameters.AddWithValue("@cat06_idEmisor", eRegimenesEspeciales.cat06_idEmisor);
                cmd.Parameters.AddWithValue("@razonSocialEmisor", eRegimenesEspeciales.razonSocialEmisor);
                cmd.Parameters.AddWithValue("@nombreComercialEmisor", eRegimenesEspeciales.nombreComercialEmisor);
                cmd.Parameters.AddWithValue("@nombreSede", eRegimenesEspeciales.nombreSede);
                cmd.Parameters.AddWithValue("@direccionEmisor", eRegimenesEspeciales.direccionEmisor);
                cmd.Parameters.AddWithValue("@ubigeoEmisor", eRegimenesEspeciales.ubigeoEmisor);
                cmd.Parameters.AddWithValue("@distritoEmisor", eRegimenesEspeciales.distritoEmisor);
                cmd.Parameters.AddWithValue("@municipioEmisor", eRegimenesEspeciales.municipioEmisor);
                cmd.Parameters.AddWithValue("@provinciaEmisor", eRegimenesEspeciales.provinciaEmisor);
                cmd.Parameters.AddWithValue("@telefonoEmisor", eRegimenesEspeciales.telefonoEmisor);
                cmd.Parameters.AddWithValue("@emailEmisor", eRegimenesEspeciales.emailEmisor);
                cmd.Parameters.AddWithValue("@webSiteEmisor", eRegimenesEspeciales.webSiteEmisor);
                cmd.Parameters.AddWithValue("@actividadEconomica", eRegimenesEspeciales.actividadEconomica);
                cmd.Parameters.AddWithValue("@codigoVendedor", eRegimenesEspeciales.codigoVendedor);
                cmd.Parameters.AddWithValue("@numeroFacturaInterna", eRegimenesEspeciales.numeroFacturaInterna);
                cmd.Parameters.AddWithValue("@numeroPedidoInterno", eRegimenesEspeciales.numeroPedidoInterno);
                cmd.Parameters.AddWithValue("@zonaVenta", eRegimenesEspeciales.zonaVenta);
                cmd.Parameters.AddWithValue("@rutaVenta", eRegimenesEspeciales.rutaVenta);
                cmd.Parameters.AddWithValue("@infoAdicionalEmisor", eRegimenesEspeciales.infoAdicionalEmisor);
                if (eRegimenesEspeciales.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", eRegimenesEspeciales.fechaEmision);
                if (eRegimenesEspeciales.fechaVencimiento != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencimiento", eRegimenesEspeciales.fechaVencimiento);
                cmd.Parameters.AddWithValue("@idComprador", eRegimenesEspeciales.idComprador);
                cmd.Parameters.AddWithValue("@cat06_idComprador", eRegimenesEspeciales.cat06_idComprador);
                cmd.Parameters.AddWithValue("@razonSocialComprador", eRegimenesEspeciales.razonSocialComprador);
                cmd.Parameters.AddWithValue("@contactoComprador", eRegimenesEspeciales.contactoComprador);
                cmd.Parameters.AddWithValue("@emailComprador", eRegimenesEspeciales.emailComprador);
                cmd.Parameters.AddWithValue("@direccionComprador", eRegimenesEspeciales.direccionComprador);
                cmd.Parameters.AddWithValue("@ubigeoComprador", eRegimenesEspeciales.ubigeoComprador);
                cmd.Parameters.AddWithValue("@distritoComprador", eRegimenesEspeciales.distritoComprador);
                cmd.Parameters.AddWithValue("@municipioComprador", eRegimenesEspeciales.municipioComprador);
                cmd.Parameters.AddWithValue("@provinciaComprador", eRegimenesEspeciales.provinciaComprador);
                if (eRegimenesEspeciales.fechaEntrega != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEntrega", eRegimenesEspeciales.fechaEntrega);
                cmd.Parameters.AddWithValue("@contactoEntrega", eRegimenesEspeciales.contactoEntrega);
                cmd.Parameters.AddWithValue("@direccionEntrega", eRegimenesEspeciales.direccionEntrega);
                cmd.Parameters.AddWithValue("@telefonoEntrega", eRegimenesEspeciales.telefonoEntrega);
                if (eRegimenesEspeciales.fechaOrdenCompra != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaOrdenCompra", eRegimenesEspeciales.fechaOrdenCompra);
                cmd.Parameters.AddWithValue("@numeroOrdenCompra", eRegimenesEspeciales.numeroOrdenCompra);
                cmd.Parameters.AddWithValue("@codigoInternoComprador", eRegimenesEspeciales.codigoInternoComprador);
                cmd.Parameters.AddWithValue("@responsablePago", eRegimenesEspeciales.responsablePago);
                cmd.Parameters.AddWithValue("@infoAdicionalComprador", eRegimenesEspeciales.infoAdicionalComprador);
                if (eRegimenesEspeciales.fechaEmbarque != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmbarque", eRegimenesEspeciales.fechaEmbarque);
                cmd.Parameters.AddWithValue("@numeroEmbarque", eRegimenesEspeciales.numeroEmbarque);
                cmd.Parameters.AddWithValue("@numeroContenedor", eRegimenesEspeciales.numeroContenedor);
                cmd.Parameters.AddWithValue("@numeroReferencia", eRegimenesEspeciales.numeroReferencia);
                cmd.Parameters.AddWithValue("@pesoBruto", eRegimenesEspeciales.pesoBruto);
                cmd.Parameters.AddWithValue("@pesoNeto", eRegimenesEspeciales.pesoNeto);
                cmd.Parameters.AddWithValue("@cat03_idPesoBruto", eRegimenesEspeciales.cat03_idPesoBruto);
                cmd.Parameters.AddWithValue("@cat03_idPesoNeto", eRegimenesEspeciales.cat03_idPesoNeto);
                cmd.Parameters.AddWithValue("@cantidadBulto", eRegimenesEspeciales.cantidadBulto);
                cmd.Parameters.AddWithValue("@cat03_idBulto", eRegimenesEspeciales.cat03_idBulto);
                cmd.Parameters.AddWithValue("@volumenBulto", eRegimenesEspeciales.volumenBulto);
                cmd.Parameters.AddWithValue("@cat03_idVolumenBulto", eRegimenesEspeciales.cat03_idVolumenBulto);
                cmd.Parameters.AddWithValue("@conductor", eRegimenesEspeciales.conductor);
                cmd.Parameters.AddWithValue("@documentoTransporte", eRegimenesEspeciales.documentoTransporte);
                cmd.Parameters.AddWithValue("@ficha", eRegimenesEspeciales.ficha);
                cmd.Parameters.AddWithValue("@placa", eRegimenesEspeciales.placa);
                cmd.Parameters.AddWithValue("@rutaTransporte", eRegimenesEspeciales.rutaTransporte);
                cmd.Parameters.AddWithValue("@zonaTransporte", eRegimenesEspeciales.zonaTransporte);
                cmd.Parameters.AddWithValue("@numeroAlbaran", eRegimenesEspeciales.numeroAlbaran);
                cmd.Parameters.AddWithValue("@montoExento", eRegimenesEspeciales.montoExento);
                cmd.Parameters.AddWithValue("@montoImpuestoAdicional", eRegimenesEspeciales.montoImpuestoAdicional);
                cmd.Parameters.AddWithValue("@montoTotal", eRegimenesEspeciales.montoTotal);
                cmd.Parameters.AddWithValue("@montoNoFacturable", eRegimenesEspeciales.montoNoFacturable);
                cmd.Parameters.AddWithValue("@montoPeriodo", eRegimenesEspeciales.montoPeriodo);
                cmd.Parameters.AddWithValue("@saldoAnterior", eRegimenesEspeciales.saldoAnterior);
                cmd.Parameters.AddWithValue("@montoAvancePago", eRegimenesEspeciales.montoAvancePago);
                cmd.Parameters.AddWithValue("@ValorPagar", eRegimenesEspeciales.ValorPagar);
                cmd.Parameters.AddWithValue("@cat02_id", eRegimenesEspeciales.cat02_id);
                cmd.Parameters.AddWithValue("@tipoCambio", eRegimenesEspeciales.tipoCambio);
                cmd.Parameters.AddWithValue("@anulado", eRegimenesEspeciales.anulado);
                cmd.Parameters.AddWithValue("@created_by", eRegimenesEspeciales.created_by);
                cmd.Parameters.AddWithValue("@correlativoFinal", eRegimenesEspeciales.correlativoFinal);
                var modoPago = eRegimenesEspeciales.FormaPago.Replace("'", "\"");
                cmd.Parameters.AddWithValue("@forma_pago", modoPago);
                cmd.Parameters.AddWithValue("@MontoRecibido", eRegimenesEspeciales.MontoRecibido);
                cmd.Parameters.AddWithValue("@Vuelto", eRegimenesEspeciales.Vuelto);

                cmd.Parameters.AddWithValue("@numero", eRegimenesEspeciales.numero).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    outNumero = (int)cmd.Parameters["@numero"].Value;
                    status = true;
                }
            }
            return status;
        }
        public bool GuardarDescuentoRecargo(SqlConnection cnn, beRegimenesEspecialesDescuentoRecargo eDescuentoRecargo)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_RegimenesEspecialesDescuentoRecargo_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", eDescuentoRecargo.emisor_id);
                cmd.Parameters.AddWithValue("@serie_id", eDescuentoRecargo.serie_id);
                cmd.Parameters.AddWithValue("@numero", eDescuentoRecargo.numero);
                cmd.Parameters.AddWithValue("@cat01_id", eDescuentoRecargo.cat01_id);
                cmd.Parameters.AddWithValue("@cat63_id", eDescuentoRecargo.cat63_id);
                cmd.Parameters.AddWithValue("@indicadorNorma1007", eDescuentoRecargo.indicadorNorma1007);
                cmd.Parameters.AddWithValue("@descripcion", eDescuentoRecargo.descripcion);
                cmd.Parameters.AddWithValue("@tipoValor", eDescuentoRecargo.tipoValor);
                cmd.Parameters.AddWithValue("@pctdescuentoRecargo", eDescuentoRecargo.pctdescuentoRecargo);
                cmd.Parameters.AddWithValue("@montoDescuentoRecargo", eDescuentoRecargo.montoDescuentoRecargo);
                cmd.Parameters.AddWithValue("@cat07_id", eDescuentoRecargo.cat07_id);

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1) status = true;
            }
            return status;
        }
        public bool GuardarFormaPago(SqlConnection cnn, beRegimenesEspecialesFormaPago eFormaPago)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_RegimenesEspecialesFormaPago_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", eFormaPago.emisor_id);
                cmd.Parameters.AddWithValue("@serie_id", eFormaPago.serie_id);
                cmd.Parameters.AddWithValue("@numero", eFormaPago.numero);
                cmd.Parameters.AddWithValue("@cat01_id", eFormaPago.cat01_id);
                cmd.Parameters.AddWithValue("@cat59_id", eFormaPago.cat59_id);
                cmd.Parameters.AddWithValue("@monto", eFormaPago.monto);

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1) status = true;
            }
            return status;
        }
        public bool GuardarImpuestoAdicional(SqlConnection cnn, beRegimenesEspecialesImpuestoAdicional eImpuestoAdicional)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_RegimenesEspecialesImpuestoAdicional_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", eImpuestoAdicional.emisor_id);
                cmd.Parameters.AddWithValue("@serie_id", eImpuestoAdicional.serie_id);
                cmd.Parameters.AddWithValue("@numero", eImpuestoAdicional.numero);
                cmd.Parameters.AddWithValue("@cat01_id", eImpuestoAdicional.cat01_id);
                cmd.Parameters.AddWithValue("@cat05_id", eImpuestoAdicional.cat05_id);
                cmd.Parameters.AddWithValue("@cat05_tasa", eImpuestoAdicional.cat05_tasa);
                cmd.Parameters.AddWithValue("@monto", eImpuestoAdicional.monto);

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1) status = true;
            }
            return status;
        }
        public bool GuardarPaginacion(SqlConnection cnn, beRegimenesEspecialesPaginacion ePaginacion)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_RegimenesEspecialesPaginacion_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", ePaginacion.emisor_id);
                cmd.Parameters.AddWithValue("@serie_id", ePaginacion.serie_id);
                cmd.Parameters.AddWithValue("@numero", ePaginacion.numero);
                cmd.Parameters.AddWithValue("@cat01_id", ePaginacion.cat01_id);
                cmd.Parameters.AddWithValue("@NroPagina", ePaginacion.NroPagina);
                cmd.Parameters.AddWithValue("@InicioDetalle", ePaginacion.InicioDetalle);
                cmd.Parameters.AddWithValue("@FinDetalle", ePaginacion.FinDetalle);
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalMontoExento", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.SubtotalMontoExento });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalImpuestoAdicional", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.SubtotalImpuestoAdicional });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalOtrosImpuestos", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.SubtotalOtrosImpuestos });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@MontoSubtotal", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.MontoSubtotal });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalMontoNoFacturable", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.SubtotalMontoNoFacturable });
                cmd.Parameters.AddWithValue("@created_by", ePaginacion.created_by);

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1) status = true;
            }
            return status;
        }
    }
}
