using EsavBe;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EsavDa
{
    public class daDocumentoCobranza
    {
        public bool Guardar(SqlConnection cnn, beDocumentoCobranza eDocumentoCobranza, out int numero)
        {
            bool status = false;
            numero = 0;
            using (SqlCommand cmd = new SqlCommand("spTransaccion_DocumentoCobranza_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@serie_id", eDocumentoCobranza.serie_id);
                cmd.Parameters.AddWithValue("@version", eDocumentoCobranza.version);
                cmd.Parameters.AddWithValue("@cat01_id", eDocumentoCobranza.cat01_id);
                if (eDocumentoCobranza.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", eDocumentoCobranza.fechaVencSecuencia);
                cmd.Parameters.AddWithValue("@envioDiferido", eDocumentoCobranza.envioDiferido);
                cmd.Parameters.AddWithValue("@cat16_id", eDocumentoCobranza.cat16_id);
                cmd.Parameters.AddWithValue("@cat51_id", eDocumentoCobranza.cat51_id);
                cmd.Parameters.AddWithValue("@cat60_id", eDocumentoCobranza.cat60_id);
                if (eDocumentoCobranza.fechaLimitePago != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaLimitePago", eDocumentoCobranza.fechaLimitePago);
                cmd.Parameters.AddWithValue("@terminoPago", eDocumentoCobranza.terminoPago);
                cmd.Parameters.AddWithValue("@cat61_id", eDocumentoCobranza.cat61_id);
                cmd.Parameters.AddWithValue("@numeroCuentaPago", eDocumentoCobranza.numeroCuentaPago);
                cmd.Parameters.AddWithValue("@bancoPago", eDocumentoCobranza.bancoPago);
                if (eDocumentoCobranza.fechaDesde != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDesde", eDocumentoCobranza.fechaDesde);
                if (eDocumentoCobranza.fechaHasta != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaHasta", eDocumentoCobranza.fechaHasta);
                cmd.Parameters.AddWithValue("@totalPaginas", eDocumentoCobranza.totalPaginas);
                cmd.Parameters.AddWithValue("@sede_id", eDocumentoCobranza.sede_id);
                cmd.Parameters.AddWithValue("@emisor_id", eDocumentoCobranza.emisor_id);
                cmd.Parameters.AddWithValue("@cat06_idEmisor", eDocumentoCobranza.cat06_idEmisor);
                cmd.Parameters.AddWithValue("@razonSocialEmisor", eDocumentoCobranza.razonSocialEmisor);
                cmd.Parameters.AddWithValue("@nombreComercialEmisor", eDocumentoCobranza.nombreComercialEmisor);
                cmd.Parameters.AddWithValue("@nombreSede", eDocumentoCobranza.nombreSede);
                cmd.Parameters.AddWithValue("@direccionEmisor", eDocumentoCobranza.direccionEmisor);
                cmd.Parameters.AddWithValue("@ubigeoEmisor", eDocumentoCobranza.ubigeoEmisor);
                cmd.Parameters.AddWithValue("@distritoEmisor", eDocumentoCobranza.distritoEmisor);
                cmd.Parameters.AddWithValue("@municipioEmisor", eDocumentoCobranza.municipioEmisor);
                cmd.Parameters.AddWithValue("@provinciaEmisor", eDocumentoCobranza.provinciaEmisor);
                cmd.Parameters.AddWithValue("@telefonoEmisor", eDocumentoCobranza.telefonoEmisor);
                cmd.Parameters.AddWithValue("@emailEmisor", eDocumentoCobranza.emailEmisor);
                cmd.Parameters.AddWithValue("@webSiteEmisor", eDocumentoCobranza.webSiteEmisor);
                cmd.Parameters.AddWithValue("@actividadEconomica", eDocumentoCobranza.actividadEconomica);
                cmd.Parameters.AddWithValue("@codigoVendedor", eDocumentoCobranza.codigoVendedor);
                cmd.Parameters.AddWithValue("@numeroFacturaInterna", eDocumentoCobranza.numeroFacturaInterna);
                cmd.Parameters.AddWithValue("@numeroPedidoInterno", eDocumentoCobranza.numeroPedidoInterno);
                cmd.Parameters.AddWithValue("@zonaVenta", eDocumentoCobranza.zonaVenta);
                cmd.Parameters.AddWithValue("@rutaVenta", eDocumentoCobranza.rutaVenta);
                cmd.Parameters.AddWithValue("@infoAdicionalEmisor", eDocumentoCobranza.infoAdicionalEmisor);
                if (eDocumentoCobranza.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", eDocumentoCobranza.fechaEmision);
                cmd.Parameters.AddWithValue("@idComprador", eDocumentoCobranza.idComprador);
                cmd.Parameters.AddWithValue("@cat06_idComprador", eDocumentoCobranza.cat06_idComprador);
                cmd.Parameters.AddWithValue("@razonSocialComprador", eDocumentoCobranza.razonSocialComprador);
                cmd.Parameters.AddWithValue("@contactoComprador", eDocumentoCobranza.contactoComprador);
                cmd.Parameters.AddWithValue("@emailComprador", eDocumentoCobranza.emailComprador);
                cmd.Parameters.AddWithValue("@direccionComprador", eDocumentoCobranza.direccionComprador);
                cmd.Parameters.AddWithValue("@ubigeoComprador", eDocumentoCobranza.ubigeoComprador);
                cmd.Parameters.AddWithValue("@distritoComprador", eDocumentoCobranza.distritoComprador);
                cmd.Parameters.AddWithValue("@municipioComprador", eDocumentoCobranza.municipioComprador);
                cmd.Parameters.AddWithValue("@provinciaComprador", eDocumentoCobranza.provinciaComprador);
                if (eDocumentoCobranza.fechaEntrega != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEntrega", eDocumentoCobranza.fechaEntrega);
                cmd.Parameters.AddWithValue("@contactoEntrega", eDocumentoCobranza.contactoEntrega);
                cmd.Parameters.AddWithValue("@direccionEntrega", eDocumentoCobranza.direccionEntrega);
                cmd.Parameters.AddWithValue("@telefonoEntrega", eDocumentoCobranza.telefonoEntrega);
                if (eDocumentoCobranza.fechaOrdenCompra != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaOrdenCompra", eDocumentoCobranza.fechaOrdenCompra);
                cmd.Parameters.AddWithValue("@numeroOrdenCompra", eDocumentoCobranza.numeroOrdenCompra);
                cmd.Parameters.AddWithValue("@codigoInternoComprador", eDocumentoCobranza.codigoInternoComprador);
                cmd.Parameters.AddWithValue("@responsablePago", eDocumentoCobranza.responsablePago);
                cmd.Parameters.AddWithValue("@infoAdicionalComprador", eDocumentoCobranza.infoAdicionalComprador);
                if (eDocumentoCobranza.fechaEmbarque != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmbarque", eDocumentoCobranza.fechaEmbarque);
                cmd.Parameters.AddWithValue("@numeroEmbarque", eDocumentoCobranza.numeroEmbarque);
                cmd.Parameters.AddWithValue("@numeroContenedor", eDocumentoCobranza.numeroContenedor);
                cmd.Parameters.AddWithValue("@numeroReferencia", eDocumentoCobranza.numeroReferencia);
                cmd.Parameters.AddWithValue("@pesoBruto", eDocumentoCobranza.pesoBruto);
                cmd.Parameters.AddWithValue("@pesoNeto", eDocumentoCobranza.pesoNeto);
                cmd.Parameters.AddWithValue("@cat03_idPesoBruto", eDocumentoCobranza.cat03_idPesoBruto);
                cmd.Parameters.AddWithValue("@cat03_idPesoNeto", eDocumentoCobranza.cat03_idPesoNeto);
                cmd.Parameters.AddWithValue("@cantidadBulto", eDocumentoCobranza.cantidadBulto);
                cmd.Parameters.AddWithValue("@cat03_idBulto", eDocumentoCobranza.cat03_idBulto);
                cmd.Parameters.AddWithValue("@volumenBulto", eDocumentoCobranza.volumenBulto);
                cmd.Parameters.AddWithValue("@cat03_idVolumenBulto", eDocumentoCobranza.cat03_idVolumenBulto);
                cmd.Parameters.AddWithValue("@conductor", eDocumentoCobranza.conductor);
                cmd.Parameters.AddWithValue("@documentoTransporte", eDocumentoCobranza.documentoTransporte);
                cmd.Parameters.AddWithValue("@ficha", eDocumentoCobranza.ficha);
                cmd.Parameters.AddWithValue("@placa", eDocumentoCobranza.placa);
                cmd.Parameters.AddWithValue("@rutaTransporte", eDocumentoCobranza.rutaTransporte);
                cmd.Parameters.AddWithValue("@zonaTransporte", eDocumentoCobranza.zonaTransporte);
                cmd.Parameters.AddWithValue("@numeroAlbaran", eDocumentoCobranza.numeroAlbaran);
                cmd.Parameters.AddWithValue("@montoGravadoTotal", eDocumentoCobranza.montoGravadoTotal);
                cmd.Parameters.AddWithValue("@montoGravadoI1", eDocumentoCobranza.montoGravadoI1);
                cmd.Parameters.AddWithValue("@montoGravadoI2", eDocumentoCobranza.montoGravadoI2);
                cmd.Parameters.AddWithValue("@montoGravadoI3", eDocumentoCobranza.montoGravadoI3);
                cmd.Parameters.AddWithValue("@montoExento", eDocumentoCobranza.montoExento);
                cmd.Parameters.AddWithValue("@ITBISt1", eDocumentoCobranza.ITBISt1);
                cmd.Parameters.AddWithValue("@ITBISt2", eDocumentoCobranza.ITBISt2);
                cmd.Parameters.AddWithValue("@ITBISt3", eDocumentoCobranza.ITBISt3);
                cmd.Parameters.AddWithValue("@TotalITBIS", eDocumentoCobranza.TotalITBIS);
                cmd.Parameters.AddWithValue("@TotalITBISt1", eDocumentoCobranza.TotalITBISt1);
                cmd.Parameters.AddWithValue("@TotalITBISt2", eDocumentoCobranza.TotalITBISt2);
                cmd.Parameters.AddWithValue("@TotalITBISt3", eDocumentoCobranza.TotalITBISt3);
                cmd.Parameters.AddWithValue("@montoImpuestoAdicional", eDocumentoCobranza.montoImpuestoAdicional);
                cmd.Parameters.AddWithValue("@montoTotal", eDocumentoCobranza.montoTotal);
                cmd.Parameters.AddWithValue("@montoNoFacturable", eDocumentoCobranza.montoNoFacturable);
                cmd.Parameters.AddWithValue("@montoPeriodo", eDocumentoCobranza.montoPeriodo);
                cmd.Parameters.AddWithValue("@saldoAnterior", eDocumentoCobranza.saldoAnterior);
                cmd.Parameters.AddWithValue("@montoAvancePago", eDocumentoCobranza.montoAvancePago);
                cmd.Parameters.AddWithValue("@ValorPagar", eDocumentoCobranza.ValorPagar);
                cmd.Parameters.AddWithValue("@TotalMontoITBISRetenido", eDocumentoCobranza.TotalMontoITBISRetenido);
                cmd.Parameters.AddWithValue("@TotalMontoRetencionRenta", eDocumentoCobranza.TotalMontoRetencionRenta);
                cmd.Parameters.AddWithValue("@TotalMontoITBISPercibido", eDocumentoCobranza.TotalMontoITBISPercibido);
                cmd.Parameters.AddWithValue("@TotalMontoPercepcionRenta", eDocumentoCobranza.TotalMontoPercepcionRenta);
                cmd.Parameters.AddWithValue("@cat02_id", eDocumentoCobranza.cat02_id);
                cmd.Parameters.AddWithValue("@tipoCambio", eDocumentoCobranza.tipoCambio);
                cmd.Parameters.AddWithValue("@anulado", eDocumentoCobranza.anulado);
                cmd.Parameters.AddWithValue("@created_by", eDocumentoCobranza.created_by);
                cmd.Parameters.AddWithValue("@correlativoFinal", eDocumentoCobranza.correlativoFinal);

                cmd.Parameters.AddWithValue("@numero", eDocumentoCobranza.numero).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    numero = (int)cmd.Parameters["@numero"].Value;
                    status = true;
                }
            }
            return status;
        }
        public bool GuardarImpuestoAdicional(SqlConnection cnn, beDocumentoCobranzaImpuestoAdicional eImpuestoAdicional)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_DocumentoCobranzaImpuestoAdicional_Guardar", cnn))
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
    }
}
