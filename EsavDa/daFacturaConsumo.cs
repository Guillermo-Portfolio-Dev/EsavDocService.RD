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
    public class daFacturaConsumo
    {
        public bool Guardar(SqlConnection cnn, beFacturaConsumo eFacturaConsumo, out int outNumero, string Guid)
        {
            bool status = false;
            outNumero = 0;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_FacturaConsumo_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@serie_id", eFacturaConsumo.serie_id);
                cmd.Parameters.AddWithValue("@version", eFacturaConsumo.version);
                cmd.Parameters.AddWithValue("@cat01_id", eFacturaConsumo.cat01_id);
                if (eFacturaConsumo.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", eFacturaConsumo.fechaVencSecuencia);
                cmd.Parameters.AddWithValue("@envioDiferido", eFacturaConsumo.envioDiferido);
                cmd.Parameters.AddWithValue("@cat16_id", eFacturaConsumo.cat16_id);
                cmd.Parameters.AddWithValue("@cat51_id", eFacturaConsumo.cat51_id);
                cmd.Parameters.AddWithValue("@cat60_id", eFacturaConsumo.cat60_id);
                if (eFacturaConsumo.fechaLimitePago != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaLimitePago", eFacturaConsumo.fechaLimitePago);
                cmd.Parameters.AddWithValue("@terminoPago", eFacturaConsumo.terminoPago);
                cmd.Parameters.AddWithValue("@cat61_id", eFacturaConsumo.cat61_id);
                cmd.Parameters.AddWithValue("@numeroCuentaPago", eFacturaConsumo.numeroCuentaPago);
                cmd.Parameters.AddWithValue("@bancoPago", eFacturaConsumo.bancoPago);
                if (eFacturaConsumo.fechaDesde != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDesde", eFacturaConsumo.fechaDesde);
                if (eFacturaConsumo.fechaHasta != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaHasta", eFacturaConsumo.fechaHasta);
                cmd.Parameters.AddWithValue("@totalPaginas", eFacturaConsumo.totalPaginas);
                cmd.Parameters.AddWithValue("@sede_id", eFacturaConsumo.sede_id);
                cmd.Parameters.AddWithValue("@emisor_id", eFacturaConsumo.emisor_id);
                cmd.Parameters.AddWithValue("@cat06_idEmisor", eFacturaConsumo.cat06_idEmisor);
                cmd.Parameters.AddWithValue("@razonSocialEmisor", eFacturaConsumo.razonSocialEmisor);
                cmd.Parameters.AddWithValue("@nombreComercialEmisor", eFacturaConsumo.nombreComercialEmisor);
                cmd.Parameters.AddWithValue("@nombreSede", eFacturaConsumo.nombreSede);
                cmd.Parameters.AddWithValue("@direccionEmisor", eFacturaConsumo.direccionEmisor);
                cmd.Parameters.AddWithValue("@ubigeoEmisor", eFacturaConsumo.ubigeoEmisor);
                cmd.Parameters.AddWithValue("@distritoEmisor", eFacturaConsumo.distritoEmisor);
                cmd.Parameters.AddWithValue("@municipioEmisor", eFacturaConsumo.municipioEmisor);
                cmd.Parameters.AddWithValue("@provinciaEmisor", eFacturaConsumo.provinciaEmisor);
                cmd.Parameters.AddWithValue("@telefonoEmisor", eFacturaConsumo.telefonoEmisor);
                cmd.Parameters.AddWithValue("@emailEmisor", eFacturaConsumo.emailEmisor);
                cmd.Parameters.AddWithValue("@webSiteEmisor", eFacturaConsumo.webSiteEmisor);
                cmd.Parameters.AddWithValue("@actividadEconomica", eFacturaConsumo.actividadEconomica);
                cmd.Parameters.AddWithValue("@codigoVendedor", eFacturaConsumo.codigoVendedor);
                cmd.Parameters.AddWithValue("@numeroFacturaInterna", eFacturaConsumo.numeroFacturaInterna);
                cmd.Parameters.AddWithValue("@numeroPedidoInterno", eFacturaConsumo.numeroPedidoInterno);
                cmd.Parameters.AddWithValue("@zonaVenta", eFacturaConsumo.zonaVenta);
                cmd.Parameters.AddWithValue("@rutaVenta", eFacturaConsumo.rutaVenta);
                cmd.Parameters.AddWithValue("@infoAdicionalEmisor", eFacturaConsumo.infoAdicionalEmisor);
                if (eFacturaConsumo.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", eFacturaConsumo.fechaEmision);
                if (eFacturaConsumo.fechaVencimiento != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencimiento", eFacturaConsumo.fechaVencimiento);
                cmd.Parameters.AddWithValue("@idComprador", eFacturaConsumo.idComprador);
                cmd.Parameters.AddWithValue("@cat06_idComprador", eFacturaConsumo.cat06_idComprador);
                cmd.Parameters.AddWithValue("@razonSocialComprador", eFacturaConsumo.razonSocialComprador);
                cmd.Parameters.AddWithValue("@contactoComprador", eFacturaConsumo.contactoComprador);
                cmd.Parameters.AddWithValue("@emailComprador", eFacturaConsumo.emailComprador);
                cmd.Parameters.AddWithValue("@direccionComprador", eFacturaConsumo.direccionComprador);
                cmd.Parameters.AddWithValue("@ubigeoComprador", eFacturaConsumo.ubigeoComprador);
                cmd.Parameters.AddWithValue("@distritoComprador", eFacturaConsumo.distritoComprador);
                cmd.Parameters.AddWithValue("@municipioComprador", eFacturaConsumo.municipioComprador);
                cmd.Parameters.AddWithValue("@provinciaComprador", eFacturaConsumo.provinciaComprador);
                if (eFacturaConsumo.fechaEntrega != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEntrega", eFacturaConsumo.fechaEntrega);
                cmd.Parameters.AddWithValue("@contactoEntrega", eFacturaConsumo.contactoEntrega);
                cmd.Parameters.AddWithValue("@direccionEntrega", eFacturaConsumo.direccionEntrega);
                cmd.Parameters.AddWithValue("@telefonoEntrega", eFacturaConsumo.telefonoEntrega);
                if (eFacturaConsumo.fechaOrdenCompra != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaOrdenCompra", eFacturaConsumo.fechaOrdenCompra);
                cmd.Parameters.AddWithValue("@numeroOrdenCompra", eFacturaConsumo.numeroOrdenCompra);
                cmd.Parameters.AddWithValue("@codigoInternoComprador", eFacturaConsumo.codigoInternoComprador);
                cmd.Parameters.AddWithValue("@responsablePago", eFacturaConsumo.responsablePago);
                cmd.Parameters.AddWithValue("@infoAdicionalComprador", eFacturaConsumo.infoAdicionalComprador);
                if (eFacturaConsumo.fechaEmbarque != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmbarque", eFacturaConsumo.fechaEmbarque);
                cmd.Parameters.AddWithValue("@numeroEmbarque", eFacturaConsumo.numeroEmbarque);
                cmd.Parameters.AddWithValue("@numeroContenedor", eFacturaConsumo.numeroContenedor);
                cmd.Parameters.AddWithValue("@numeroReferencia", eFacturaConsumo.numeroReferencia);
                cmd.Parameters.AddWithValue("@pesoBruto", eFacturaConsumo.pesoBruto);
                cmd.Parameters.AddWithValue("@pesoNeto", eFacturaConsumo.pesoNeto);
                cmd.Parameters.AddWithValue("@cat03_idPesoBruto", eFacturaConsumo.cat03_idPesoBruto);
                cmd.Parameters.AddWithValue("@cat03_idPesoNeto", eFacturaConsumo.cat03_idPesoNeto);
                cmd.Parameters.AddWithValue("@cantidadBulto", eFacturaConsumo.cantidadBulto);
                cmd.Parameters.AddWithValue("@cat03_idBulto", eFacturaConsumo.cat03_idBulto);
                cmd.Parameters.AddWithValue("@volumenBulto", eFacturaConsumo.volumenBulto);
                cmd.Parameters.AddWithValue("@cat03_idVolumenBulto", eFacturaConsumo.cat03_idVolumenBulto);
                cmd.Parameters.AddWithValue("@conductor", eFacturaConsumo.conductor);
                cmd.Parameters.AddWithValue("@documentoTransporte", eFacturaConsumo.documentoTransporte);
                cmd.Parameters.AddWithValue("@ficha", eFacturaConsumo.ficha);
                cmd.Parameters.AddWithValue("@placa", eFacturaConsumo.placa);
                cmd.Parameters.AddWithValue("@rutaTransporte", eFacturaConsumo.rutaTransporte);
                cmd.Parameters.AddWithValue("@zonaTransporte", eFacturaConsumo.zonaTransporte);
                cmd.Parameters.AddWithValue("@numeroAlbaran", eFacturaConsumo.numeroAlbaran);
                cmd.Parameters.AddWithValue("@montoGravadoTotal", eFacturaConsumo.montoGravadoTotal);
                cmd.Parameters.AddWithValue("@montoGravadoI1", eFacturaConsumo.montoGravadoI1);
                cmd.Parameters.AddWithValue("@montoGravadoI2", eFacturaConsumo.montoGravadoI2);
                cmd.Parameters.AddWithValue("@montoGravadoI3", eFacturaConsumo.montoGravadoI3);
                cmd.Parameters.AddWithValue("@montoExento", eFacturaConsumo.montoExento);
                cmd.Parameters.AddWithValue("@ITBISt1", eFacturaConsumo.ITBISt1);
                cmd.Parameters.AddWithValue("@ITBISt2", eFacturaConsumo.ITBISt2);
                cmd.Parameters.AddWithValue("@ITBISt3", eFacturaConsumo.ITBISt3);
                cmd.Parameters.AddWithValue("@TotalITBIS", eFacturaConsumo.TotalITBIS);
                cmd.Parameters.AddWithValue("@TotalITBISt1", eFacturaConsumo.TotalITBISt1);
                cmd.Parameters.AddWithValue("@TotalITBISt2", eFacturaConsumo.TotalITBISt2);
                cmd.Parameters.AddWithValue("@TotalITBISt3", eFacturaConsumo.TotalITBISt3);
                cmd.Parameters.AddWithValue("@montoImpuestoAdicional", eFacturaConsumo.montoImpuestoAdicional);
                cmd.Parameters.AddWithValue("@montoTotal", eFacturaConsumo.montoTotal);
                cmd.Parameters.AddWithValue("@montoNoFacturable", eFacturaConsumo.montoNoFacturable);
                cmd.Parameters.AddWithValue("@montoPeriodo", eFacturaConsumo.montoPeriodo);
                cmd.Parameters.AddWithValue("@saldoAnterior", eFacturaConsumo.saldoAnterior);
                cmd.Parameters.AddWithValue("@montoAvancePago", eFacturaConsumo.montoAvancePago);
                cmd.Parameters.AddWithValue("@ValorPagar", eFacturaConsumo.ValorPagar);
                cmd.Parameters.AddWithValue("@TotalMontoITBISRetenido", eFacturaConsumo.TotalMontoITBISRetenido);
                cmd.Parameters.AddWithValue("@TotalMontoRetencionRenta", eFacturaConsumo.TotalMontoRetencionRenta);
                cmd.Parameters.AddWithValue("@TotalMontoITBISPercibido", eFacturaConsumo.TotalMontoITBISPercibido);
                cmd.Parameters.AddWithValue("@TotalMontoPercepcionRenta", eFacturaConsumo.TotalMontoPercepcionRenta);
                cmd.Parameters.AddWithValue("@cat02_id", eFacturaConsumo.cat02_id);
                cmd.Parameters.AddWithValue("@tipoCambio", eFacturaConsumo.tipoCambio);
                cmd.Parameters.AddWithValue("@anulado", eFacturaConsumo.anulado);
                cmd.Parameters.AddWithValue("@created_by", eFacturaConsumo.created_by);
                cmd.Parameters.AddWithValue("@correlativoFinal", eFacturaConsumo.correlativoFinal);
                var modoPago = eFacturaConsumo.FormaPago.Replace("'", "\"");
                cmd.Parameters.AddWithValue("@forma_pago", modoPago);
                cmd.Parameters.AddWithValue("@MontoRecibido", eFacturaConsumo.MontoRecibido);
                cmd.Parameters.AddWithValue("@Vuelto", eFacturaConsumo.Vuelto);

                cmd.Parameters.AddWithValue("@Guid", Guid);
                cmd.Parameters.AddWithValue("@numero", eFacturaConsumo.numero).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    outNumero = (int)cmd.Parameters["@numero"].Value;
                    status = true;
                }
            }
            return status;
        }
        public bool GuardarDescuentoRecargo(SqlConnection cnn, beFacturaConsumoDescuentoRecargo eDescuentoRecargo)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_FacturaConsumoDescuentoRecargo_Guardar", cnn))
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
        public bool GuardarFormaPago(SqlConnection cnn, beFacturaConsumoFormaPago eFormaPago)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_FacturaConsumoFormaPago_Guardar", cnn))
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
        public bool GuardarImpuestoAdicional(SqlConnection cnn, beFacturaConsumoImpuestoAdicional eImpuestoAdicional)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_FacturaConsumoImpuestoAdicional_Guardar", cnn))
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
        public bool GuardarPaginacion(SqlConnection cnn, beFacturaConsumoPaginacion ePaginacion)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_FacturaConsumoPaginacion_Guardar", cnn))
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
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalMontoGravadoI1", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.SubtotalMontoGravadoI1 });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalMontoGravadoI2", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.SubtotalMontoGravadoI2 });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalMontoGravadoI3", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.SubtotalMontoGravadoI3 });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalMontoExento", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.SubtotalMontoExento });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalITBIS", SqlDbType = SqlDbType.Decimal, Precision = 10, Scale = 2, Value = ePaginacion.SubtotalITBIS });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalITBISI1", SqlDbType = SqlDbType.Decimal, Precision = 10, Scale = 2, Value = ePaginacion.SubtotalITBISI1 });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalITBISI2", SqlDbType = SqlDbType.Decimal, Precision = 10, Scale = 2, Value = ePaginacion.SubtotalITBISI2 });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalITBISI3", SqlDbType = SqlDbType.Decimal, Precision = 10, Scale = 2, Value = ePaginacion.SubtotalITBISI3 });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalImpuestoAdicional", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.SubtotalImpuestoAdicional });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalImpuestoSelectivo", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.SubtotalImpuestoSelectivo });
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
