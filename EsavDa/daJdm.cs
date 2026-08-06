using System.Data;
using System.Data.SqlClient;

namespace EsavDa
{
    public class daJdm
    {
        public bool GuardarEstadoCobranzas(SqlConnection cnn, string RucCliente, short Estado, string Observacion)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spJDM_Actualizar_EstadoDeuda", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RncCliente", RucCliente);
                cmd.Parameters.AddWithValue("@Estado", Estado);
                if (!string.IsNullOrEmpty(Observacion)) cmd.Parameters.AddWithValue("@Observacion", Observacion);
                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) status = true;
            }
            return status;
        }
    }
}
