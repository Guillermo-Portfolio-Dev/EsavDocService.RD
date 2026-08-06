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
    public class daCotizacion
    {
        public bool Guardar(SqlConnection cnn, beCotizacion eCotizacion, out int outNumero)
        {
            bool status = false;
            outNumero = 0;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_Cotizacion_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@serie_id", eCotizacion.serie_id);
                cmd.Parameters.AddWithValue("@version", eCotizacion.version);
                cmd.Parameters.AddWithValue("@cat01_id", eCotizacion.cat01_id);
                if (eCotizacion.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", eCotizacion.fechaVencSecuencia);
                cmd.Parameters.AddWithValue("@envioDiferido", eCotizacion.envioDiferido);
                cmd.Parameters.AddWithValue("@cat16_id", eCotizacion.cat16_id);
                cmd.Parameters.AddWithValue("@cat51_id", eCotizacion.cat51_id);
                cmd.Parameters.AddWithValue("@cat60_id", eCotizacion.cat60_id);
                if (eCotizacion.fechaLimitePago != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaLimitePago", eCotizacion.fechaLimitePago);
                cmd.Parameters.AddWithValue("@terminoPago", eCotizacion.terminoPago);
                cmd.Parameters.AddWithValue("@cat61_id", eCotizacion.cat61_id);
                cmd.Parameters.AddWithValue("@numeroCuentaPago", eCotizacion.numeroCuentaPago);
                cmd.Parameters.AddWithValue("@bancoPago", eCotizacion.bancoPago);
                if (eCotizacion.fechaDesde != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDesde", eCotizacion.fechaDesde);
                if (eCotizacion.fechaHasta != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaHasta", eCotizacion.fechaHasta);
                cmd.Parameters.AddWithValue("@totalPaginas", eCotizacion.totalPaginas);
                cmd.Parameters.AddWithValue("@sede_id", eCotizacion.sede_id);
                cmd.Parameters.AddWithValue("@emisor_id", eCotizacion.emisor_id);
                cmd.Parameters.AddWithValue("@cat06_idEmisor", eCotizacion.cat06_idEmisor);
                cmd.Parameters.AddWithValue("@razonSocialEmisor", eCotizacion.razonSocialEmisor);
                cmd.Parameters.AddWithValue("@nombreComercialEmisor", eCotizacion.nombreComercialEmisor);
                cmd.Parameters.AddWithValue("@nombreSede", eCotizacion.nombreSede);
                cmd.Parameters.AddWithValue("@direccionEmisor", eCotizacion.direccionEmisor);
                cmd.Parameters.AddWithValue("@ubigeoEmisor", eCotizacion.ubigeoEmisor);
                cmd.Parameters.AddWithValue("@distritoEmisor", eCotizacion.distritoEmisor);
                cmd.Parameters.AddWithValue("@municipioEmisor", eCotizacion.municipioEmisor);
                cmd.Parameters.AddWithValue("@provinciaEmisor", eCotizacion.provinciaEmisor);
                cmd.Parameters.AddWithValue("@telefonoEmisor", eCotizacion.telefonoEmisor);
                cmd.Parameters.AddWithValue("@emailEmisor", eCotizacion.emailEmisor);
                cmd.Parameters.AddWithValue("@webSiteEmisor", eCotizacion.webSiteEmisor);
                cmd.Parameters.AddWithValue("@actividadEconomica", eCotizacion.actividadEconomica);
                cmd.Parameters.AddWithValue("@codigoVendedor", eCotizacion.codigoVendedor);
                cmd.Parameters.AddWithValue("@numeroFacturaInterna", eCotizacion.numeroFacturaInterna);
                cmd.Parameters.AddWithValue("@numeroPedidoInterno", eCotizacion.numeroPedidoInterno);
                cmd.Parameters.AddWithValue("@zonaVenta", eCotizacion.zonaVenta);
                cmd.Parameters.AddWithValue("@rutaVenta", eCotizacion.rutaVenta);
                cmd.Parameters.AddWithValue("@infoAdicionalEmisor", eCotizacion.infoAdicionalEmisor);
                if (eCotizacion.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", eCotizacion.fechaEmision);
                cmd.Parameters.AddWithValue("@idComprador", eCotizacion.idComprador);
                cmd.Parameters.AddWithValue("@cat06_idComprador", eCotizacion.cat06_idComprador);
                cmd.Parameters.AddWithValue("@razonSocialComprador", eCotizacion.razonSocialComprador);
                cmd.Parameters.AddWithValue("@contactoComprador", eCotizacion.contactoComprador);
                cmd.Parameters.AddWithValue("@emailComprador", eCotizacion.emailComprador);
                cmd.Parameters.AddWithValue("@direccionComprador", eCotizacion.direccionComprador);
                cmd.Parameters.AddWithValue("@ubigeoComprador", eCotizacion.ubigeoComprador);
                cmd.Parameters.AddWithValue("@distritoComprador", eCotizacion.distritoComprador);
                cmd.Parameters.AddWithValue("@municipioComprador", eCotizacion.municipioComprador);
                cmd.Parameters.AddWithValue("@provinciaComprador", eCotizacion.provinciaComprador);
                if (eCotizacion.fechaEntrega != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEntrega", eCotizacion.fechaEntrega);
                cmd.Parameters.AddWithValue("@contactoEntrega", eCotizacion.contactoEntrega);
                cmd.Parameters.AddWithValue("@direccionEntrega", eCotizacion.direccionEntrega);
                cmd.Parameters.AddWithValue("@telefonoEntrega", eCotizacion.telefonoEntrega);
                if (eCotizacion.fechaOrdenCompra != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaOrdenCompra", eCotizacion.fechaOrdenCompra);
                cmd.Parameters.AddWithValue("@numeroOrdenCompra", eCotizacion.numeroOrdenCompra);
                cmd.Parameters.AddWithValue("@codigoInternoComprador", eCotizacion.codigoInternoComprador);
                cmd.Parameters.AddWithValue("@responsablePago", eCotizacion.responsablePago);
                cmd.Parameters.AddWithValue("@infoAdicionalComprador", eCotizacion.infoAdicionalComprador);
                if (eCotizacion.fechaEmbarque != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmbarque", eCotizacion.fechaEmbarque);
                cmd.Parameters.AddWithValue("@numeroEmbarque", eCotizacion.numeroEmbarque);
                cmd.Parameters.AddWithValue("@numeroContenedor", eCotizacion.numeroContenedor);
                cmd.Parameters.AddWithValue("@numeroReferencia", eCotizacion.numeroReferencia);
                cmd.Parameters.AddWithValue("@pesoBruto", eCotizacion.pesoBruto);
                cmd.Parameters.AddWithValue("@pesoNeto", eCotizacion.pesoNeto);
                cmd.Parameters.AddWithValue("@cat03_idPesoBruto", eCotizacion.cat03_idPesoBruto);
                cmd.Parameters.AddWithValue("@cat03_idPesoNeto", eCotizacion.cat03_idPesoNeto);
                cmd.Parameters.AddWithValue("@cantidadBulto", eCotizacion.cantidadBulto);
                cmd.Parameters.AddWithValue("@cat03_idBulto", eCotizacion.cat03_idBulto);
                cmd.Parameters.AddWithValue("@volumenBulto", eCotizacion.volumenBulto);
                cmd.Parameters.AddWithValue("@cat03_idVolumenBulto", eCotizacion.cat03_idVolumenBulto);
                cmd.Parameters.AddWithValue("@conductor", eCotizacion.conductor);
                cmd.Parameters.AddWithValue("@documentoTransporte", eCotizacion.documentoTransporte);
                cmd.Parameters.AddWithValue("@ficha", eCotizacion.ficha);
                cmd.Parameters.AddWithValue("@placa", eCotizacion.placa);
                cmd.Parameters.AddWithValue("@rutaTransporte", eCotizacion.rutaTransporte);
                cmd.Parameters.AddWithValue("@zonaTransporte", eCotizacion.zonaTransporte);
                cmd.Parameters.AddWithValue("@numeroAlbaran", eCotizacion.numeroAlbaran);
                cmd.Parameters.AddWithValue("@montoGravadoTotal", eCotizacion.montoGravadoTotal);
                cmd.Parameters.AddWithValue("@montoGravadoI1", eCotizacion.montoGravadoI1);
                cmd.Parameters.AddWithValue("@montoGravadoI2", eCotizacion.montoGravadoI2);
                cmd.Parameters.AddWithValue("@montoGravadoI3", eCotizacion.montoGravadoI3);
                cmd.Parameters.AddWithValue("@montoExento", eCotizacion.montoExento);
                cmd.Parameters.AddWithValue("@ITBISt1", eCotizacion.ITBISt1);
                cmd.Parameters.AddWithValue("@ITBISt2", eCotizacion.ITBISt2);
                cmd.Parameters.AddWithValue("@ITBISt3", eCotizacion.ITBISt3);
                cmd.Parameters.AddWithValue("@TotalITBIS", eCotizacion.TotalITBIS);
                cmd.Parameters.AddWithValue("@TotalITBISt1", eCotizacion.TotalITBISt1);
                cmd.Parameters.AddWithValue("@TotalITBISt2", eCotizacion.TotalITBISt2);
                cmd.Parameters.AddWithValue("@TotalITBISt3", eCotizacion.TotalITBISt3);
                cmd.Parameters.AddWithValue("@montoImpuestoAdicional", eCotizacion.montoImpuestoAdicional);
                cmd.Parameters.AddWithValue("@montoTotal", eCotizacion.montoTotal);
                cmd.Parameters.AddWithValue("@montoNoFacturable", eCotizacion.montoNoFacturable);
                cmd.Parameters.AddWithValue("@montoPeriodo", eCotizacion.montoPeriodo);
                cmd.Parameters.AddWithValue("@saldoAnterior", eCotizacion.saldoAnterior);
                cmd.Parameters.AddWithValue("@montoAvancePago", eCotizacion.montoAvancePago);
                cmd.Parameters.AddWithValue("@ValorPagar", eCotizacion.ValorPagar);
                cmd.Parameters.AddWithValue("@TotalMontoITBISRetenido", eCotizacion.TotalMontoITBISRetenido);
                cmd.Parameters.AddWithValue("@TotalMontoRetencionRenta", eCotizacion.TotalMontoRetencionRenta);
                cmd.Parameters.AddWithValue("@TotalMontoITBISPercibido", eCotizacion.TotalMontoITBISPercibido);
                cmd.Parameters.AddWithValue("@TotalMontoPercepcionRenta", eCotizacion.TotalMontoPercepcionRenta);
                cmd.Parameters.AddWithValue("@cat02_id", eCotizacion.cat02_id);
                cmd.Parameters.AddWithValue("@tipoCambio", eCotizacion.tipoCambio);
                cmd.Parameters.AddWithValue("@anulado", eCotizacion.anulado);
                cmd.Parameters.AddWithValue("@created_by", eCotizacion.created_by);
                cmd.Parameters.AddWithValue("@correlativoFinal", eCotizacion.correlativoFinal);

                cmd.Parameters.AddWithValue("@numero", eCotizacion.numero).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    outNumero = (int)cmd.Parameters["@numero"].Value;
                    status = true;
                }
            }
            return status;
        }
        public bool GuardarImpuestoAdicional(SqlConnection cnn, beCotizacionImpuestoAdicional eImpuestoAdicional)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_CotizacionImpuestoAdicional_Guardar", cnn))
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
        public bool GuardarDescuentoRecargo(SqlConnection cnn, beCotizacionDescuentoRecargo eDescuentoRecargo)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_CotizacionDescuentoRecargo_Guardar", cnn))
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
    }
}
