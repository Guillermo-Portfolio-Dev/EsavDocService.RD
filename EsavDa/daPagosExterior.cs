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
    public class daPagosExterior
    {
        public bool Guardar(SqlConnection cnn, bePagosExterior ePagosExterior, out int outNumero)
        {
            bool status = false;
            outNumero = 0;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_PagosExterior_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@serie_id", ePagosExterior.serie_id);
                cmd.Parameters.AddWithValue("@version", ePagosExterior.version);
                cmd.Parameters.AddWithValue("@cat01_id", ePagosExterior.cat01_id);
                if (ePagosExterior.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", ePagosExterior.fechaVencSecuencia);
                cmd.Parameters.AddWithValue("@cat16_id", ePagosExterior.cat16_id);
                cmd.Parameters.AddWithValue("@cat60_id", ePagosExterior.cat60_id);
                if (ePagosExterior.fechaLimitePago != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaLimitePago", ePagosExterior.fechaLimitePago);
                cmd.Parameters.AddWithValue("@terminoPago", ePagosExterior.terminoPago);
                cmd.Parameters.AddWithValue("@cat61_id", ePagosExterior.cat61_id);
                cmd.Parameters.AddWithValue("@numeroCuentaPago", ePagosExterior.numeroCuentaPago);
                cmd.Parameters.AddWithValue("@bancoPago", ePagosExterior.bancoPago);
                if (ePagosExterior.fechaDesde != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDesde", ePagosExterior.fechaDesde);
                if (ePagosExterior.fechaHasta != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaHasta", ePagosExterior.fechaHasta);
                cmd.Parameters.AddWithValue("@totalPaginas", ePagosExterior.totalPaginas);
                cmd.Parameters.AddWithValue("@sede_id", ePagosExterior.sede_id);
                cmd.Parameters.AddWithValue("@emisor_id", ePagosExterior.emisor_id);
                cmd.Parameters.AddWithValue("@cat06_idEmisor", ePagosExterior.cat06_idEmisor);
                cmd.Parameters.AddWithValue("@razonSocialEmisor", ePagosExterior.razonSocialEmisor);
                cmd.Parameters.AddWithValue("@nombreComercialEmisor", ePagosExterior.nombreComercialEmisor);
                cmd.Parameters.AddWithValue("@nombreSede", ePagosExterior.nombreSede);
                cmd.Parameters.AddWithValue("@direccionEmisor", ePagosExterior.direccionEmisor);
                cmd.Parameters.AddWithValue("@ubigeoEmisor", ePagosExterior.ubigeoEmisor);
                cmd.Parameters.AddWithValue("@distritoEmisor", ePagosExterior.distritoEmisor);
                cmd.Parameters.AddWithValue("@municipioEmisor", ePagosExterior.municipioEmisor);
                cmd.Parameters.AddWithValue("@provinciaEmisor", ePagosExterior.provinciaEmisor);
                cmd.Parameters.AddWithValue("@telefonoEmisor", ePagosExterior.telefonoEmisor);
                cmd.Parameters.AddWithValue("@emailEmisor", ePagosExterior.emailEmisor);
                cmd.Parameters.AddWithValue("@webSiteEmisor", ePagosExterior.webSiteEmisor);
                cmd.Parameters.AddWithValue("@actividadEconomica", ePagosExterior.actividadEconomica);
                cmd.Parameters.AddWithValue("@numeroFacturaInterna", ePagosExterior.numeroFacturaInterna);
                cmd.Parameters.AddWithValue("@numeroPedidoInterno", ePagosExterior.numeroPedidoInterno);
                cmd.Parameters.AddWithValue("@infoAdicionalEmisor", ePagosExterior.infoAdicionalEmisor);
                if (ePagosExterior.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", ePagosExterior.fechaEmision);
                if (ePagosExterior.fechaVencimiento != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencimiento", ePagosExterior.fechaVencimiento);
                cmd.Parameters.AddWithValue("@idComprador", ePagosExterior.idComprador);
                cmd.Parameters.AddWithValue("@cat06_idComprador", ePagosExterior.cat06_idComprador);
                cmd.Parameters.AddWithValue("@razonSocialComprador", ePagosExterior.razonSocialComprador);
                cmd.Parameters.AddWithValue("@montoExento", ePagosExterior.montoExento);
                cmd.Parameters.AddWithValue("@montoTotal", ePagosExterior.montoTotal);
                cmd.Parameters.AddWithValue("@montoPeriodo", ePagosExterior.montoPeriodo);
                cmd.Parameters.AddWithValue("@saldoAnterior", ePagosExterior.saldoAnterior);
                cmd.Parameters.AddWithValue("@TotalMontoRetencionRenta", ePagosExterior.TotalMontoRetencionRenta);
                cmd.Parameters.AddWithValue("@montoAvancePago", ePagosExterior.montoAvancePago);
                cmd.Parameters.AddWithValue("@ValorPagar", ePagosExterior.ValorPagar);
                cmd.Parameters.AddWithValue("@cat02_id", ePagosExterior.cat02_id);
                cmd.Parameters.AddWithValue("@tipoCambio", ePagosExterior.tipoCambio);
                cmd.Parameters.AddWithValue("@anulado", ePagosExterior.anulado);
                cmd.Parameters.AddWithValue("@created_by", ePagosExterior.created_by);
                cmd.Parameters.AddWithValue("@correlativoFinal", ePagosExterior.correlativoFinal);

                cmd.Parameters.AddWithValue("@numero", ePagosExterior.numero).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    outNumero = (int)cmd.Parameters["@numero"].Value;
                    status = true;
                }
            }
            return status;
        }
        public bool GuardarFormaPago(SqlConnection cnn, bePagosExteriorFormaPago eFormaPago)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_PagosExteriorFormaPago_Guardar", cnn))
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
        public bool GuardarPaginacion(SqlConnection cnn, bePagosExteriorPaginacion ePaginacion)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_PagosExteriorPaginacion_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", ePaginacion.emisor_id);
                cmd.Parameters.AddWithValue("@serie_id", ePaginacion.serie_id);
                cmd.Parameters.AddWithValue("@numero", ePaginacion.numero);
                cmd.Parameters.AddWithValue("@cat01_id", ePaginacion.cat01_id);
                cmd.Parameters.AddWithValue("@NroPagina", ePaginacion.NroPagina);
                cmd.Parameters.AddWithValue("@InicioDetalle", ePaginacion.InicioDetalle);
                cmd.Parameters.AddWithValue("@FinDetalle", ePaginacion.FinDetalle);
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@SubtotalMontoExento", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.SubtotalMontoExento });
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@MontoSubtotal", SqlDbType = SqlDbType.Decimal, Precision = 18, Scale = 2, Value = ePaginacion.MontoSubtotal });
                cmd.Parameters.AddWithValue("@created_by", ePaginacion.created_by);

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1) status = true;
            }
            return status;
        }
    }
}
