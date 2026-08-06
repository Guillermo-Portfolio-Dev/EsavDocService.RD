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
    public class daSede
    {
        public string getLogo(SqlConnection cnn, string emisor, string sede)
        {
            string logo = "";
            using (SqlCommand cmd = new SqlCommand("dbo.spSedeLogoObtener", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 60;
                cmd.Parameters.AddWithValue("@emisor", emisor);
                cmd.Parameters.AddWithValue("@sede", sede);
                using(SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    if(dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            logo = DBNull.Value.Equals(dr["logo"]) ? "" : Convert.ToBase64String((byte[])dr["logo"]);
                        }
                    }
                }
            }
            return logo;
        }
        public bool Guardar(SqlConnection cnn, beSede oSede, out string id)
        {
            id = null;
            bool seGuardo = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_Sede_Guardar",cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                //oSede.emisor = new beEmisor();
                cmd.Parameters.AddWithValue("@Accion", oSede.Accion);
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@id", SqlDbType = SqlDbType.VarChar, Size = 8, Value = oSede.id, Direction = ParameterDirection.InputOutput});
                if (oSede.emisorId != null) cmd.Parameters.AddWithValue("@emisor_id", oSede.emisorId);
                if (oSede.nombre != null) cmd.Parameters.AddWithValue("@nombre", oSede.nombre);
                if (oSede.direccion != null) cmd.Parameters.AddWithValue("@direccion", oSede.direccion);
                if (oSede.referencia != null) cmd.Parameters.AddWithValue("@referencia", oSede.referencia);
                if (oSede.ubigeo_id != null) cmd.Parameters.AddWithValue("@ubigeo", oSede.ubigeo_id);
                if (oSede.telefono != null) cmd.Parameters.AddWithValue("@telefono", oSede.telefono);
                if (oSede.telefono2 != null) cmd.Parameters.AddWithValue("@telefono2", oSede.telefono2);
                if (oSede.email != null) cmd.Parameters.AddWithValue("@email", oSede.email);
                cmd.Parameters.AddWithValue("@web", oSede.EIma_PaginaWeb);
                if (oSede.EIma_Logo != null) cmd.Parameters.AddWithValue("@logo", oSede.EIma_Logo);
                if (oSede.plataforma != null) cmd.Parameters.AddWithValue("@plataforma", oSede.plataforma);
                cmd.Parameters.AddWithValue("@activo", oSede.Activo);
                if (oSede.tiposede_id != 0) cmd.Parameters.AddWithValue("@tiposede_id", oSede.tiposede_id);
                if (oSede.Usuario != null) cmd.Parameters.AddWithValue("@Usuario", oSede.Usuario);
                if (oSede.Fecha != null) cmd.Parameters.AddWithValue("@Fecha", oSede.Fecha);

                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) seGuardo = true;
                if (oSede.Accion == 1)
                {
                    if (seGuardo) id = (string)cmd.Parameters["@id"].Value;
                }
                else
                    seGuardo = true;
                
            }
            return seGuardo;
        }
        public string Eliminar(SqlConnection cnn, string id, string emisor_id, out bool transaccionCorrecta)
        {
            transaccionCorrecta = false;
            string mensaje = string.Empty;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_Eliminar_x_Sede", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (id != null) cmd.Parameters.AddWithValue("@id", id);
                if (emisor_id != null) cmd.Parameters.AddWithValue("@emisor_id", emisor_id);

                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas == 1)
                {
                    transaccionCorrecta = true;
                    mensaje = $"1";
                }
                else if (FilaAfectadas == 2)
                {
                    transaccionCorrecta = true; mensaje = $"2";
                }
                else if (FilaAfectadas == -1)
                {
                    transaccionCorrecta = false;
                     mensaje = $"0";
                }
            }

            return mensaje;
        }
        public bool GuardarSedeUsuario(SqlConnection cnn, beSede oSede)
        {
            bool seGuardo = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_SedeUsuario_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", oSede.emisorId);
                cmd.Parameters.AddWithValue("@id", oSede.usuario_id);
                cmd.Parameters.AddWithValue("@sede_id", oSede.id);

                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) seGuardo = true;

            }
            return seGuardo;
        }
        public bool LimpiarSedeUsuario(SqlConnection cnn, string emisorId, string usuario_id)
        {
            bool seGuardo = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_SedeUsuario_Limpiar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", emisorId);
                cmd.Parameters.AddWithValue("@id", usuario_id);

                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) seGuardo = true;

            }
            return seGuardo;
        }

    }
}
