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
    public class daGastosMenores
    {
        public bool Guardar(SqlConnection cnn, beGastosMenores eGastosMenores, out int outNumero)
        {
            bool status = false;
            outNumero = 0;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_GastosMenores_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@serie_id", eGastosMenores.serie_id);
                cmd.Parameters.AddWithValue("@version", eGastosMenores.version);
                cmd.Parameters.AddWithValue("@cat01_id", eGastosMenores.cat01_id);
                if (eGastosMenores.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", eGastosMenores.fechaVencSecuencia);
                cmd.Parameters.AddWithValue("@cat16_id", eGastosMenores.cat16_id);
                cmd.Parameters.AddWithValue("@totalPaginas", eGastosMenores.totalPaginas);
                cmd.Parameters.AddWithValue("@sede_id", eGastosMenores.sede_id);
                cmd.Parameters.AddWithValue("@emisor_id", eGastosMenores.emisor_id);
                cmd.Parameters.AddWithValue("@cat06_idEmisor", eGastosMenores.cat06_idEmisor);
                cmd.Parameters.AddWithValue("@razonSocialEmisor", eGastosMenores.razonSocialEmisor);
                cmd.Parameters.AddWithValue("@nombreComercialEmisor", eGastosMenores.nombreComercialEmisor);
                cmd.Parameters.AddWithValue("@nombreSede", eGastosMenores.nombreSede);
                cmd.Parameters.AddWithValue("@direccionEmisor", eGastosMenores.direccionEmisor);
                cmd.Parameters.AddWithValue("@ubigeoEmisor", eGastosMenores.ubigeoEmisor);
                cmd.Parameters.AddWithValue("@distritoEmisor", eGastosMenores.distritoEmisor);
                cmd.Parameters.AddWithValue("@municipioEmisor", eGastosMenores.municipioEmisor);
                cmd.Parameters.AddWithValue("@provinciaEmisor", eGastosMenores.provinciaEmisor);
                cmd.Parameters.AddWithValue("@telefonoEmisor", eGastosMenores.telefonoEmisor);
                cmd.Parameters.AddWithValue("@emailEmisor", eGastosMenores.emailEmisor);
                cmd.Parameters.AddWithValue("@webSiteEmisor", eGastosMenores.webSiteEmisor);
                cmd.Parameters.AddWithValue("@actividadEconomica", eGastosMenores.actividadEconomica);
                cmd.Parameters.AddWithValue("@numeroFacturaInterna", eGastosMenores.numeroFacturaInterna);
                cmd.Parameters.AddWithValue("@numeroPedidoInterno", eGastosMenores.numeroPedidoInterno);
                cmd.Parameters.AddWithValue("@infoAdicionalEmisor", eGastosMenores.infoAdicionalEmisor);
                if (eGastosMenores.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", eGastosMenores.fechaEmision);
                if (eGastosMenores.fechaVencimiento != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencimiento", eGastosMenores.fechaVencimiento);
                cmd.Parameters.AddWithValue("@montoExento", eGastosMenores.montoExento);
                cmd.Parameters.AddWithValue("@montoTotal", eGastosMenores.montoTotal);
                cmd.Parameters.AddWithValue("@montoPeriodo", eGastosMenores.montoPeriodo);
                cmd.Parameters.AddWithValue("@saldoAnterior", eGastosMenores.saldoAnterior);
                cmd.Parameters.AddWithValue("@montoAvancePago", eGastosMenores.montoAvancePago);
                cmd.Parameters.AddWithValue("@ValorPagar", eGastosMenores.ValorPagar);
                cmd.Parameters.AddWithValue("@cat02_id", eGastosMenores.cat02_id);
                cmd.Parameters.AddWithValue("@tipoCambio", eGastosMenores.tipoCambio);
                cmd.Parameters.AddWithValue("@anulado", eGastosMenores.anulado);
                cmd.Parameters.AddWithValue("@created_by", eGastosMenores.created_by);
                cmd.Parameters.AddWithValue("@correlativoFinal", eGastosMenores.correlativoFinal);

                cmd.Parameters.AddWithValue("@numero", eGastosMenores.numero).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    outNumero = (int)cmd.Parameters["@numero"].Value;
                    status = true;
                }
            }
            return status;
        }
        public bool GuardarPaginacion(SqlConnection cnn, beGastosMenoresPaginacion ePaginacion)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_GastosMenoresPaginacion_Guardar", cnn))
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
