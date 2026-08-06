using System.Data;
using System.Data.SqlClient;

namespace EsavDa
{
    public class daHistorialPlan
    {
        public bool Guardar(SqlConnection oConnection, string emisorId, string razonSocial, bool aceptoCobroDocumentos, string usuarioCreacion, int cantidadDocumentoEmitido)
        {
            bool TransaccionCorrecta = false;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_SaveHistorialPlanDocumentos", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                if (emisorId != "") oCommand.Parameters.AddWithValue("@p_idEmisor", emisorId);
                if (razonSocial != null) oCommand.Parameters.AddWithValue("@p_razonSocial", razonSocial);
                oCommand.Parameters.AddWithValue("@p_aceptoCobroDocumento", aceptoCobroDocumentos);
                if (usuarioCreacion != "") oCommand.Parameters.AddWithValue("@p_usuarioCreacion", usuarioCreacion);
                if (cantidadDocumentoEmitido != 0) oCommand.Parameters.AddWithValue("@p_cantidadDocumentoEmitido", cantidadDocumentoEmitido);

                int FilaAfectadas = oCommand.ExecuteNonQuery();
                if (FilaAfectadas != -1) TransaccionCorrecta = true;
            }
            return TransaccionCorrecta;
        }
    }
}
