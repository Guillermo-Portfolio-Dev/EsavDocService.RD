using EsavBe;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EsavDa
{
    public class daCompras
    {
        public bool Guardar(SqlConnection cnn, beCompras eCompras, out int outNumero)
        {
            bool status = false;
            outNumero = 0;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_Compras_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@serie_id", eCompras.serie_id);
                cmd.Parameters.AddWithValue("@version", eCompras.version);
                cmd.Parameters.AddWithValue("@cat01_id", eCompras.cat01_id);
                if (eCompras.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", eCompras.fechaVencSecuencia);
                cmd.Parameters.AddWithValue("@cat16_id", eCompras.cat16_id);
                cmd.Parameters.AddWithValue("@cat60_id", eCompras.cat60_id);
                if (eCompras.fechaLimitePago != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaLimitePago", eCompras.fechaLimitePago);
                cmd.Parameters.AddWithValue("@terminoPago", eCompras.terminoPago);
                cmd.Parameters.AddWithValue("@cat61_id", eCompras.cat61_id);
                cmd.Parameters.AddWithValue("@numeroCuentaPago", eCompras.numeroCuentaPago);
                cmd.Parameters.AddWithValue("@bancoPago", eCompras.bancoPago);
                cmd.Parameters.AddWithValue("@totalPaginas", eCompras.totalPaginas);
                cmd.Parameters.AddWithValue("@sede_id", eCompras.sede_id);
                cmd.Parameters.AddWithValue("@emisor_id", eCompras.emisor_id);
                cmd.Parameters.AddWithValue("@cat06_idEmisor", eCompras.cat06_idEmisor);
                cmd.Parameters.AddWithValue("@razonSocialEmisor", eCompras.razonSocialEmisor);
                cmd.Parameters.AddWithValue("@nombreComercialEmisor", eCompras.nombreComercialEmisor);
                cmd.Parameters.AddWithValue("@nombreSede", eCompras.nombreSede);
                cmd.Parameters.AddWithValue("@direccionEmisor", eCompras.direccionEmisor);
                cmd.Parameters.AddWithValue("@ubigeoEmisor", eCompras.ubigeoEmisor);
                cmd.Parameters.AddWithValue("@distritoEmisor", eCompras.distritoEmisor);
                cmd.Parameters.AddWithValue("@municipioEmisor", eCompras.municipioEmisor);
                cmd.Parameters.AddWithValue("@provinciaEmisor", eCompras.provinciaEmisor);
                cmd.Parameters.AddWithValue("@telefonoEmisor", eCompras.telefonoEmisor);
                cmd.Parameters.AddWithValue("@emailEmisor", eCompras.emailEmisor);
                cmd.Parameters.AddWithValue("@webSiteEmisor", eCompras.webSiteEmisor);
                cmd.Parameters.AddWithValue("@actividadEconomica", eCompras.actividadEconomica);
                cmd.Parameters.AddWithValue("@numeroComprasInterna", eCompras.numeroComprasInterna);
                cmd.Parameters.AddWithValue("@numeroPedidoInterno", eCompras.numeroPedidoInterno);
                cmd.Parameters.AddWithValue("@infoAdicionalEmisor", eCompras.infoAdicionalEmisor);
                if (eCompras.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", eCompras.fechaEmision);
                if (eCompras.fechaVencimiento != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencimiento", eCompras.fechaVencimiento);
                cmd.Parameters.AddWithValue("@idProveedor", eCompras.idProveedor);
                cmd.Parameters.AddWithValue("@cat06_idProveedor", eCompras.cat06_idProveedor);
                cmd.Parameters.AddWithValue("@razonSocialProveedor", eCompras.razonSocialProveedor);
                cmd.Parameters.AddWithValue("@contactoProveedor", eCompras.contactoProveedor);
                cmd.Parameters.AddWithValue("@emailProveedor", eCompras.emailProveedor);
                cmd.Parameters.AddWithValue("@direccionProveedor", eCompras.direccionProveedor);
                cmd.Parameters.AddWithValue("@ubigeoProveedor", eCompras.ubigeoProveedor);
                cmd.Parameters.AddWithValue("@distritoProveedor", eCompras.distritoProveedor);
                cmd.Parameters.AddWithValue("@municipioProveedor", eCompras.municipioProveedor);
                cmd.Parameters.AddWithValue("@provinciaProveedor", eCompras.provinciaProveedor);
                cmd.Parameters.AddWithValue("@codigoInternoProveedor", eCompras.codigoInternoProveedor);
                cmd.Parameters.AddWithValue("@responsablePago", eCompras.responsablePago);
                cmd.Parameters.AddWithValue("@infoAdicionalProveedor", eCompras.infoAdicionalProveedor);
                cmd.Parameters.AddWithValue("@montoGravadoTotal", eCompras.montoGravadoTotal);
                cmd.Parameters.AddWithValue("@montoGravadoI1", eCompras.montoGravadoI1);
                cmd.Parameters.AddWithValue("@montoGravadoI2", eCompras.montoGravadoI2);
                cmd.Parameters.AddWithValue("@montoGravadoI3", eCompras.montoGravadoI3);
                cmd.Parameters.AddWithValue("@montoExento", eCompras.montoExento);
                cmd.Parameters.AddWithValue("@ITBISt1", eCompras.ITBISt1);
                cmd.Parameters.AddWithValue("@ITBISt2", eCompras.ITBISt2);
                cmd.Parameters.AddWithValue("@ITBISt3", eCompras.ITBISt3);
                cmd.Parameters.AddWithValue("@TotalITBIS", eCompras.TotalITBIS);
                cmd.Parameters.AddWithValue("@TotalITBISt1", eCompras.TotalITBISt1);
                cmd.Parameters.AddWithValue("@TotalITBISt2", eCompras.TotalITBISt2);
                cmd.Parameters.AddWithValue("@TotalITBISt3", eCompras.TotalITBISt3);
                cmd.Parameters.AddWithValue("@montoTotal", eCompras.montoTotal);
                cmd.Parameters.AddWithValue("@montoPeriodo", eCompras.montoPeriodo);
                cmd.Parameters.AddWithValue("@saldoAnterior", eCompras.saldoAnterior);
                cmd.Parameters.AddWithValue("@montoAvancePago", eCompras.montoAvancePago);
                cmd.Parameters.AddWithValue("@ValorPagar", eCompras.ValorPagar);
                cmd.Parameters.AddWithValue("@TotalMontoITBISRetenido", eCompras.TotalMontoITBISRetenido);
                cmd.Parameters.AddWithValue("@TotalMontoRetencionRenta", eCompras.TotalMontoRetencionRenta);
                cmd.Parameters.AddWithValue("@TotalMontoITBISPercibido", eCompras.TotalMontoITBISPercibido);
                cmd.Parameters.AddWithValue("@TotalMontoPercepcionRenta", eCompras.TotalMontoPercepcionRenta);
                cmd.Parameters.AddWithValue("@cat02_id", eCompras.cat02_id);
                cmd.Parameters.AddWithValue("@tipoCambio", eCompras.tipoCambio);
                cmd.Parameters.AddWithValue("@anulado", eCompras.anulado);
                cmd.Parameters.AddWithValue("@created_by", eCompras.created_by);
                cmd.Parameters.AddWithValue("@MontoRecibido", eCompras.MontoRecibido);
                cmd.Parameters.AddWithValue("@Vuelto", eCompras.Vuelto);
                cmd.Parameters.AddWithValue("@correlativoFinal", eCompras.correlativoFinal);

                cmd.Parameters.AddWithValue("@numero", eCompras.numero).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    outNumero = (int)cmd.Parameters["@numero"].Value;
                    status = true;
                }
            }
            return status;
        }
        public bool GuardarDescuentoRecargo(SqlConnection cnn, beComprasDescuentoRecargo eDescuentoRecargo)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_ComprasDescuentoRecargo_Guardar", cnn))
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
        public bool GuardarFormaPago(SqlConnection cnn, beComprasFormaPago eFormaPago)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_ComprasFormaPago_Guardar", cnn))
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
        public bool GuardarPaginacion(SqlConnection cnn, beComprasPaginacion ePaginacion)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_ComprasPaginacion_Guardar", cnn))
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
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@MontoSubtotal", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.MontoSubtotal });
                cmd.Parameters.AddWithValue("@created_by", ePaginacion.created_by);

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1) status = true;
            }
            return status;
        }
    }
}
