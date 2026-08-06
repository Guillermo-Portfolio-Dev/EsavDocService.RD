using EsavBe;
using System.Data;
using System.Data.SqlClient;

namespace EsavDa
{
    public class daFacturacion
    {
        public bool Guardar(SqlConnection oConnection, beFacturacion data, string idEmisor)
        {
            bool TransaccionCorrecta = false;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspServicio_UpdateFacturacionConfigEmisor", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                if (idEmisor != null) oCommand.Parameters.AddWithValue("@p_idEmisor", idEmisor);
                if (data.CantidadDocumento != null) oCommand.Parameters.AddWithValue("@p_CantidadDocumento", data.CantidadDocumento);
                if (data.CuotaDocumento != null) oCommand.Parameters.AddWithValue("@p_CuotaDocumento", data.CuotaDocumento);
                if (data.TipoPlan != null) oCommand.Parameters.AddWithValue("@p_TipoPlan", data.TipoPlan);
                if (data.MonedaDocumento != null) oCommand.Parameters.AddWithValue("@p_MonedaDocumento", data.MonedaDocumento);
                if (data.FechaFacturacion != null) oCommand.Parameters.AddWithValue("@p_FechaFacturacion", data.FechaFacturacion);
                if (data.CostoPlan != null) oCommand.Parameters.AddWithValue("@p_CostoPlan", data.CostoPlan);
                if (data.FacturacionEspecial != null) oCommand.Parameters.AddWithValue("@p_FacturacionEspecial", data.FacturacionEspecial);
                if (data.UsuarioModifico != null) oCommand.Parameters.AddWithValue("@p_UsuarioModificacion", data.UsuarioModifico);

                int FilaAfectadas = oCommand.ExecuteNonQuery();
                if (FilaAfectadas != -1) TransaccionCorrecta = true;
            }
            return TransaccionCorrecta;
        }
        public bool GuardarFacturacionPago(SqlConnection oConnection, beRegistroPagoFacturas data)
        {
            bool TransaccionCorrecta = false;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_RegistroPagoFacturas_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                if (data.RncCliente != null) oCommand.Parameters.AddWithValue("@RncCliente", data.RncCliente);
                if (data.Serie != null) oCommand.Parameters.AddWithValue("@Serie", data.Serie);
                if (data.Numero != null) oCommand.Parameters.AddWithValue("@Numero", data.Numero);
                if (data.Estado != null) oCommand.Parameters.AddWithValue("@Estado", data.Estado);
                if (data.TipoDocCliente != null) oCommand.Parameters.AddWithValue("@TipoDocCliente", data.TipoDocCliente);
                if (data.ClienteRazonSocial != null) oCommand.Parameters.AddWithValue("@ClienteRazonSocial", data.ClienteRazonSocial);
                if (data.Monto != null) oCommand.Parameters.AddWithValue("@Monto", data.Monto);
                if (data.TipoMoneda != null) oCommand.Parameters.AddWithValue("@TipoMoneda", data.TipoMoneda);
                if (data.UsuarioCreacion != null) oCommand.Parameters.AddWithValue("@UsuarioCreacion", data.UsuarioCreacion);
                if (data.FechaPago != null) oCommand.Parameters.AddWithValue("@FechaPago", data.FechaPago);
                if (data.Observacion != null) oCommand.Parameters.AddWithValue("@Observacion", data.Observacion);
                if (data.IdBanco != null) oCommand.Parameters.AddWithValue("@idBanco", data.IdBanco);

                int FilaAfectadas = oCommand.ExecuteNonQuery();
                if (FilaAfectadas != -1) TransaccionCorrecta = true;
            }
            return TransaccionCorrecta;
        }
    }
}
