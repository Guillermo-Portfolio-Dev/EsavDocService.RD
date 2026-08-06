using System.Data;
using System.Data.SqlClient;

namespace EsavDa
{
    public class daStockDocumentoEmitidos
    {
        public bool UpdateStockDocumentoEmitido(SqlConnection oConnection, string IdEmisor)
        {
            bool TransaccionCorrecta = false;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_DescontarCantidadDocumentos", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@p_IdEmisor", IdEmisor);

                int FilaAfectadas = oCommand.ExecuteNonQuery();
                if (FilaAfectadas != -1) TransaccionCorrecta = true;
            }
            return TransaccionCorrecta;
        }
    }
}
