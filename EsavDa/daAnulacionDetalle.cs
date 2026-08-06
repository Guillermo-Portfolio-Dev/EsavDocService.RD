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
    public class daAnulacionDetalle
    {
        public bool Guardar(SqlConnection cnn, beDetalleAnulacion Detalle, int CorrelativoActual)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("spTransaccion_AnuladosDetalle_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID_NumeroLinea", Detalle.NoLinea);
                cmd.Parameters.AddWithValue("@ID_Anulados", Detalle.IdAnulacion);
                cmd.Parameters.AddWithValue("@emisor_id", Detalle.RNCEmisor);
                cmd.Parameters.AddWithValue("@cat01_id", Detalle.TipoeCF);
                cmd.Parameters.AddWithValue("@serie_id", Detalle.SerieId);
                cmd.Parameters.AddWithValue("@secuencia_Desde", Detalle.SecuenciaeNCFDesde);
                cmd.Parameters.AddWithValue("@secuencia_Hasta", Detalle.SecuenciaeNCFHasta);
                cmd.Parameters.AddWithValue("@Cantidad_Anulados", Detalle.CantidadeNCFAnulados);
                cmd.Parameters.AddWithValue("@correlativoActual", CorrelativoActual);
                cmd.Parameters.AddWithValue("@sede_id", Detalle.SedeId);
                cmd.Parameters.AddWithValue("@correlativoFinal", Detalle.CorrelativoFinal);
                if (Detalle.FechaAnulacion != DateTime.MinValue) cmd.Parameters.AddWithValue("@Fecha_Anulacion", Detalle.FechaAnulacion);

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1) status = true;
            }
            return status;
        }
    }
}
