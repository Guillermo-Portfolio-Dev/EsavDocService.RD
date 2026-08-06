using EsavDa;
using System;

namespace EsavBr
{
    public class brHistorialPlanDocumento : brGenerico
    {
        public bool GuardarHistorial(string emisorId, string razonSocial, bool aceptoCobroDocumentos, string usuarioCreacion, int cantidadDocumentoEmitido)
        {
            bool status = false;
            try
            {
                using (conn)
                {
                    conn.Open();
                    status = new daHistorialPlan().Guardar(conn, emisorId, razonSocial, aceptoCobroDocumentos, usuarioCreacion, cantidadDocumentoEmitido);
                    conn.Dispose();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                _ = LogAsync("GuardarHistorialPlanDocumento", ex);
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open) conn.Close();
            }
            return status;
        }
    }
}
