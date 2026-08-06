using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavDa
{
    public class daAprobacionComercial
    {
        public bool Guardar(SqlConnection conn, string Comprador_id, string Serie, int Numero, int estadoACECF, string MotivoRechazo)
        {
            bool seGuardo = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_EstadoAprobacionComercial_Guardar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@comprador_id", Comprador_id);
                cmd.Parameters.AddWithValue("@cat01_IdReferencia", "");
                cmd.Parameters.AddWithValue("@serie_id", Serie);
                cmd.Parameters.AddWithValue("@numero", Numero);
                cmd.Parameters.AddWithValue("@estadoACECF", estadoACECF);
                cmd.Parameters.AddWithValue("@MotivoRechazo", MotivoRechazo);


                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) seGuardo = true;

            }
            return seGuardo;
        }
    }
}
