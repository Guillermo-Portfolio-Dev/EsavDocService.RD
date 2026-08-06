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
    public class daConduceDocumentoRelacionado
    {
        public bool Guardar(SqlConnection oConnection, ConduceDocumentoRelacionado oConduceDocumentoRelacionado)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_ConduceDocumentoRelacionado_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                if (oConduceDocumentoRelacionado.rucEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oConduceDocumentoRelacionado.rucEmisor);
                if (oConduceDocumentoRelacionado.serie != null) oCommand.Parameters.AddWithValue("@Serie", oConduceDocumentoRelacionado.serie);
                if (oConduceDocumentoRelacionado.numero != null) oCommand.Parameters.AddWithValue("@Numero", oConduceDocumentoRelacionado.numero);
                if (oConduceDocumentoRelacionado.itemDocRel != 0) oCommand.Parameters.AddWithValue("@GRDR_Index", oConduceDocumentoRelacionado.itemDocRel);
                if (oConduceDocumentoRelacionado.idDocRel != null) oCommand.Parameters.AddWithValue("@Ca01_IdDocumentoRelacionado", oConduceDocumentoRelacionado.idDocRel);
                if (oConduceDocumentoRelacionado.nroDocRel != null) oCommand.Parameters.AddWithValue("@GRDR_NroDocumentoRelacionado", oConduceDocumentoRelacionado.nroDocRel);
                if (oConduceDocumentoRelacionado.DescripcionRel != null) oCommand.Parameters.AddWithValue("@GRDR_DocumentoDescripcion", oConduceDocumentoRelacionado.DescripcionRel);
                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }
    }
}
