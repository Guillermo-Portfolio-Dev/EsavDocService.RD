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
    public class daDocumentoCobranzaDetalle
    {
        public bool Guardar(SqlConnection cnn, beDocumentoCobranzaDetalle Detalle)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("spTransaccion_DocumentoCobranzaDetalle_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", Detalle.emisor_id);
                cmd.Parameters.AddWithValue("@serie_id", Detalle.serie_id);
                cmd.Parameters.AddWithValue("@numero", Detalle.numero);
                cmd.Parameters.AddWithValue("@cat01_id", Detalle.cat01_id);
                cmd.Parameters.AddWithValue("@item", Detalle.item);
                cmd.Parameters.AddWithValue("@cat07_id", Detalle.cat07_id);
                cmd.Parameters.AddWithValue("@cat23_id", Detalle.cat23_id);
                cmd.Parameters.AddWithValue("@montoITBISRetenido", Detalle.montoITBISRetenido);
                cmd.Parameters.AddWithValue("@montoRetencionRenta", Detalle.montoRetencionRenta);
                cmd.Parameters.AddWithValue("@nombreItem", Detalle.nombreItem);
                cmd.Parameters.AddWithValue("@cat62_id", Detalle.cat62_id);
                cmd.Parameters.AddWithValue("@descripcionAdicional", Detalle.descripcionAdicional);
                cmd.Parameters.AddWithValue("@cantidad", Detalle.cantidad);
                cmd.Parameters.AddWithValue("@cat03_id", Detalle.cat03_id);
                cmd.Parameters.AddWithValue("@cantidadReferencial", Detalle.cantidadReferencial);
                cmd.Parameters.AddWithValue("@cat03_idReferencial", Detalle.cat03_idReferencial);
                cmd.Parameters.AddWithValue("@gradosAlcohol", Detalle.gradosAlcohol);
                cmd.Parameters.AddWithValue("@cantidadMililitros", Detalle.cantidadMililitros);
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
        public bool GuardarImpuestoAdicional(SqlConnection cnn, beDocumentoCobranzaDetalleImpuestoAdicional DetalleIA)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("spTransaccion_DocumentoCobranzaDetalleImpuestoAdicional_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", DetalleIA.emisor_id);
                cmd.Parameters.AddWithValue("@serie_id", DetalleIA.serie_id);
                cmd.Parameters.AddWithValue("@numero", DetalleIA.numero);
                cmd.Parameters.AddWithValue("@cat01_id", DetalleIA.cat01_id);
                cmd.Parameters.AddWithValue("@item", DetalleIA.item);
                cmd.Parameters.AddWithValue("@cat05_id", DetalleIA.cat05_id);
                cmd.Parameters.AddWithValue("@Fact_ISCEspecifico", DetalleIA.Fact_ISCEspecifico);
                cmd.Parameters.AddWithValue("@Fact_ISCAdValorem", DetalleIA.Fact_ISCAdValorem);

                int filasAfectadas = cmd.ExecuteNonQuery();
                if (filasAfectadas != -1) status = true;
            }
            return status;
        }
    }
}
