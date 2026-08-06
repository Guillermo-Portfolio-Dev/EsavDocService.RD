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
    public class daNotaDebito
    {
        public bool Guardar(SqlConnection cnn, beNotaDebito eNotaDebito, out int outNumero)
        {
            bool seGuardo = false;
            outNumero = 0;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_NotaDebito_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@serie_id", eNotaDebito.serie_id);
                cmd.Parameters.AddWithValue("@version", eNotaDebito.version);
                cmd.Parameters.AddWithValue("@cat01_id", eNotaDebito.cat01_id);
                if (eNotaDebito.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", eNotaDebito.fechaVencSecuencia);
                cmd.Parameters.AddWithValue("@envioDiferido", eNotaDebito.envioDiferido);
                cmd.Parameters.AddWithValue("@cat10_id", eNotaDebito.cat10_id);
                cmd.Parameters.AddWithValue("@cat10_descripcion", eNotaDebito.cat10_descripcion);
                cmd.Parameters.AddWithValue("@motivo", eNotaDebito.motivo);
                cmd.Parameters.AddWithValue("@serie_id_Modifica", eNotaDebito.serie_id_Modifica);
                cmd.Parameters.AddWithValue("@numero_Modifica", eNotaDebito.numero_Modifica);
                cmd.Parameters.AddWithValue("@cat01_id_Modifica", eNotaDebito.cat01_id_Modifica);
                if (eNotaDebito.fechaEmision_Modifica != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision_Modifica", eNotaDebito.fechaEmision_Modifica);
                cmd.Parameters.AddWithValue("@cat16_id", eNotaDebito.cat16_id);
                cmd.Parameters.AddWithValue("@cat51_id", eNotaDebito.cat51_id);
                cmd.Parameters.AddWithValue("@cat60_id", eNotaDebito.cat60_id);
                if (eNotaDebito.fechaLimitePago != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaLimitePago", eNotaDebito.fechaLimitePago);
                cmd.Parameters.AddWithValue("@terminoPago", eNotaDebito.terminoPago);
                if (eNotaDebito.fechaDesde != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDesde", eNotaDebito.fechaDesde);
                if (eNotaDebito.fechaHasta != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaHasta", eNotaDebito.fechaHasta);
                cmd.Parameters.AddWithValue("@totalPaginas", eNotaDebito.totalPaginas);
                cmd.Parameters.AddWithValue("@sede_id", eNotaDebito.sede_id);
                cmd.Parameters.AddWithValue("@emisor_id", eNotaDebito.emisor_id);
                cmd.Parameters.AddWithValue("@cat06_idEmisor", eNotaDebito.cat06_idEmisor);
                cmd.Parameters.AddWithValue("@razonSocialEmisor", eNotaDebito.razonSocialEmisor);
                cmd.Parameters.AddWithValue("@nombreComercialEmisor", eNotaDebito.nombreComercialEmisor);
                cmd.Parameters.AddWithValue("@nombreSede", eNotaDebito.nombreSede);
                cmd.Parameters.AddWithValue("@direccionEmisor", eNotaDebito.direccionEmisor);
                cmd.Parameters.AddWithValue("@ubigeoEmisor", eNotaDebito.ubigeoEmisor);
                cmd.Parameters.AddWithValue("@distritoEmisor", eNotaDebito.distritoEmisor);
                cmd.Parameters.AddWithValue("@municipioEmisor", eNotaDebito.municipioEmisor);
                cmd.Parameters.AddWithValue("@provinciaEmisor", eNotaDebito.provinciaEmisor);
                cmd.Parameters.AddWithValue("@telefonoEmisor", eNotaDebito.telefonoEmisor);
                cmd.Parameters.AddWithValue("@emailEmisor", eNotaDebito.emailEmisor);
                cmd.Parameters.AddWithValue("@webSiteEmisor", eNotaDebito.webSiteEmisor);
                cmd.Parameters.AddWithValue("@actividadEconomica", eNotaDebito.actividadEconomica);
                cmd.Parameters.AddWithValue("@codigoVendedor", eNotaDebito.codigoVendedor);
                cmd.Parameters.AddWithValue("@numeroFacturaInterna", eNotaDebito.numeroFacturaInterna);
                cmd.Parameters.AddWithValue("@numeroPedidoInterno", eNotaDebito.numeroPedidoInterno);
                cmd.Parameters.AddWithValue("@zonaVenta", eNotaDebito.zonaVenta);
                cmd.Parameters.AddWithValue("@rutaVenta", eNotaDebito.rutaVenta);
                cmd.Parameters.AddWithValue("@infoAdicionalEmisor", eNotaDebito.infoAdicionalEmisor);
                if (eNotaDebito.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", eNotaDebito.fechaEmision);
                cmd.Parameters.AddWithValue("@idComprador", eNotaDebito.idComprador);
                cmd.Parameters.AddWithValue("@cat06_idComprador", eNotaDebito.cat06_idComprador);
                cmd.Parameters.AddWithValue("@razonSocialComprador", eNotaDebito.razonSocialComprador);
                cmd.Parameters.AddWithValue("@contactoComprador", eNotaDebito.contactoComprador);
                cmd.Parameters.AddWithValue("@emailComprador", eNotaDebito.emailComprador);
                cmd.Parameters.AddWithValue("@direccionComprador", eNotaDebito.direccionComprador);
                cmd.Parameters.AddWithValue("@ubigeoComprador", eNotaDebito.ubigeoComprador);
                cmd.Parameters.AddWithValue("@distritoComprador", eNotaDebito.distritoComprador);
                cmd.Parameters.AddWithValue("@municipioComprador", eNotaDebito.municipioComprador);
                cmd.Parameters.AddWithValue("@provinciaComprador", eNotaDebito.provinciaComprador);
                if (eNotaDebito.fechaEntrega != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEntrega", eNotaDebito.fechaEntrega);
                cmd.Parameters.AddWithValue("@contactoEntrega", eNotaDebito.contactoEntrega);
                cmd.Parameters.AddWithValue("@direccionEntrega", eNotaDebito.direccionEntrega);
                cmd.Parameters.AddWithValue("@telefonoEntrega", eNotaDebito.telefonoEntrega);
                if (eNotaDebito.fechaOrdenCompra != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaOrdenCompra", eNotaDebito.fechaOrdenCompra);
                cmd.Parameters.AddWithValue("@numeroOrdenCompra", eNotaDebito.numeroOrdenCompra);
                cmd.Parameters.AddWithValue("@codigoInternoComprador", eNotaDebito.codigoInternoComprador);
                cmd.Parameters.AddWithValue("@responsablePago", eNotaDebito.responsablePago);
                cmd.Parameters.AddWithValue("@infoAdicionalComprador", eNotaDebito.infoAdicionalComprador);
                if (eNotaDebito.fechaEmbarque != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmbarque", eNotaDebito.fechaEmbarque);
                cmd.Parameters.AddWithValue("@numeroEmbarque", eNotaDebito.numeroEmbarque);
                cmd.Parameters.AddWithValue("@numeroContenedor", eNotaDebito.numeroContenedor);
                cmd.Parameters.AddWithValue("@numeroReferencia", eNotaDebito.numeroReferencia);
                cmd.Parameters.AddWithValue("@pesoBruto", eNotaDebito.pesoBruto);
                cmd.Parameters.AddWithValue("@pesoNeto", eNotaDebito.pesoNeto);
                cmd.Parameters.AddWithValue("@cat03_idPesoBruto", eNotaDebito.cat03_idPesoBruto);
                cmd.Parameters.AddWithValue("@cat03_idPesoNeto", eNotaDebito.cat03_idPesoNeto);
                cmd.Parameters.AddWithValue("@cantidadBulto", eNotaDebito.cantidadBulto);
                cmd.Parameters.AddWithValue("@cat03_idBulto", eNotaDebito.cat03_idBulto);
                cmd.Parameters.AddWithValue("@volumenBulto", eNotaDebito.volumenBulto);
                cmd.Parameters.AddWithValue("@cat03_idVolumenBulto", eNotaDebito.cat03_idVolumenBulto);
                cmd.Parameters.AddWithValue("@conductor", eNotaDebito.conductor);
                cmd.Parameters.AddWithValue("@documentoTransporte", eNotaDebito.documentoTransporte);
                cmd.Parameters.AddWithValue("@ficha", eNotaDebito.ficha);
                cmd.Parameters.AddWithValue("@placa", eNotaDebito.placa);
                cmd.Parameters.AddWithValue("@rutaTransporte", eNotaDebito.rutaTransporte);
                cmd.Parameters.AddWithValue("@zonaTransporte", eNotaDebito.zonaTransporte);
                cmd.Parameters.AddWithValue("@numeroAlbaran", eNotaDebito.numeroAlbaran);
                cmd.Parameters.AddWithValue("@montoGravadoTotal", eNotaDebito.montoGravadoTotal);
                cmd.Parameters.AddWithValue("@montoGravadoI1", eNotaDebito.montoGravadoI1);
                cmd.Parameters.AddWithValue("@montoGravadoI2", eNotaDebito.montoGravadoI2);
                cmd.Parameters.AddWithValue("@montoGravadoI3", eNotaDebito.montoGravadoI3);
                cmd.Parameters.AddWithValue("@montoExento", eNotaDebito.montoExento);
                cmd.Parameters.AddWithValue("@ITBISt1", eNotaDebito.ITBISt1);
                cmd.Parameters.AddWithValue("@ITBISt2", eNotaDebito.ITBISt2);
                cmd.Parameters.AddWithValue("@ITBISt3", eNotaDebito.ITBISt3);
                cmd.Parameters.AddWithValue("@TotalITBIS", eNotaDebito.TotalITBIS);
                cmd.Parameters.AddWithValue("@TotalITBISt1", eNotaDebito.TotalITBISt1);
                cmd.Parameters.AddWithValue("@TotalITBISt2", eNotaDebito.TotalITBISt2);
                cmd.Parameters.AddWithValue("@TotalITBISt3", eNotaDebito.TotalITBISt3);
                cmd.Parameters.AddWithValue("@montoImpuestoAdicional", eNotaDebito.montoImpuestoAdicional);
                cmd.Parameters.AddWithValue("@montoTotal", eNotaDebito.montoTotal);
                cmd.Parameters.AddWithValue("@montoNoFacturable", eNotaDebito.montoNoFacturable);
                cmd.Parameters.AddWithValue("@montoPeriodo", eNotaDebito.montoPeriodo);
                cmd.Parameters.AddWithValue("@saldoAnterior", eNotaDebito.saldoAnterior);
                cmd.Parameters.AddWithValue("@montoAvancePago", eNotaDebito.montoAvancePago);
                cmd.Parameters.AddWithValue("@ValorPagar", eNotaDebito.ValorPagar);
                cmd.Parameters.AddWithValue("@TotalMontoITBISRetenido", eNotaDebito.TotalMontoITBISRetenido);
                cmd.Parameters.AddWithValue("@TotalMontoRetencionRenta", eNotaDebito.TotalMontoRetencionRenta);
                cmd.Parameters.AddWithValue("@TotalMontoITBISPercibido", eNotaDebito.TotalMontoITBISPercibido);
                cmd.Parameters.AddWithValue("@TotalMontoPercepcionRenta", eNotaDebito.TotalMontoPercepcionRenta);
                cmd.Parameters.AddWithValue("@cat02_id", eNotaDebito.cat02_id);
                cmd.Parameters.AddWithValue("@tipoCambio", eNotaDebito.tipoCambio);
                cmd.Parameters.AddWithValue("@anulado", eNotaDebito.anulado);
                cmd.Parameters.AddWithValue("@created_by", eNotaDebito.created_by);
                cmd.Parameters.AddWithValue("@correlativoFinal", eNotaDebito.correlativoFinal);

                cmd.Parameters.AddWithValue("@numero", eNotaDebito.numero).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    outNumero = (int)cmd.Parameters["@numero"].Value;
                    seGuardo = true;
                }

            }
            return seGuardo;
        }
        public bool GuardarImpuestoAdicional(SqlConnection cnn, beNotaDebitoImpuestoAdicional eImpuestoAdicional)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_NotaDebitoImpuestoAdicional_Guardar", cnn))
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
        public bool GuardarFormaPago(SqlConnection cnn, beNotaDebitoFormaPago eFormaPago)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_NotaDebitoFormaPago_Guardar", cnn))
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
        public bool GuardarDescuentoRecargo(SqlConnection cnn, beNotaDebitoDescuentoRecargo eDescuentoRecargo)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_NotaDebitoDescuentoRecargo_Guardar", cnn))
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
        public bool GuardarPaginacion(SqlConnection cnn, beNotaDebitoPaginacion ePaginacion)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_NotaDebitoPaginacion_Guardar", cnn))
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
