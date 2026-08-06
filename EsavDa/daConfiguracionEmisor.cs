using EsavBe;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EsavDa
{
    public class daConfiguracionEmisor
    {
        public bool Guardar(SqlConnection conn, beConfiguracionEmisor oConfiguracion)
        {
            bool MensajeTransaccion = false;
            using (SqlCommand oCommand = new SqlCommand("dbo.spConfiguracionSucursal_Guardar", conn))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Emis_IdEmisor", oConfiguracion.IdEmisor);
                oCommand.Parameters.AddWithValue("@FRIm_IdFormatoRepresentacionImpresaDefault", oConfiguracion.IdFormatoRepresentacionImpresaDefault);
                oCommand.Parameters.AddWithValue("@CSuc_VistaPdf", oConfiguracion.VistaPdf);
                oCommand.Parameters.AddWithValue("@CSuc_EstiloCss", oConfiguracion.EstiloCss);
                oCommand.Parameters.AddWithValue("@CSuc_ColorCss", oConfiguracion.ColorCss);
                oCommand.Parameters.AddWithValue("@CSuc_NombreFuncionDll", oConfiguracion.NombreFuncionDll);
                oCommand.Parameters.AddWithValue("@Ca02_IdDefault", oConfiguracion.Ca02_IdDefault);
                oCommand.Parameters.AddWithValue("@CSuc_TipoProducto", oConfiguracion.TipoProducto);
                oCommand.Parameters.AddWithValue("@Ca03_IdDefault", oConfiguracion.Ca03_IdDefault);
                oCommand.Parameters.AddWithValue("@CSuc_CantidadDecimal", oConfiguracion.CantidadDecimal);
                oCommand.Parameters.AddWithValue("@CSuc_CantidadDecimalDetalle", oConfiguracion.CantidadDecimalDetalle);
                oCommand.Parameters.AddWithValue("@CSuc_ComentarioLegal", oConfiguracion.ComentarioLegal);
                oCommand.Parameters.AddWithValue("@CSuc_Anotacion", oConfiguracion.Anotacion);
                oCommand.Parameters.AddWithValue("@CSuc_Usuario", oConfiguracion.Usuario);
                oCommand.Parameters.AddWithValue("@CSuc_Ip", oConfiguracion.Ip);
                oCommand.Parameters.AddWithValue("@CSuc_MontoDescripcion", oConfiguracion.CSuc_MontoDescripcion);
                if (oConfiguracion.IdSede != null) oCommand.Parameters.AddWithValue("@sede_id", oConfiguracion.IdSede);
                oCommand.Parameters.AddWithValue("@CSuc_EmisionFacil", oConfiguracion.CSuc_EmisionFacil);
                //oCommand.Parameters.AddWithValue("@CSuc_EsavPAy", oConfiguracion.CSuc_EsavPAy);/*SOLO EN DEMO*/
                oCommand.Parameters.AddWithValue("@CSuc_MontoPesos", oConfiguracion.CSuc_MontoPesos);

                int FilaAfectadas = oCommand.ExecuteNonQuery();
                if (FilaAfectadas != -1) MensajeTransaccion = true;
            }
            return MensajeTransaccion;
        }
        public bool ActualizarPasswordDescuentos(SqlConnection cnn, beConfiguracionEmisor config, byte[] password)
        {
            bool status = false;
            using (SqlCommand oCommand = new SqlCommand("dbo.spConfiguracionSucursal_ActualizarPasswordDescuentos", cnn))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@emisor_Id", config.IdEmisor);
                oCommand.Parameters.AddWithValue("@sede_id", config.IdSede);
                oCommand.Parameters.AddWithValue("@usuario_modificacion", config.Usuario);
                oCommand.Parameters.AddWithValue("@indicador_rest_Descuento", config.CSuc_RestrDescuento);
                oCommand.Parameters.AddWithValue("@password", password);

                int FilaAfectadas = oCommand.ExecuteNonQuery();
                status = (FilaAfectadas != -1);
            }
            return status;
        }
        public bool ValidarPasswordDescuento(SqlConnection cnn, string emisorId, string sedeId, byte[] password)
        {
            bool esValida = false;
            try
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.spConfiguracionSucursal_ValidarPasswordDescuento", cnn))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@emisor_Id", emisorId);
                    oCommand.Parameters.AddWithValue("@sede_id", sedeId);
                    oCommand.Parameters.Add("@password", SqlDbType.Binary, 16).Value =
                        (password != null) ? (object)password : DBNull.Value;

                    object resultado = oCommand.ExecuteScalar();
                    esValida = (resultado != null && Convert.ToInt32(resultado) == 1);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            return esValida;
        }
    }
}
