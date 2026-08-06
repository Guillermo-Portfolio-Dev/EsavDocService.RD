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
    public class daConduce
    {
        public bool Guardar(SqlConnection cnn, beConduce eConduce, out int outNumero)
        {
            bool status = false;
            outNumero = 0;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_Conduce_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@serie_id", eConduce.serie_id);
                cmd.Parameters.AddWithValue("@version", eConduce.version);
                cmd.Parameters.AddWithValue("@cat01_id", eConduce.cat01_id);
                if (eConduce.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", eConduce.fechaVencSecuencia);
                cmd.Parameters.AddWithValue("@envioDiferido", eConduce.envioDiferido);
                cmd.Parameters.AddWithValue("@cat16_id", eConduce.cat16_id);
                cmd.Parameters.AddWithValue("@cat51_id", eConduce.cat51_id);
                cmd.Parameters.AddWithValue("@cat60_id", eConduce.cat60_id);
                if (eConduce.fechaLimitePago != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaLimitePago", eConduce.fechaLimitePago);
                cmd.Parameters.AddWithValue("@terminoPago", eConduce.terminoPago);
                cmd.Parameters.AddWithValue("@cat61_id", eConduce.cat61_id);
                cmd.Parameters.AddWithValue("@numeroCuentaPago", eConduce.numeroCuentaPago);
                cmd.Parameters.AddWithValue("@bancoPago", eConduce.bancoPago);
                if (eConduce.fechaDesde != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDesde", eConduce.fechaDesde);
                if (eConduce.fechaHasta != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaHasta", eConduce.fechaHasta);
                cmd.Parameters.AddWithValue("@totalPaginas", eConduce.totalPaginas);
                cmd.Parameters.AddWithValue("@sede_id", eConduce.sede_id);
                cmd.Parameters.AddWithValue("@emisor_id", eConduce.emisor_id);
                cmd.Parameters.AddWithValue("@cat06_idEmisor", eConduce.cat06_idEmisor);
                cmd.Parameters.AddWithValue("@razonSocialEmisor", eConduce.razonSocialEmisor);
                cmd.Parameters.AddWithValue("@nombreComercialEmisor", eConduce.nombreComercialEmisor);
                cmd.Parameters.AddWithValue("@nombreSede", eConduce.nombreSede);
                cmd.Parameters.AddWithValue("@direccionEmisor", eConduce.direccionEmisor);
                cmd.Parameters.AddWithValue("@ubigeoEmisor", eConduce.ubigeoEmisor);
                cmd.Parameters.AddWithValue("@distritoEmisor", eConduce.distritoEmisor);
                cmd.Parameters.AddWithValue("@municipioEmisor", eConduce.municipioEmisor);
                cmd.Parameters.AddWithValue("@provinciaEmisor", eConduce.provinciaEmisor);
                cmd.Parameters.AddWithValue("@telefonoEmisor", eConduce.telefonoEmisor);
                cmd.Parameters.AddWithValue("@emailEmisor", eConduce.emailEmisor);
                cmd.Parameters.AddWithValue("@webSiteEmisor", eConduce.webSiteEmisor);
                cmd.Parameters.AddWithValue("@actividadEconomica", eConduce.actividadEconomica);
                cmd.Parameters.AddWithValue("@codigoVendedor", eConduce.codigoVendedor);
                cmd.Parameters.AddWithValue("@numeroFacturaInterna", eConduce.numeroFacturaInterna);
                cmd.Parameters.AddWithValue("@numeroPedidoInterno", eConduce.numeroPedidoInterno);
                cmd.Parameters.AddWithValue("@zonaVenta", eConduce.zonaVenta);
                cmd.Parameters.AddWithValue("@rutaVenta", eConduce.rutaVenta);
                cmd.Parameters.AddWithValue("@infoAdicionalEmisor", eConduce.infoAdicionalEmisor);
                if (eConduce.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", eConduce.fechaEmision);
                cmd.Parameters.AddWithValue("@idComprador", eConduce.idComprador);
                cmd.Parameters.AddWithValue("@cat06_idComprador", eConduce.cat06_idComprador);
                cmd.Parameters.AddWithValue("@razonSocialComprador", eConduce.razonSocialComprador);
                cmd.Parameters.AddWithValue("@contactoComprador", eConduce.contactoComprador);
                cmd.Parameters.AddWithValue("@emailComprador", eConduce.emailComprador);
                cmd.Parameters.AddWithValue("@direccionComprador", eConduce.direccionComprador);
                cmd.Parameters.AddWithValue("@ubigeoComprador", eConduce.ubigeoComprador);
                cmd.Parameters.AddWithValue("@distritoComprador", eConduce.distritoComprador);
                cmd.Parameters.AddWithValue("@municipioComprador", eConduce.municipioComprador);
                cmd.Parameters.AddWithValue("@provinciaComprador", eConduce.provinciaComprador);
                if (eConduce.fechaEntrega != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEntrega", eConduce.fechaEntrega);
                cmd.Parameters.AddWithValue("@contactoEntrega", eConduce.contactoEntrega);
                cmd.Parameters.AddWithValue("@direccionEntrega", eConduce.direccionEntrega);
                cmd.Parameters.AddWithValue("@telefonoEntrega", eConduce.telefonoEntrega);
                if (eConduce.fechaOrdenCompra != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaOrdenCompra", eConduce.fechaOrdenCompra);
                cmd.Parameters.AddWithValue("@numeroOrdenCompra", eConduce.numeroOrdenCompra);
                cmd.Parameters.AddWithValue("@codigoInternoComprador", eConduce.codigoInternoComprador);
                cmd.Parameters.AddWithValue("@responsablePago", eConduce.responsablePago);
                cmd.Parameters.AddWithValue("@infoAdicionalComprador", eConduce.infoAdicionalComprador);
                if (eConduce.fechaEmbarque != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmbarque", eConduce.fechaEmbarque);
                cmd.Parameters.AddWithValue("@numeroEmbarque", eConduce.numeroEmbarque);
                cmd.Parameters.AddWithValue("@numeroContenedor", eConduce.numeroContenedor);
                cmd.Parameters.AddWithValue("@numeroReferencia", eConduce.numeroReferencia);
                cmd.Parameters.AddWithValue("@pesoBruto", eConduce.pesoBruto);
                cmd.Parameters.AddWithValue("@pesoNeto", eConduce.pesoNeto);
                cmd.Parameters.AddWithValue("@cat03_idPesoBruto", eConduce.cat03_idPesoBruto);
                cmd.Parameters.AddWithValue("@cat03_idPesoNeto", eConduce.cat03_idPesoNeto);
                cmd.Parameters.AddWithValue("@cantidadBulto", eConduce.cantidadBulto);
                cmd.Parameters.AddWithValue("@cat03_idBulto", eConduce.cat03_idBulto);
                cmd.Parameters.AddWithValue("@volumenBulto", eConduce.volumenBulto);
                cmd.Parameters.AddWithValue("@cat03_idVolumenBulto", eConduce.cat03_idVolumenBulto);
                cmd.Parameters.AddWithValue("@conductor", eConduce.conductor);
                cmd.Parameters.AddWithValue("@documentoTransporte", eConduce.documentoTransporte);
                cmd.Parameters.AddWithValue("@ficha", eConduce.ficha);
                cmd.Parameters.AddWithValue("@placa", eConduce.placa);
                cmd.Parameters.AddWithValue("@rutaTransporte", eConduce.rutaTransporte);
                cmd.Parameters.AddWithValue("@zonaTransporte", eConduce.zonaTransporte);
                cmd.Parameters.AddWithValue("@numeroAlbaran", eConduce.numeroAlbaran);
                cmd.Parameters.AddWithValue("@montoGravadoTotal", eConduce.montoGravadoTotal);
                cmd.Parameters.AddWithValue("@montoGravadoI1", eConduce.montoGravadoI1);
                cmd.Parameters.AddWithValue("@montoGravadoI2", eConduce.montoGravadoI2);
                cmd.Parameters.AddWithValue("@montoGravadoI3", eConduce.montoGravadoI3);
                cmd.Parameters.AddWithValue("@montoExento", eConduce.montoExento);
                cmd.Parameters.AddWithValue("@ITBISt1", eConduce.ITBISt1);
                cmd.Parameters.AddWithValue("@ITBISt2", eConduce.ITBISt2);
                cmd.Parameters.AddWithValue("@ITBISt3", eConduce.ITBISt3);
                cmd.Parameters.AddWithValue("@TotalITBIS", eConduce.TotalITBIS);
                cmd.Parameters.AddWithValue("@TotalITBISt1", eConduce.TotalITBISt1);
                cmd.Parameters.AddWithValue("@TotalITBISt2", eConduce.TotalITBISt2);
                cmd.Parameters.AddWithValue("@TotalITBISt3", eConduce.TotalITBISt3);
                cmd.Parameters.AddWithValue("@montoImpuestoAdicional", eConduce.montoImpuestoAdicional);
                cmd.Parameters.AddWithValue("@montoTotal", eConduce.montoTotal);
                cmd.Parameters.AddWithValue("@montoNoFacturable", eConduce.montoNoFacturable);
                cmd.Parameters.AddWithValue("@montoPeriodo", eConduce.montoPeriodo);
                cmd.Parameters.AddWithValue("@saldoAnterior", eConduce.saldoAnterior);
                cmd.Parameters.AddWithValue("@montoAvancePago", eConduce.montoAvancePago);
                cmd.Parameters.AddWithValue("@ValorPagar", eConduce.ValorPagar);
                cmd.Parameters.AddWithValue("@TotalMontoITBISRetenido", eConduce.TotalMontoITBISRetenido);
                cmd.Parameters.AddWithValue("@TotalMontoRetencionRenta", eConduce.TotalMontoRetencionRenta);
                cmd.Parameters.AddWithValue("@TotalMontoITBISPercibido", eConduce.TotalMontoITBISPercibido);
                cmd.Parameters.AddWithValue("@TotalMontoPercepcionRenta", eConduce.TotalMontoPercepcionRenta);
                cmd.Parameters.AddWithValue("@cat02_id", eConduce.cat02_id);
                cmd.Parameters.AddWithValue("@tipoCambio", eConduce.tipoCambio);
                cmd.Parameters.AddWithValue("@anulado", eConduce.anulado);
                cmd.Parameters.AddWithValue("@created_by", eConduce.created_by);
                if (eConduce.fechaDespacho != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDespacho", eConduce.fechaDespacho);
                if (eConduce.fechaDevolucion != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDevolucion", eConduce.fechaDevolucion);
                cmd.Parameters.AddWithValue("@correlativoFinal", eConduce.correlativoFinal);

                cmd.Parameters.AddWithValue("@numero", eConduce.numero).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    outNumero = (int)cmd.Parameters["@numero"].Value;
                    status = true;
                }
            }
            return status;
        }
        public bool GuardarImpuestoAdicional(SqlConnection cnn, beConduceImpuestoAdicional eImpuestoAdicional)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_ConduceImpuestoAdicional_Guardar", cnn))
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

        public bool SaveDescuentoRecargo(SqlConnection cnn, beConduceDescuentoRecargo eDescuentoRecargo)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_ConduceDescuentoRecargo_Guardar", cnn))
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
                cmd.Parameters.AddWithValue("@montoDescuentoRecargo", eDescuentoRecargo.montodescuentoRecargo);
                cmd.Parameters.AddWithValue("@cat07_id", eDescuentoRecargo.cat07_id);

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1) status = true;
            }
            return status;
        }
    }
}
