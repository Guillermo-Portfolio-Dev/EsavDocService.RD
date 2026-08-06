using EsavBe;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace EsavDa
{
    public class daRComprasDetalle
    {
        public async Task<bool> Save(SqlConnection cnn, beRComprasDetalle Detalle)
        {
            bool status = false;

            using (SqlCommand cmd = new SqlCommand("spTransaccion_Reporte_EsavcomprasDetalle_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@emisor_id", Detalle.emisor_id ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@serie_id", Detalle.serie_id ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@numero", Detalle.numero);
                cmd.Parameters.AddWithValue("@cat01_id", Detalle.cat01_id ?? "M");
                cmd.Parameters.AddWithValue("@item", Detalle.item);
                cmd.Parameters.AddWithValue("@cat07_id", Detalle.cat07_id ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@cat23_id", Detalle.cat23_id ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@montoITBISRetenido", Detalle.montoITBISRetenido);
                cmd.Parameters.AddWithValue("@montoRetencionRenta", Detalle.montoRetencionRenta);
                cmd.Parameters.AddWithValue("@nombreItem", Detalle.nombreItem ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@cat62_id", Detalle.cat62_id ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@descripcionAdicional", Detalle.descripcionAdicional ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@cantidad", Detalle.cantidad);
                cmd.Parameters.AddWithValue("@cat03_id", Detalle.cat03_id ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@cantidadReferencial", Detalle.cantidadReferencial);
                cmd.Parameters.AddWithValue("@cat03_idReferencial", Detalle.cat03_idReferencial ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@gradosAlcohol", Detalle.gradosAlcohol);
                cmd.Parameters.AddWithValue("@cantidadMililitros", Detalle.cantidadMililitros);
                cmd.Parameters.AddWithValue("@precioUnitarioReferencia", Detalle.precioUnitarioReferencia);

                // ✅ Validar fechas
                if (Detalle.fechaElaboracion >= new DateTime(1753, 1, 1))
                    cmd.Parameters.AddWithValue("@fechaElaboracion", Detalle.fechaElaboracion);
                else
                    cmd.Parameters.AddWithValue("@fechaElaboracion", DBNull.Value);

                if (Detalle.fechaVencimiento >= new DateTime(1753, 1, 1))
                    cmd.Parameters.AddWithValue("@fechaVencimiento", Detalle.fechaVencimiento);
                else
                    cmd.Parameters.AddWithValue("@fechaVencimiento", DBNull.Value);

                cmd.Parameters.AddWithValue("@precioUnitario", Detalle.precioUnitario);
                cmd.Parameters.AddWithValue("@montoDescuento", Detalle.montoDescuento);
                cmd.Parameters.AddWithValue("@montoRecargo", Detalle.montoRecargo);
                cmd.Parameters.AddWithValue("@cat02_id", Detalle.cat02_id ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@monto", Detalle.monto);

                try
                {
                    int filasAfectadas = await cmd.ExecuteNonQueryAsync();
                    status = filasAfectadas != -1;
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("Error SQL: " + ex.Message);
                    Console.WriteLine("Código: " + ex.Number);
                    Console.WriteLine("Procedimiento: " + ex.Procedure);
                    Console.WriteLine("Línea: " + ex.LineNumber);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error general: " + ex.Message);
                }
            }

            return status;
        }
    }
}
