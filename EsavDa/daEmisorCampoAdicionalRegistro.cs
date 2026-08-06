using EsavBe;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EsavDa
{
    public class daEmisorCampoAdicionalRegistro
    {
        
        public bool Guardar(SqlConnection con,beEmisorCampoAdicionalRegistro oFactura)
        {

            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_EmisorCampoAdicionalRegistro_Guardar", con))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (oFactura.IdEmisor != null) oCommand.Parameters.AddWithValue("@Emis_IdEmisor", oFactura.IdEmisor);
                if (oFactura.IdCampoAdicional != null) oCommand.Parameters.AddWithValue("@CAdi_IdCampoAdicional", oFactura.IdCampoAdicional);
                if (oFactura.Ca01_Id != null) oCommand.Parameters.AddWithValue("@Ca01_Id", oFactura.Ca01_Id);
                if (oFactura.Serie != null) oCommand.Parameters.AddWithValue("@ECAR_Serie", oFactura.Serie);
                if (oFactura.Numero != 0) oCommand.Parameters.AddWithValue("@ECAR_Numero", oFactura.Numero);
                if (oFactura.Index != 0) oCommand.Parameters.AddWithValue("@ECAR_Index", oFactura.Index);
                if (oFactura.Titulo != null) oCommand.Parameters.AddWithValue("@ECAR_Titulo", oFactura.Titulo);
                if (oFactura.Valor != null) oCommand.Parameters.AddWithValue("@ECAR_Valor", oFactura.Valor);
                oCommand.Parameters.AddWithValue("@ECAR_EnRepresentacionImpresa", oFactura.EnRepresentacionImpresa);
                oCommand.Parameters.AddWithValue("@ECAR_EnXML", oFactura.EnXML);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
