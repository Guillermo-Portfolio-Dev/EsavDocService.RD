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
    public class daExportacion
    {
        public bool Guardar(SqlConnection cnn, beExportacion eExportacion, out int outNumero)
        {
            bool status = false;
            outNumero = 0;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_ComprobanteExportacion_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@serie_id", eExportacion.serie_id);
                cmd.Parameters.AddWithValue("@version", eExportacion.version);
                cmd.Parameters.AddWithValue("@cat01_id", eExportacion.cat01_id);
                if (eExportacion.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", eExportacion.fechaVencSecuencia);
                cmd.Parameters.AddWithValue("@envioDiferido", eExportacion.envioDiferido);
                cmd.Parameters.AddWithValue("@cat16_id", eExportacion.cat16_id);
                cmd.Parameters.AddWithValue("@cat51_id", eExportacion.cat51_id);
                cmd.Parameters.AddWithValue("@cat60_id", eExportacion.cat60_id);
                if (eExportacion.fechaLimitePago != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaLimitePago", eExportacion.fechaLimitePago);
                cmd.Parameters.AddWithValue("@terminoPago", eExportacion.terminoPago);
                cmd.Parameters.AddWithValue("@cat61_id", eExportacion.cat61_id);
                cmd.Parameters.AddWithValue("@numeroCuentaPago", eExportacion.numeroCuentaPago);
                cmd.Parameters.AddWithValue("@bancoPago", eExportacion.bancoPago);
                if (eExportacion.fechaDesde != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDesde", eExportacion.fechaDesde);
                if (eExportacion.fechaHasta != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaHasta", eExportacion.fechaHasta);
                cmd.Parameters.AddWithValue("@totalPaginas", eExportacion.totalPaginas);
                cmd.Parameters.AddWithValue("@sede_id", eExportacion.sede_id);
                cmd.Parameters.AddWithValue("@emisor_id", eExportacion.emisor_id);
                cmd.Parameters.AddWithValue("@cat06_idEmisor", eExportacion.cat06_idEmisor);
                cmd.Parameters.AddWithValue("@razonSocialEmisor", eExportacion.razonSocialEmisor);
                cmd.Parameters.AddWithValue("@nombreComercialEmisor", eExportacion.nombreComercialEmisor);
                cmd.Parameters.AddWithValue("@nombreSede", eExportacion.nombreSede);
                cmd.Parameters.AddWithValue("@direccionEmisor", eExportacion.direccionEmisor);
                cmd.Parameters.AddWithValue("@ubigeoEmisor", eExportacion.ubigeoEmisor);
                cmd.Parameters.AddWithValue("@distritoEmisor", eExportacion.distritoEmisor);
                cmd.Parameters.AddWithValue("@municipioEmisor", eExportacion.municipioEmisor);
                cmd.Parameters.AddWithValue("@provinciaEmisor", eExportacion.provinciaEmisor);
                cmd.Parameters.AddWithValue("@telefonoEmisor", eExportacion.telefonoEmisor);
                cmd.Parameters.AddWithValue("@emailEmisor", eExportacion.emailEmisor);
                cmd.Parameters.AddWithValue("@webSiteEmisor", eExportacion.webSiteEmisor);
                cmd.Parameters.AddWithValue("@actividadEconomica", eExportacion.actividadEconomica);
                cmd.Parameters.AddWithValue("@codigoVendedor", eExportacion.codigoVendedor);
                cmd.Parameters.AddWithValue("@numeroFacturaInterna", eExportacion.numeroFacturaInterna);
                cmd.Parameters.AddWithValue("@numeroPedidoInterno", eExportacion.numeroPedidoInterno);
                cmd.Parameters.AddWithValue("@zonaVenta", eExportacion.zonaVenta);
                cmd.Parameters.AddWithValue("@rutaVenta", eExportacion.rutaVenta);
                cmd.Parameters.AddWithValue("@infoAdicionalEmisor", eExportacion.infoAdicionalEmisor);
                if (eExportacion.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", eExportacion.fechaEmision);
                if (eExportacion.fechaVencimiento != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencimiento", eExportacion.fechaVencimiento);
                cmd.Parameters.AddWithValue("@idComprador", eExportacion.idComprador);
                cmd.Parameters.AddWithValue("@cat06_idComprador", eExportacion.cat06_idComprador);
                cmd.Parameters.AddWithValue("@razonSocialComprador", eExportacion.razonSocialComprador);
                cmd.Parameters.AddWithValue("@contactoComprador", eExportacion.contactoComprador);
                cmd.Parameters.AddWithValue("@emailComprador", eExportacion.emailComprador);
                cmd.Parameters.AddWithValue("@direccionComprador", eExportacion.direccionComprador);
                cmd.Parameters.AddWithValue("@ubigeoComprador", eExportacion.ubigeoComprador);
                cmd.Parameters.AddWithValue("@distritoComprador", eExportacion.distritoComprador);
                cmd.Parameters.AddWithValue("@municipioComprador", eExportacion.municipioComprador);
                cmd.Parameters.AddWithValue("@provinciaComprador", eExportacion.provinciaComprador);
                if (eExportacion.fechaEntrega != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEntrega", eExportacion.fechaEntrega);
                cmd.Parameters.AddWithValue("@contactoEntrega", eExportacion.contactoEntrega);
                cmd.Parameters.AddWithValue("@direccionEntrega", eExportacion.direccionEntrega);
                cmd.Parameters.AddWithValue("@telefonoEntrega", eExportacion.telefonoEntrega);
                if (eExportacion.fechaOrdenCompra != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaOrdenCompra", eExportacion.fechaOrdenCompra);
                cmd.Parameters.AddWithValue("@numeroOrdenCompra", eExportacion.numeroOrdenCompra);
                cmd.Parameters.AddWithValue("@codigoInternoComprador", eExportacion.codigoInternoComprador);
                cmd.Parameters.AddWithValue("@responsablePago", eExportacion.responsablePago);
                cmd.Parameters.AddWithValue("@infoAdicionalComprador", eExportacion.infoAdicionalComprador);
                if (eExportacion.fechaEmbarque != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmbarque", eExportacion.fechaEmbarque);
                cmd.Parameters.AddWithValue("@numeroEmbarque", eExportacion.numeroEmbarque);
                cmd.Parameters.AddWithValue("@numeropuertoembarque", eExportacion.numeroPuertoEmbarque);
                cmd.Parameters.AddWithValue("@condicionesentrega", eExportacion.condicionesEntrega);
                cmd.Parameters.AddWithValue("@totalfob", eExportacion.totalFob);
                cmd.Parameters.AddWithValue("@seguro", eExportacion.seguro);
                cmd.Parameters.AddWithValue("@flete", eExportacion.flete);
                cmd.Parameters.AddWithValue("@totalcif", eExportacion.totalCif);
                cmd.Parameters.AddWithValue("@regimenaduanero", eExportacion.regimenAduanero);
                cmd.Parameters.AddWithValue("@nombrepuertosalida", eExportacion.nombrePuertoSalida);
                cmd.Parameters.AddWithValue("@nombrepuertodesembarque", eExportacion.nombrePuertoDesembarque);
                cmd.Parameters.AddWithValue("@numeroContenedor", eExportacion.numeroContenedor);
                cmd.Parameters.AddWithValue("@numeroReferencia", eExportacion.numeroReferencia);
                cmd.Parameters.AddWithValue("@pesoBruto", eExportacion.pesoBruto);
                cmd.Parameters.AddWithValue("@pesoNeto", eExportacion.pesoNeto);
                cmd.Parameters.AddWithValue("@cat03_idPesoBruto", eExportacion.cat03_idPesoBruto);
                cmd.Parameters.AddWithValue("@cat03_idPesoNeto", eExportacion.cat03_idPesoNeto);
                cmd.Parameters.AddWithValue("@cantidadBulto", eExportacion.cantidadBulto);
                cmd.Parameters.AddWithValue("@cat03_idBulto", eExportacion.cat03_idBulto);
                cmd.Parameters.AddWithValue("@volumenBulto", eExportacion.volumenBulto);
                cmd.Parameters.AddWithValue("@cat03_idVolumenBulto", eExportacion.cat03_idVolumenBulto);
                cmd.Parameters.AddWithValue("@conductor", eExportacion.conductor);
                cmd.Parameters.AddWithValue("@documentoTransporte", eExportacion.documentoTransporte);
                cmd.Parameters.AddWithValue("@ficha", eExportacion.ficha);
                cmd.Parameters.AddWithValue("@placa", eExportacion.placa);
                cmd.Parameters.AddWithValue("@rutaTransporte", eExportacion.rutaTransporte);
                cmd.Parameters.AddWithValue("@zonaTransporte", eExportacion.zonaTransporte);
                cmd.Parameters.AddWithValue("@numeroAlbaran", eExportacion.numeroAlbaran);
                cmd.Parameters.AddWithValue("@montoGravadoTotal", eExportacion.montoGravadoTotal);
                cmd.Parameters.AddWithValue("@montoGravadoI3", eExportacion.montoGravadoI3);
                cmd.Parameters.AddWithValue("@ITBISt3", eExportacion.ITBISt3);
                cmd.Parameters.AddWithValue("@TotalITBIS", eExportacion.TotalITBIS);
                cmd.Parameters.AddWithValue("@TotalITBISt3", eExportacion.TotalITBISt3);
                cmd.Parameters.AddWithValue("@montoTotal", eExportacion.montoTotal);
                cmd.Parameters.AddWithValue("@montoNoFacturable", eExportacion.montoNoFacturable);
                cmd.Parameters.AddWithValue("@montoPeriodo", eExportacion.montoPeriodo);
                cmd.Parameters.AddWithValue("@saldoAnterior", eExportacion.saldoAnterior);
                cmd.Parameters.AddWithValue("@montoAvancePago", eExportacion.montoAvancePago);
                cmd.Parameters.AddWithValue("@ValorPagar", eExportacion.ValorPagar);
                cmd.Parameters.AddWithValue("@cat02_id", eExportacion.cat02_id);
                cmd.Parameters.AddWithValue("@tipoCambio", eExportacion.tipoCambio);
                cmd.Parameters.AddWithValue("@anulado", eExportacion.anulado);
                cmd.Parameters.AddWithValue("@created_by", eExportacion.created_by);
                cmd.Parameters.AddWithValue("@correlativoFinal", eExportacion.correlativoFinal);
                var modoPago = eExportacion.FormaPago.Replace("'", "\"");
                cmd.Parameters.AddWithValue("@forma_pago", modoPago);
                cmd.Parameters.AddWithValue("@MontoRecibido", eExportacion.MontoRecibido);
                cmd.Parameters.AddWithValue("@Vuelto", eExportacion.Vuelto);

                cmd.Parameters.AddWithValue("@numero", eExportacion.numero).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    outNumero = (int)cmd.Parameters["@numero"].Value;
                    status = true;
                }
            }
            return status;
        }
        public bool GuardarDescuentoRecargo(SqlConnection cnn, beExportacionDescuentoRecargo eDescuentoRecargo)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_ComprobanteExportacionDescuentoRecargo_Guardar", cnn))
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
        public bool GuardarFormaPago(SqlConnection cnn, beExportacionFormaPago eFormaPago)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_ComprobanteExportacionFormaPago_Guardar", cnn))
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
        public bool GuardarPaginacion(SqlConnection cnn, beExportacionPaginacion ePaginacion)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_ComprobanteExportacionPaginacion_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", ePaginacion.emisor_id);
                cmd.Parameters.AddWithValue("@serie_id", ePaginacion.serie_id);
                cmd.Parameters.AddWithValue("@numero", ePaginacion.numero);
                cmd.Parameters.AddWithValue("@cat01_id", ePaginacion.cat01_id);
                cmd.Parameters.AddWithValue("@NroPagina", ePaginacion.NroPagina);
                cmd.Parameters.AddWithValue("@InicioDetalle", ePaginacion.InicioDetalle);
                cmd.Parameters.AddWithValue("@FinDetalle", ePaginacion.FinDetalle);
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalMontoGravadoTotal", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.SubtotalMontoGravadoTotal });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalMontoGravadoI3", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.SubtotalMontoGravadoI3 });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalITBIS", SqlDbType = SqlDbType.Decimal, Precision = 10, Scale = 2, Value = ePaginacion.SubtotalITBIS });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalITBISI3", SqlDbType = SqlDbType.Decimal, Precision = 10, Scale = 2, Value = ePaginacion.SubtotalITBISI3 });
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
