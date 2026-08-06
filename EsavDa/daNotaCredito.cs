using EsavBe;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EsavDa
{
    public class daNotaCredito
    {
        public bool Guardar(SqlConnection cnn, beNotaCredito eNotaCredito, out int outNumero)
        {
            bool seGuardo = false;
            outNumero = 0;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_NotaCredito_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@serie_id", eNotaCredito.serie_id);
                cmd.Parameters.AddWithValue("@version", eNotaCredito.version);
                cmd.Parameters.AddWithValue("@cat01_id", eNotaCredito.cat01_id);
                if (eNotaCredito.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", eNotaCredito.fechaVencSecuencia);
                cmd.Parameters.AddWithValue("@envioDiferido", eNotaCredito.envioDiferido);
                cmd.Parameters.AddWithValue("@cat09_id", eNotaCredito.cat09_id);
                cmd.Parameters.AddWithValue("@cat09_descripcion", eNotaCredito.cat09_descripcion);
                cmd.Parameters.AddWithValue("@motivo", eNotaCredito.motivo);
                cmd.Parameters.AddWithValue("@serie_id_Modifica", eNotaCredito.serie_id_Modifica);
                cmd.Parameters.AddWithValue("@numero_Modifica", eNotaCredito.numero_Modifica);
                cmd.Parameters.AddWithValue("@cat01_id_Modifica", eNotaCredito.cat01_id_Modifica);
                if (eNotaCredito.fechaEmision_Modifica != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision_modifica", eNotaCredito.fechaEmision_Modifica);
                cmd.Parameters.AddWithValue("@cat16_id", eNotaCredito.cat16_id);
                cmd.Parameters.AddWithValue("@cat51_id", eNotaCredito.cat51_id);
                cmd.Parameters.AddWithValue("@cat60_id", eNotaCredito.cat60_id);
                if (eNotaCredito.fechaLimitePago != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaLimitePago", eNotaCredito.fechaLimitePago);
                cmd.Parameters.AddWithValue("@terminoPago", eNotaCredito.terminoPago);
                if (eNotaCredito.fechaDesde != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDesde", eNotaCredito.fechaDesde);
                if (eNotaCredito.fechaHasta != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaHasta", eNotaCredito.fechaHasta);
                cmd.Parameters.AddWithValue("@totalPaginas", eNotaCredito.totalPaginas);
                cmd.Parameters.AddWithValue("@sede_id", eNotaCredito.sede_id);
                cmd.Parameters.AddWithValue("@emisor_id", eNotaCredito.emisor_id);
                cmd.Parameters.AddWithValue("@cat06_idEmisor", eNotaCredito.cat06_idEmisor);
                cmd.Parameters.AddWithValue("@razonSocialEmisor", eNotaCredito.razonSocialEmisor);
                cmd.Parameters.AddWithValue("@nombreComercialEmisor", eNotaCredito.nombreComercialEmisor);
                cmd.Parameters.AddWithValue("@nombreSede", eNotaCredito.nombreSede);
                cmd.Parameters.AddWithValue("@direccionEmisor", eNotaCredito.direccionEmisor);
                cmd.Parameters.AddWithValue("@ubigeoEmisor", eNotaCredito.ubigeoEmisor);
                cmd.Parameters.AddWithValue("@distritoEmisor", eNotaCredito.distritoEmisor);
                cmd.Parameters.AddWithValue("@municipioEmisor", eNotaCredito.municipioEmisor);
                cmd.Parameters.AddWithValue("@provinciaEmisor", eNotaCredito.provinciaEmisor);
                cmd.Parameters.AddWithValue("@telefonoEmisor", eNotaCredito.telefonoEmisor);
                cmd.Parameters.AddWithValue("@emailEmisor", eNotaCredito.emailEmisor);
                cmd.Parameters.AddWithValue("@webSiteEmisor", eNotaCredito.webSiteEmisor);
                cmd.Parameters.AddWithValue("@actividadEconomica", eNotaCredito.actividadEconomica);
                cmd.Parameters.AddWithValue("@codigoVendedor", eNotaCredito.codigoVendedor);
                cmd.Parameters.AddWithValue("@numeroFacturaInterna", eNotaCredito.numeroFacturaInterna);
                cmd.Parameters.AddWithValue("@numeroPedidoInterno", eNotaCredito.numeroPedidoInterno);
                cmd.Parameters.AddWithValue("@zonaVenta", eNotaCredito.zonaVenta);
                cmd.Parameters.AddWithValue("@rutaVenta", eNotaCredito.rutaVenta);
                cmd.Parameters.AddWithValue("@infoAdicionalEmisor", eNotaCredito.infoAdicionalEmisor);
                if (eNotaCredito.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", eNotaCredito.fechaEmision);
                cmd.Parameters.AddWithValue("@idComprador", eNotaCredito.idComprador);
                cmd.Parameters.AddWithValue("@cat06_idComprador", eNotaCredito.cat06_idComprador);
                cmd.Parameters.AddWithValue("@razonSocialComprador", eNotaCredito.razonSocialComprador);
                cmd.Parameters.AddWithValue("@contactoComprador", eNotaCredito.contactoComprador);
                cmd.Parameters.AddWithValue("@emailComprador", eNotaCredito.emailComprador);
                cmd.Parameters.AddWithValue("@direccionComprador", eNotaCredito.direccionComprador);
                cmd.Parameters.AddWithValue("@ubigeoComprador", eNotaCredito.ubigeoComprador);
                cmd.Parameters.AddWithValue("@distritoComprador", eNotaCredito.distritoComprador);
                cmd.Parameters.AddWithValue("@municipioComprador", eNotaCredito.municipioComprador);
                cmd.Parameters.AddWithValue("@provinciaComprador", eNotaCredito.provinciaComprador);
                if (eNotaCredito.fechaEntrega != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEntrega", eNotaCredito.fechaEntrega);
                cmd.Parameters.AddWithValue("@contactoEntrega", eNotaCredito.contactoEntrega);
                cmd.Parameters.AddWithValue("@direccionEntrega", eNotaCredito.direccionEntrega);
                cmd.Parameters.AddWithValue("@telefonoEntrega", eNotaCredito.telefonoEntrega);
                if (eNotaCredito.fechaOrdenCompra != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaOrdenCompra", eNotaCredito.fechaOrdenCompra);
                cmd.Parameters.AddWithValue("@numeroOrdenCompra", eNotaCredito.numeroOrdenCompra);
                cmd.Parameters.AddWithValue("@codigoInternoComprador", eNotaCredito.codigoInternoComprador);
                cmd.Parameters.AddWithValue("@responsablePago", eNotaCredito.responsablePago);
                cmd.Parameters.AddWithValue("@infoAdicionalComprador", eNotaCredito.infoAdicionalComprador);
                if (eNotaCredito.fechaEmbarque != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmbarque", eNotaCredito.fechaEmbarque);
                cmd.Parameters.AddWithValue("@numeroEmbarque", eNotaCredito.numeroEmbarque);
                cmd.Parameters.AddWithValue("@numeroContenedor", eNotaCredito.numeroContenedor);
                cmd.Parameters.AddWithValue("@numeroReferencia", eNotaCredito.numeroReferencia);
                cmd.Parameters.AddWithValue("@pesoBruto", eNotaCredito.pesoBruto);
                cmd.Parameters.AddWithValue("@pesoNeto", eNotaCredito.pesoNeto);
                cmd.Parameters.AddWithValue("@cat03_idPesoBruto", eNotaCredito.cat03_idPesoBruto);
                cmd.Parameters.AddWithValue("@cat03_idPesoNeto", eNotaCredito.cat03_idPesoNeto);
                cmd.Parameters.AddWithValue("@cantidadBulto", eNotaCredito.cantidadBulto);
                cmd.Parameters.AddWithValue("@cat03_idBulto", eNotaCredito.cat03_idBulto);
                cmd.Parameters.AddWithValue("@volumenBulto", eNotaCredito.volumenBulto);
                cmd.Parameters.AddWithValue("@cat03_idVolumenBulto", eNotaCredito.cat03_idVolumenBulto);
                cmd.Parameters.AddWithValue("@conductor", eNotaCredito.conductor);
                cmd.Parameters.AddWithValue("@documentoTransporte", eNotaCredito.documentoTransporte);
                cmd.Parameters.AddWithValue("@ficha", eNotaCredito.ficha);
                cmd.Parameters.AddWithValue("@placa", eNotaCredito.placa);
                cmd.Parameters.AddWithValue("@rutaTransporte", eNotaCredito.rutaTransporte);
                cmd.Parameters.AddWithValue("@zonaTransporte", eNotaCredito.zonaTransporte);
                cmd.Parameters.AddWithValue("@numeroAlbaran", eNotaCredito.numeroAlbaran);
                cmd.Parameters.AddWithValue("@montoGravadoTotal", eNotaCredito.montoGravadoTotal);
                cmd.Parameters.AddWithValue("@montoGravadoI1", eNotaCredito.montoGravadoI1);
                cmd.Parameters.AddWithValue("@montoGravadoI2", eNotaCredito.montoGravadoI2);
                cmd.Parameters.AddWithValue("@montoGravadoI3", eNotaCredito.montoGravadoI3);
                cmd.Parameters.AddWithValue("@montoExento", eNotaCredito.montoExento);
                cmd.Parameters.AddWithValue("@ITBISt1", eNotaCredito.ITBISt1);
                cmd.Parameters.AddWithValue("@ITBISt2", eNotaCredito.ITBISt2);
                cmd.Parameters.AddWithValue("@ITBISt3", eNotaCredito.ITBISt3);
                cmd.Parameters.AddWithValue("@TotalITBIS", eNotaCredito.TotalITBIS);
                cmd.Parameters.AddWithValue("@TotalITBISt1", eNotaCredito.TotalITBISt1);
                cmd.Parameters.AddWithValue("@TotalITBISt2", eNotaCredito.TotalITBISt2);
                cmd.Parameters.AddWithValue("@TotalITBISt3", eNotaCredito.TotalITBISt3);
                cmd.Parameters.AddWithValue("@montoImpuestoAdicional", eNotaCredito.montoImpuestoAdicional);
                cmd.Parameters.AddWithValue("@montoTotal", eNotaCredito.montoTotal);
                cmd.Parameters.AddWithValue("@montoNoFacturable", eNotaCredito.montoNoFacturable);
                cmd.Parameters.AddWithValue("@montoPeriodo", eNotaCredito.montoPeriodo);
                cmd.Parameters.AddWithValue("@saldoAnterior", eNotaCredito.saldoAnterior);
                cmd.Parameters.AddWithValue("@montoAvancePago", eNotaCredito.montoAvancePago);
                cmd.Parameters.AddWithValue("@ValorPagar", eNotaCredito.ValorPagar);
                cmd.Parameters.AddWithValue("@TotalMontoITBISRetenido", eNotaCredito.TotalMontoITBISRetenido);
                cmd.Parameters.AddWithValue("@TotalMontoRetencionRenta", eNotaCredito.TotalMontoRetencionRenta);
                cmd.Parameters.AddWithValue("@TotalMontoITBISPercibido", eNotaCredito.TotalMontoITBISPercibido);
                cmd.Parameters.AddWithValue("@TotalMontoPercepcionRenta", eNotaCredito.TotalMontoPercepcionRenta);
                cmd.Parameters.AddWithValue("@cat02_id", eNotaCredito.cat02_id);
                cmd.Parameters.AddWithValue("@tipoCambio", eNotaCredito.tipoCambio);
                cmd.Parameters.AddWithValue("@anulado", eNotaCredito.anulado);
                cmd.Parameters.AddWithValue("@created_by", eNotaCredito.created_by);
                cmd.Parameters.AddWithValue("@correlativoFinal", eNotaCredito.correlativoFinal);

                cmd.Parameters.AddWithValue("@numero", eNotaCredito.numero).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    outNumero = (int)cmd.Parameters["@numero"].Value;
                    seGuardo = true;
                }

            }
            return seGuardo;
        }
        public bool GuardarImpuestoAdicional(SqlConnection cnn, beNotaCreditoImpuestoAdicional eImpuestoAdicional)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_NotaCreditoImpuestoAdicional_Guardar", cnn))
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
        public bool GuardarDescuentoRecargo(SqlConnection cnn, beNotaCreditoDescuentoRecargo eDescuentoRecargo)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_NotaCreditoDescuentoRecargo_Guardar", cnn))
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
        public bool GuardarPaginacion(SqlConnection cnn, beNotaCreditoPaginacion ePaginacion)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_NotaCreditoPaginacion_Guardar", cnn))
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
