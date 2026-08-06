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
    public class daExportacionDetalle
    {
        public bool Guardar(SqlConnection cnn, beExportacionDetalle Detalle)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("spTransaccion_ComprobanteExportacionDetalle_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", Detalle.emisor_id);
                cmd.Parameters.AddWithValue("@serie_id", Detalle.serie_id);
                cmd.Parameters.AddWithValue("@numero", Detalle.numero);
                cmd.Parameters.AddWithValue("@cat01_id", Detalle.cat01_id);
                cmd.Parameters.AddWithValue("@item", Detalle.item);
                cmd.Parameters.AddWithValue("@cat07_id", Detalle.cat07_id);
                cmd.Parameters.AddWithValue("@cat23_id", Detalle.cat23_id);
                cmd.Parameters.AddWithValue("@nombreItem", Detalle.nombreItem);
                cmd.Parameters.AddWithValue("@cat62_id", Detalle.cat62_id);
                cmd.Parameters.AddWithValue("@descripcionAdicional", Detalle.descripcionAdicional);
                cmd.Parameters.AddWithValue("@cantidad", Detalle.cantidad);
                cmd.Parameters.AddWithValue("@cat03_id", Detalle.cat03_id);
                cmd.Parameters.AddWithValue("@cantidadReferencial", Detalle.cantidadReferencial);
                cmd.Parameters.AddWithValue("@cat03_idReferencial", Detalle.cat03_idReferencial);
                cmd.Parameters.AddWithValue("@precioUnitarioReferencia", Detalle.precioUnitarioReferencia);
                if (Detalle.fechaElaboracion != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaElaboracion", Detalle.fechaElaboracion);
                if (Detalle.fechaVencimiento != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencimiento", Detalle.fechaVencimiento);
                cmd.Parameters.AddWithValue("@precioUnitario", Detalle.precioUnitario);
                cmd.Parameters.AddWithValue("@montoDescuento", Detalle.montoDescuento);
                cmd.Parameters.AddWithValue("@montoRecargo", Detalle.montoRecargo);
                cmd.Parameters.AddWithValue("@cat02_id", Detalle.cat02_id);
                cmd.Parameters.AddWithValue("@monto", Detalle.monto);

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1) status = true;
            }
            return status;
        }
        public bool GuardarCodigoItem(SqlConnection cnn, beExportacionDetalleCodigoItem DetallteCI)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("spTransaccion_ComprobanteExportacionDetalleCodigoItem_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", DetallteCI.emisor_id);
                cmd.Parameters.AddWithValue("@serie_id", DetallteCI.serie_id);
                cmd.Parameters.AddWithValue("@numero", DetallteCI.numero);
                cmd.Parameters.AddWithValue("@cat01_id", DetallteCI.cat01_id);
                cmd.Parameters.AddWithValue("@item", DetallteCI.item);
                cmd.Parameters.AddWithValue("@cat64_id", DetallteCI.cat64_id);
                cmd.Parameters.AddWithValue("@codigo", DetallteCI.codigo);

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1) status = true;
            }
            return status;
        }
        public bool GuardarSubDescuentoRecargo(SqlConnection cnn, beExportacionDetalleSubDescuentoRecargo DetalleSDR)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("spTransaccion_ComprobanteExportacionDetalleSubDescuentoRecargo_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", DetalleSDR.emisor_id);
                cmd.Parameters.AddWithValue("@serie_id", DetalleSDR.serie_id);
                cmd.Parameters.AddWithValue("@numero", DetalleSDR.numero);
                cmd.Parameters.AddWithValue("@cat01_id", DetalleSDR.cat01_id);
                cmd.Parameters.AddWithValue("@cat63_id", DetalleSDR.cat63_id);
                cmd.Parameters.AddWithValue("@item", DetalleSDR.item);
                cmd.Parameters.AddWithValue("@tipo", DetalleSDR.tipo);
                cmd.Parameters.AddWithValue("@porcentaje", DetalleSDR.porcentaje);
                cmd.Parameters.AddWithValue("@monto", DetalleSDR.monto);

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1) status = true;
            }
            return status;
        }
    }
}
