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
    public class daRol
    {
        public bool Guardar(SqlConnection cnn, beRol oRol, out string id)
        {
            id = null;
            bool seGuardo = false;
            using (SqlCommand cmd = new SqlCommand("spTransaccion_Rol_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Accion", oRol.Accion);
                cmd.Parameters.AddWithValue("@emisor_id", oRol.emisor_id);
                cmd.Parameters.Add(new SqlParameter { ParameterName = "@id", SqlDbType = SqlDbType.VarChar, Size = 2 , Value = oRol.rol_id, Direction = ParameterDirection.InputOutput });
                cmd.Parameters.AddWithValue("@nombre", oRol.nombre);
                cmd.Parameters.AddWithValue("@descripcion", oRol.descripcion);
                cmd.Parameters.AddWithValue("@Usuario", oRol.Usuario);
                cmd.Parameters.AddWithValue("@Fecha", oRol.Fecha);

                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) seGuardo = true;
                if (oRol.Accion == 1)
                {
                    if (seGuardo) id = (string)cmd.Parameters["@id"].Value;
                }
                else
                    seGuardo = true;
            }
            return seGuardo;
        }
        public bool GuardarRolUsuario(SqlConnection cnn, beRol oRol)
        {
            bool seGuardo = false;
            using (SqlCommand cmd = new SqlCommand("spTransaccion_RolUsuario_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", oRol.emisor_id);
                cmd.Parameters.AddWithValue("@id", oRol.usuario_id);
                cmd.Parameters.AddWithValue("@rol_id", oRol.rol_id);
                cmd.Parameters.AddWithValue("@Usuario", oRol.Usuario);
                cmd.Parameters.AddWithValue("@Fecha", oRol.Fecha);
                
                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) seGuardo = true;
            }
            return seGuardo;
        }
        public bool LimpiarRolUsuario(SqlConnection cnn, string emisorId, string usuario_id)
        {
            bool seGuardo = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_RolUsuario_Limpiar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", emisorId);
                cmd.Parameters.AddWithValue("@id", usuario_id);

                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) seGuardo = true;

            }
            return seGuardo;
        }
        public bool GuardarMenuEmisorRol(SqlConnection cnn, beMenu oMenu)
        {
            bool seGuardo = false;
            using (SqlCommand cmd = new SqlCommand("spTransaccion_MenuEmisorRol_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", oMenu.emisor_id);
                cmd.Parameters.AddWithValue("@rol_id", oMenu.id);
                cmd.Parameters.AddWithValue("@menu_id", oMenu.menu_id);
                cmd.Parameters.AddWithValue("@Usuario", oMenu.Usuario);
                cmd.Parameters.AddWithValue("@Fecha", oMenu.Fecha);

                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) seGuardo = true;
            }
            return seGuardo;
        }
        public bool LimpiarMenuEmisorRol(SqlConnection cnn, string emisorId, short rol_id)
        {
            bool seGuardo = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_MenuEmisorRol_Limpiar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", emisorId);
                cmd.Parameters.AddWithValue("@rol_id", rol_id);

                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) seGuardo = true;

            }
            return seGuardo;
        }
        public bool EliminarMenuEmisorRol(SqlConnection cnn, string emisorId, short rol_id)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("spTransaccion_MenuEmisorRol_Eliminar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (emisorId != null) cmd.Parameters.AddWithValue("@emisor_id", emisorId);
                if (rol_id != 0) cmd.Parameters.AddWithValue("@id", rol_id);

                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) status = true;

            }
            return status;
        }
    }
}
