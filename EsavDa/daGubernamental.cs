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
    public class daGubernamental
    {
        public bool Guardar(SqlConnection cnn, beGubernamental eGubernamental, out int outNumero)
        {
            bool status = false;
            outNumero = 0;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_Gubernamental_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@serie_id", eGubernamental.serie_id);
                cmd.Parameters.AddWithValue("@version", eGubernamental.version);
                cmd.Parameters.AddWithValue("@cat01_id", eGubernamental.cat01_id);
                if (eGubernamental.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", eGubernamental.fechaVencSecuencia);
                cmd.Parameters.AddWithValue("@envioDiferido", eGubernamental.envioDiferido);
                cmd.Parameters.AddWithValue("@cat16_id", eGubernamental.cat16_id);
                cmd.Parameters.AddWithValue("@cat51_id", eGubernamental.cat51_id);
                cmd.Parameters.AddWithValue("@cat60_id", eGubernamental.cat60_id);
                if (eGubernamental.fechaLimitePago != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaLimitePago", eGubernamental.fechaLimitePago);
                cmd.Parameters.AddWithValue("@terminoPago", eGubernamental.terminoPago);
                cmd.Parameters.AddWithValue("@cat61_id", eGubernamental.cat61_id);
                cmd.Parameters.AddWithValue("@numeroCuentaPago", eGubernamental.numeroCuentaPago);
                cmd.Parameters.AddWithValue("@bancoPago", eGubernamental.bancoPago);
                if (eGubernamental.fechaDesde != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDesde", eGubernamental.fechaDesde);
                if (eGubernamental.fechaHasta != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaHasta", eGubernamental.fechaHasta);
                cmd.Parameters.AddWithValue("@totalPaginas", eGubernamental.totalPaginas);
                cmd.Parameters.AddWithValue("@sede_id", eGubernamental.sede_id);
                cmd.Parameters.AddWithValue("@emisor_id", eGubernamental.emisor_id);
                cmd.Parameters.AddWithValue("@cat06_idEmisor", eGubernamental.cat06_idEmisor);
                cmd.Parameters.AddWithValue("@razonSocialEmisor", eGubernamental.razonSocialEmisor);
                cmd.Parameters.AddWithValue("@nombreComercialEmisor", eGubernamental.nombreComercialEmisor);
                cmd.Parameters.AddWithValue("@nombreSede", eGubernamental.nombreSede);
                cmd.Parameters.AddWithValue("@direccionEmisor", eGubernamental.direccionEmisor);
                cmd.Parameters.AddWithValue("@ubigeoEmisor", eGubernamental.ubigeoEmisor);
                cmd.Parameters.AddWithValue("@distritoEmisor", eGubernamental.distritoEmisor);
                cmd.Parameters.AddWithValue("@municipioEmisor", eGubernamental.municipioEmisor);
                cmd.Parameters.AddWithValue("@provinciaEmisor", eGubernamental.provinciaEmisor);
                cmd.Parameters.AddWithValue("@telefonoEmisor", eGubernamental.telefonoEmisor);
                cmd.Parameters.AddWithValue("@emailEmisor", eGubernamental.emailEmisor);
                cmd.Parameters.AddWithValue("@webSiteEmisor", eGubernamental.webSiteEmisor);
                cmd.Parameters.AddWithValue("@actividadEconomica", eGubernamental.actividadEconomica);
                cmd.Parameters.AddWithValue("@codigoVendedor", eGubernamental.codigoVendedor);
                cmd.Parameters.AddWithValue("@numeroFacturaInterna", eGubernamental.numeroFacturaInterna);
                cmd.Parameters.AddWithValue("@numeroPedidoInterno", eGubernamental.numeroPedidoInterno);
                cmd.Parameters.AddWithValue("@zonaVenta", eGubernamental.zonaVenta);
                cmd.Parameters.AddWithValue("@rutaVenta", eGubernamental.rutaVenta);
                cmd.Parameters.AddWithValue("@infoAdicionalEmisor", eGubernamental.infoAdicionalEmisor);
                if (eGubernamental.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", eGubernamental.fechaEmision);
                if (eGubernamental.fechaVencimiento != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencimiento", eGubernamental.fechaVencimiento);
                cmd.Parameters.AddWithValue("@idComprador", eGubernamental.idComprador);
                cmd.Parameters.AddWithValue("@cat06_idComprador", eGubernamental.cat06_idComprador);
                cmd.Parameters.AddWithValue("@razonSocialComprador", eGubernamental.razonSocialComprador);
                cmd.Parameters.AddWithValue("@contactoComprador", eGubernamental.contactoComprador);
                cmd.Parameters.AddWithValue("@emailComprador", eGubernamental.emailComprador);
                cmd.Parameters.AddWithValue("@direccionComprador", eGubernamental.direccionComprador);
                cmd.Parameters.AddWithValue("@ubigeoComprador", eGubernamental.ubigeoComprador);
                cmd.Parameters.AddWithValue("@distritoComprador", eGubernamental.distritoComprador);
                cmd.Parameters.AddWithValue("@municipioComprador", eGubernamental.municipioComprador);
                cmd.Parameters.AddWithValue("@provinciaComprador", eGubernamental.provinciaComprador);
                if (eGubernamental.fechaEntrega != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEntrega", eGubernamental.fechaEntrega);
                cmd.Parameters.AddWithValue("@contactoEntrega", eGubernamental.contactoEntrega);
                cmd.Parameters.AddWithValue("@direccionEntrega", eGubernamental.direccionEntrega);
                cmd.Parameters.AddWithValue("@telefonoEntrega", eGubernamental.telefonoEntrega);
                if (eGubernamental.fechaOrdenCompra != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaOrdenCompra", eGubernamental.fechaOrdenCompra);
                cmd.Parameters.AddWithValue("@numeroOrdenCompra", eGubernamental.numeroOrdenCompra);
                cmd.Parameters.AddWithValue("@codigoInternoComprador", eGubernamental.codigoInternoComprador);
                cmd.Parameters.AddWithValue("@responsablePago", eGubernamental.responsablePago);
                cmd.Parameters.AddWithValue("@infoAdicionalComprador", eGubernamental.infoAdicionalComprador);
                if (eGubernamental.fechaEmbarque != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmbarque", eGubernamental.fechaEmbarque);
                cmd.Parameters.AddWithValue("@numeroEmbarque", eGubernamental.numeroEmbarque);
                cmd.Parameters.AddWithValue("@numeroContenedor", eGubernamental.numeroContenedor);
                cmd.Parameters.AddWithValue("@numeroReferencia", eGubernamental.numeroReferencia);
                cmd.Parameters.AddWithValue("@pesoBruto", eGubernamental.pesoBruto);
                cmd.Parameters.AddWithValue("@pesoNeto", eGubernamental.pesoNeto);
                cmd.Parameters.AddWithValue("@cat03_idPesoBruto", eGubernamental.cat03_idPesoBruto);
                cmd.Parameters.AddWithValue("@cat03_idPesoNeto", eGubernamental.cat03_idPesoNeto);
                cmd.Parameters.AddWithValue("@cantidadBulto", eGubernamental.cantidadBulto);
                cmd.Parameters.AddWithValue("@cat03_idBulto", eGubernamental.cat03_idBulto);
                cmd.Parameters.AddWithValue("@volumenBulto", eGubernamental.volumenBulto);
                cmd.Parameters.AddWithValue("@cat03_idVolumenBulto", eGubernamental.cat03_idVolumenBulto);
                cmd.Parameters.AddWithValue("@conductor", eGubernamental.conductor);
                cmd.Parameters.AddWithValue("@documentoTransporte", eGubernamental.documentoTransporte);
                cmd.Parameters.AddWithValue("@ficha", eGubernamental.ficha);
                cmd.Parameters.AddWithValue("@placa", eGubernamental.placa);
                cmd.Parameters.AddWithValue("@rutaTransporte", eGubernamental.rutaTransporte);
                cmd.Parameters.AddWithValue("@zonaTransporte", eGubernamental.zonaTransporte);
                cmd.Parameters.AddWithValue("@numeroAlbaran", eGubernamental.numeroAlbaran);
                cmd.Parameters.AddWithValue("@montoGravadoTotal", eGubernamental.montoGravadoTotal);
                cmd.Parameters.AddWithValue("@montoGravadoI1", eGubernamental.montoGravadoI1);
                cmd.Parameters.AddWithValue("@montoGravadoI2", eGubernamental.montoGravadoI2);
                cmd.Parameters.AddWithValue("@montoGravadoI3", eGubernamental.montoGravadoI3);
                cmd.Parameters.AddWithValue("@montoExento", eGubernamental.montoExento);
                cmd.Parameters.AddWithValue("@ITBISt1", eGubernamental.ITBISt1);
                cmd.Parameters.AddWithValue("@ITBISt2", eGubernamental.ITBISt2);
                cmd.Parameters.AddWithValue("@ITBISt3", eGubernamental.ITBISt3);
                cmd.Parameters.AddWithValue("@TotalITBIS", eGubernamental.TotalITBIS);
                cmd.Parameters.AddWithValue("@TotalITBISt1", eGubernamental.TotalITBISt1);
                cmd.Parameters.AddWithValue("@TotalITBISt2", eGubernamental.TotalITBISt2);
                cmd.Parameters.AddWithValue("@TotalITBISt3", eGubernamental.TotalITBISt3);
                cmd.Parameters.AddWithValue("@montoImpuestoAdicional", eGubernamental.montoImpuestoAdicional);
                cmd.Parameters.AddWithValue("@montoTotal", eGubernamental.montoTotal);
                cmd.Parameters.AddWithValue("@montoNoFacturable", eGubernamental.montoNoFacturable);
                cmd.Parameters.AddWithValue("@montoPeriodo", eGubernamental.montoPeriodo);
                cmd.Parameters.AddWithValue("@saldoAnterior", eGubernamental.saldoAnterior);
                cmd.Parameters.AddWithValue("@montoAvancePago", eGubernamental.montoAvancePago);
                cmd.Parameters.AddWithValue("@ValorPagar", eGubernamental.ValorPagar);
                cmd.Parameters.AddWithValue("@cat02_id", eGubernamental.cat02_id);
                cmd.Parameters.AddWithValue("@tipoCambio", eGubernamental.tipoCambio);
                cmd.Parameters.AddWithValue("@anulado", eGubernamental.anulado);
                cmd.Parameters.AddWithValue("@created_by", eGubernamental.created_by);
                cmd.Parameters.AddWithValue("@correlativoFinal", eGubernamental.correlativoFinal);
                var modoPago = eGubernamental.FormaPago.Replace("'", "\"");
                cmd.Parameters.AddWithValue("@forma_pago", modoPago);
                cmd.Parameters.AddWithValue("@MontoRecibido", eGubernamental.MontoRecibido);
                cmd.Parameters.AddWithValue("@Vuelto", eGubernamental.Vuelto);

                cmd.Parameters.AddWithValue("@numero", eGubernamental.numero).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    outNumero = (int)cmd.Parameters["@numero"].Value;
                    status = true;
                }
            }
            return status;
        }
        public bool GuardarDescuentoRecargo(SqlConnection cnn, beGubernamentalDescuentoRecargo eDescuentoRecargo)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_GubernamentalDescuentoRecargo_Guardar", cnn))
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
        public bool GuardarFormaPago(SqlConnection cnn, beGubernamentalFormaPago eFormaPago)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_GubernamentalFormaPago_Guardar", cnn))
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
        public bool GuardarImpuestoAdicional(SqlConnection cnn, beGubernamentalImpuestoAdicional eImpuestoAdicional)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_GubernamentalImpuestoAdicional_Guardar", cnn))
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
        public bool GuardarPaginacion(SqlConnection cnn, beGubernamentalPaginacion ePaginacion)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_GubernamentalPaginacion_Guardar", cnn))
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
