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
    public class daAnulacion
    {
        public bool Guardar(SqlConnection cnn, beAnulacion eAnulacion, out int outId)
        {
            bool status = false;
            outId = 0;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_Anulados_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@sede_id", eAnulacion.SedeId);
                cmd.Parameters.AddWithValue("@emisor_id", eAnulacion.RNCEmisor);
                cmd.Parameters.AddWithValue("@version", eAnulacion.Version);
                cmd.Parameters.AddWithValue("@Cantidad_Anulados", eAnulacion.CantidadeNCFAnulados);
                if (eAnulacion.FechaAnulacion != DateTime.MinValue) cmd.Parameters.AddWithValue("@Fecha_Anulacion", eAnulacion.FechaAnulacion);
                cmd.Parameters.AddWithValue("@created_by", eAnulacion.Usuario);

                cmd.Parameters.AddWithValue("@ID_Anulados", eAnulacion.IdAnulacion).Direction = ParameterDirection.Output;

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1)
                {
                    outId = (int)cmd.Parameters["@ID_Anulados"].Value;
                    status = true;
                }
            }
            return status;
        }
    }
}
