using EsavBe;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EsavDa
{
    public class daFactura
    {
        public bool Save(SqlConnection cnn, beFactura eFactura, out int outNumero)
        {
            bool status = false;
            outNumero = 0;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_Factura_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@serie_id", eFactura.serie_id);
                cmd.Parameters.AddWithValue("@version", eFactura.version);
                cmd.Parameters.AddWithValue("@cat01_id", eFactura.cat01_id);
                if (eFactura.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", eFactura.fechaVencSecuencia);
                cmd.Parameters.AddWithValue("@envioDiferido", eFactura.envioDiferido);
                cmd.Parameters.AddWithValue("@cat16_id", eFactura.cat16_id);
                cmd.Parameters.AddWithValue("@cat51_id", eFactura.cat51_id);
                cmd.Parameters.AddWithValue("@cat60_id", eFactura.cat60_id);
                if (eFactura.fechaLimitePago != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaLimitePago", eFactura.fechaLimitePago);
                cmd.Parameters.AddWithValue("@terminoPago", eFactura.terminoPago);
                cmd.Parameters.AddWithValue("@cat61_id", eFactura.cat61_id);
                cmd.Parameters.AddWithValue("@numeroCuentaPago", eFactura.numeroCuentaPago);
                cmd.Parameters.AddWithValue("@bancoPago", eFactura.bancoPago);
                if (eFactura.fechaDesde != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDesde", eFactura.fechaDesde);
                if (eFactura.fechaHasta != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaHasta", eFactura.fechaHasta);
                cmd.Parameters.AddWithValue("@totalPaginas", eFactura.totalPaginas);
                cmd.Parameters.AddWithValue("@sede_id", eFactura.sede_id);
                cmd.Parameters.AddWithValue("@emisor_id", eFactura.emisor_id);
                cmd.Parameters.AddWithValue("@cat06_idEmisor", eFactura.cat06_idEmisor);
                cmd.Parameters.AddWithValue("@razonSocialEmisor", eFactura.razonSocialEmisor);
                cmd.Parameters.AddWithValue("@nombreComercialEmisor", eFactura.nombreComercialEmisor);
                cmd.Parameters.AddWithValue("@nombreSede", eFactura.nombreSede);
                cmd.Parameters.AddWithValue("@direccionEmisor", eFactura.direccionEmisor);
                cmd.Parameters.AddWithValue("@ubigeoEmisor", eFactura.ubigeoEmisor);
                cmd.Parameters.AddWithValue("@distritoEmisor", eFactura.distritoEmisor);
                cmd.Parameters.AddWithValue("@municipioEmisor", eFactura.municipioEmisor);
                cmd.Parameters.AddWithValue("@provinciaEmisor", eFactura.provinciaEmisor);
                cmd.Parameters.AddWithValue("@telefonoEmisor", eFactura.telefonoEmisor);
                cmd.Parameters.AddWithValue("@emailEmisor", eFactura.emailEmisor);
                cmd.Parameters.AddWithValue("@webSiteEmisor", eFactura.webSiteEmisor);
                cmd.Parameters.AddWithValue("@actividadEconomica", eFactura.actividadEconomica);
                cmd.Parameters.AddWithValue("@codigoVendedor", eFactura.codigoVendedor);
                cmd.Parameters.AddWithValue("@numeroFacturaInterna", eFactura.numeroFacturaInterna);
                cmd.Parameters.AddWithValue("@numeroPedidoInterno", eFactura.numeroPedidoInterno);
                cmd.Parameters.AddWithValue("@zonaVenta", eFactura.zonaVenta);
                cmd.Parameters.AddWithValue("@rutaVenta", eFactura.rutaVenta);
                cmd.Parameters.AddWithValue("@infoAdicionalEmisor", eFactura.infoAdicionalEmisor);
                if (eFactura.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", eFactura.fechaEmision);
                if (eFactura.fechaVencimiento != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencimiento", eFactura.fechaVencimiento);
                cmd.Parameters.AddWithValue("@idComprador", eFactura.idComprador);
                cmd.Parameters.AddWithValue("@cat06_idComprador", eFactura.cat06_idComprador);
                cmd.Parameters.AddWithValue("@razonSocialComprador", eFactura.razonSocialComprador);
                cmd.Parameters.AddWithValue("@contactoComprador", eFactura.contactoComprador);
                cmd.Parameters.AddWithValue("@emailComprador", eFactura.emailComprador);
                cmd.Parameters.AddWithValue("@direccionComprador", eFactura.direccionComprador);
                cmd.Parameters.AddWithValue("@ubigeoComprador", eFactura.ubigeoComprador);
                cmd.Parameters.AddWithValue("@distritoComprador", eFactura.distritoComprador);
                cmd.Parameters.AddWithValue("@municipioComprador", eFactura.municipioComprador);
                cmd.Parameters.AddWithValue("@provinciaComprador", eFactura.provinciaComprador);
                if (eFactura.fechaEntrega != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEntrega", eFactura.fechaEntrega);
                cmd.Parameters.AddWithValue("@contactoEntrega", eFactura.contactoEntrega);
                cmd.Parameters.AddWithValue("@direccionEntrega", eFactura.direccionEntrega);
                cmd.Parameters.AddWithValue("@telefonoEntrega", eFactura.telefonoEntrega);
                if (eFactura.fechaOrdenCompra != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaOrdenCompra", eFactura.fechaOrdenCompra);
                cmd.Parameters.AddWithValue("@numeroOrdenCompra", eFactura.numeroOrdenCompra);
                cmd.Parameters.AddWithValue("@codigoInternoComprador", eFactura.codigoInternoComprador);
                cmd.Parameters.AddWithValue("@responsablePago", eFactura.responsablePago);
                cmd.Parameters.AddWithValue("@infoAdicionalComprador", eFactura.infoAdicionalComprador);
                if (eFactura.fechaEmbarque != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmbarque", eFactura.fechaEmbarque);
                cmd.Parameters.AddWithValue("@numeroEmbarque", eFactura.numeroEmbarque);
                cmd.Parameters.AddWithValue("@numeroContenedor", eFactura.numeroContenedor);
                cmd.Parameters.AddWithValue("@numeroReferencia", eFactura.numeroReferencia);
                cmd.Parameters.AddWithValue("@pesoBruto", eFactura.pesoBruto);
                cmd.Parameters.AddWithValue("@pesoNeto", eFactura.pesoNeto);
                cmd.Parameters.AddWithValue("@cat03_idPesoBruto", eFactura.cat03_idPesoBruto);
                cmd.Parameters.AddWithValue("@cat03_idPesoNeto", eFactura.cat03_idPesoNeto);
                cmd.Parameters.AddWithValue("@cantidadBulto", eFactura.cantidadBulto);
                cmd.Parameters.AddWithValue("@cat03_idBulto", eFactura.cat03_idBulto);
                cmd.Parameters.AddWithValue("@volumenBulto", eFactura.volumenBulto);
                cmd.Parameters.AddWithValue("@cat03_idVolumenBulto", eFactura.cat03_idVolumenBulto);
                cmd.Parameters.AddWithValue("@conductor", eFactura.conductor);
                cmd.Parameters.AddWithValue("@documentoTransporte", eFactura.documentoTransporte);
                cmd.Parameters.AddWithValue("@ficha", eFactura.ficha);
                cmd.Parameters.AddWithValue("@placa", eFactura.placa);
                cmd.Parameters.AddWithValue("@rutaTransporte", eFactura.rutaTransporte);
                cmd.Parameters.AddWithValue("@zonaTransporte", eFactura.zonaTransporte);
                cmd.Parameters.AddWithValue("@numeroAlbaran", eFactura.numeroAlbaran);
                cmd.Parameters.AddWithValue("@montoGravadoTotal", eFactura.montoGravadoTotal);
                cmd.Parameters.AddWithValue("@montoGravadoI1", eFactura.montoGravadoI1);
                cmd.Parameters.AddWithValue("@montoGravadoI2", eFactura.montoGravadoI2);
                cmd.Parameters.AddWithValue("@montoGravadoI3", eFactura.montoGravadoI3);
                cmd.Parameters.AddWithValue("@montoExento", eFactura.montoExento);
                cmd.Parameters.AddWithValue("@ITBISt1", eFactura.ITBISt1);
                cmd.Parameters.AddWithValue("@ITBISt2", eFactura.ITBISt2);
                cmd.Parameters.AddWithValue("@ITBISt3", eFactura.ITBISt3);
                cmd.Parameters.AddWithValue("@TotalITBIS", eFactura.TotalITBIS);
                cmd.Parameters.AddWithValue("@TotalITBISt1", eFactura.TotalITBISt1);
                cmd.Parameters.AddWithValue("@TotalITBISt2", eFactura.TotalITBISt2);
                cmd.Parameters.AddWithValue("@TotalITBISt3", eFactura.TotalITBISt3);
                cmd.Parameters.AddWithValue("@montoImpuestoAdicional", eFactura.montoImpuestoAdicional);
                cmd.Parameters.AddWithValue("@montoTotal", eFactura.montoTotal);
                cmd.Parameters.AddWithValue("@montoNoFacturable", eFactura.montoNoFacturable);
                cmd.Parameters.AddWithValue("@montoPeriodo", eFactura.montoPeriodo);
                cmd.Parameters.AddWithValue("@saldoAnterior", eFactura.saldoAnterior);
                cmd.Parameters.AddWithValue("@montoAvancePago", eFactura.montoAvancePago);
                cmd.Parameters.AddWithValue("@ValorPagar", eFactura.ValorPagar);
                cmd.Parameters.AddWithValue("@TotalMontoITBISRetenido", eFactura.TotalMontoITBISRetenido);
                cmd.Parameters.AddWithValue("@TotalMontoRetencionRenta", eFactura.TotalMontoRetencionRenta);
                cmd.Parameters.AddWithValue("@TotalMontoITBISPercibido", eFactura.TotalMontoITBISPercibido);
                cmd.Parameters.AddWithValue("@TotalMontoPercepcionRenta", eFactura.TotalMontoPercepcionRenta);
                cmd.Parameters.AddWithValue("@cat02_id", eFactura.cat02_id);
                cmd.Parameters.AddWithValue("@tipoCambio", eFactura.tipoCambio);
                cmd.Parameters.AddWithValue("@anulado", eFactura.anulado);
                cmd.Parameters.AddWithValue("@created_by", eFactura.created_by);
                cmd.Parameters.AddWithValue("@correlativoFinal", eFactura.correlativoFinal);
                var modoPago = eFactura.FormaPago.Replace("'", "\"");
                cmd.Parameters.AddWithValue("@forma_pago", modoPago);
                cmd.Parameters.AddWithValue("@MontoRecibido", eFactura.MontoRecibido);
                cmd.Parameters.AddWithValue("@Vuelto", eFactura.Vuelto);

                cmd.Parameters.AddWithValue("@numero", eFactura.numero).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    outNumero = (int)cmd.Parameters["@numero"].Value;
                    status = true;
                }
            }
            return status;
        }
        public bool SaveDescuentoRecargo(SqlConnection cnn, beFacturaDescuentoRecargo eDescuentoRecargo)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_FacturaDescuentoRecargo_Guardar", cnn))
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
        public bool SaveFormaPago(SqlConnection cnn, beFacturaFormaPago eFormaPago)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_FacturaFormaPago_Guardar", cnn))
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
        public bool SaveImpuestoAdicional(SqlConnection cnn, beFacturaImpuestoAdicional eImpuestoAdicional)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_FacturaImpuestoAdicional_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", eImpuestoAdicional.emisor_id);
                cmd.Parameters.AddWithValue("@serie_id", eImpuestoAdicional.serie_id);
                cmd.Parameters.AddWithValue("@numero", eImpuestoAdicional.numero);
                cmd.Parameters.AddWithValue("@cat01_id", eImpuestoAdicional.cat01_id);
                cmd.Parameters.AddWithValue("@cat05_id", eImpuestoAdicional.cat05_id);
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@cat05_tasa", SqlDbType = SqlDbType.Decimal, Precision = 5, Scale = 2, Value = eImpuestoAdicional.cat05_tasa });
                cmd.Parameters.AddWithValue("@monto", eImpuestoAdicional.monto);

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1) status = true;
            }
            return status;
        }
        public bool GuardarPaginacion(SqlConnection cnn, beFacturaPaginacion ePaginacion)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_FacturaPaginacion_Guardar", cnn))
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