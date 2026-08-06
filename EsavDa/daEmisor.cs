using EsavBe;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace EsavDa
{
    public class daEmisor
    {
        public bool Guardar(SqlConnection conn, beEmisor oEmisor)
        {
            bool MensajeTransaccion = false;
            using (SqlCommand oCommand = new SqlCommand("dbo.spTransaccion_Emisor_Guardar", conn))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oEmisor.Accion);
                if (oEmisor.Id != null) oCommand.Parameters.AddWithValue("@Id", oEmisor.Id);
                if (oEmisor.cat06_id != null) oCommand.Parameters.AddWithValue("@cat06_id", oEmisor.cat06_id);
                if (oEmisor.RazonSocial != null) oCommand.Parameters.AddWithValue("@RazonSocial", oEmisor.RazonSocial);
                if (oEmisor.NombreComercial != null) oCommand.Parameters.AddWithValue("@NombreComercial", oEmisor.NombreComercial);
                oCommand.Parameters.AddWithValue("@Activo", oEmisor.Activo);
                if (oEmisor.Usuario != null) oCommand.Parameters.AddWithValue("@Usuario", oEmisor.Usuario);
                if (oEmisor.Fecha != null) oCommand.Parameters.AddWithValue("@Fecha", oEmisor.Fecha);

                int FilaAfectadas = oCommand.ExecuteNonQuery();
                if (FilaAfectadas != -1) MensajeTransaccion = true;
            }

            return MensajeTransaccion;
        }
        public bool GuardarFirma(SqlConnection conn, beFirma oFirma, string EmisorId)
        {
            bool MensajeTransaccion = false;
            using (SqlCommand oCommand = new SqlCommand("dbo.spTransaccion_EmisorFirma_Guardar", conn))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                if (EmisorId != null) oCommand.Parameters.AddWithValue("@Id", EmisorId);
                if (oFirma.Nombre != null) oCommand.Parameters.AddWithValue("@NombrePFX", oFirma.Nombre);
                if (oFirma.Clave != null) oCommand.Parameters.AddWithValue("@ClavePFX", oFirma.Clave);
                if (oFirma.FechaVencimiento != DateTime.MinValue) oCommand.Parameters.AddWithValue("@CertificadoVencimiento", oFirma.FechaVencimiento);

                int FilaAfectadas = oCommand.ExecuteNonQuery();
                if (FilaAfectadas != -1) MensajeTransaccion = true;
            }

            return MensajeTransaccion;
        }
        public string ConsultarCerteOrTeste(SqlConnection conn, string idEmisor)
        {
            string tipo = string.Empty;
            using (SqlCommand cmd = new SqlCommand("dbo.sp_ObtenerEmisorCerteOrTeste", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idEmisor", idEmisor);
                using (SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            tipo = DBNull.Value.Equals(dr["Tipo"]) ? "" : dr["Tipo"].ToString();
                        }
                    }
                }

            }
            return tipo;
        }
        public async Task<bool> ConsultarClienteExistente(SqlConnection conn, string idEmisor)
        {
            bool existe = false;

            var sql = "SELECT COUNT(*) AS existe FROM Emisor WHERE Id = @Id";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@Id", idEmisor);

                if (conn.State != ConnectionState.Open)
                    await conn.OpenAsync();

                using (SqlDataReader dr = await cmd.ExecuteReaderAsync(CommandBehavior.CloseConnection))
                {
                    if (dr.HasRows)
                    {
                        while (await dr.ReadAsync())
                        {
                            if (!DBNull.Value.Equals(dr["existe"])) existe = (int)dr["existe"] > 0 ? true : false;
                        }
                    }
                }
            }

            return existe;
        }
        public async Task<bool> Activar2FAA(SqlConnection conn, string emisor, bool activar)
        {
            var sql = @"UPDATE Emisor 
                SET Emis_Indicador2FA = @activar 
                WHERE id = @emisor";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@emisor", emisor);
                cmd.Parameters.AddWithValue("@activar", activar);

                if (conn.State != ConnectionState.Open)
                    await conn.OpenAsync();

                int filasAfectadas = await cmd.ExecuteNonQueryAsync();

                return filasAfectadas > 0;
            }
        }
    }
}
