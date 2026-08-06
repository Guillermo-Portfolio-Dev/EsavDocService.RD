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
    public class daConduceConductor
    {
        public bool Guardar(SqlConnection oConnection, ConduceConductor oConduceConductor)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("uspTransaccion_ConduceConductor_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                if (oConduceConductor.rucEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oConduceConductor.rucEmisor);
                if (oConduceConductor.serie != null) oCommand.Parameters.AddWithValue("@Serie", oConduceConductor.serie);
                if (oConduceConductor.numero != null) oCommand.Parameters.AddWithValue("@Numero", oConduceConductor.numero);
                if (oConduceConductor.itemConductor != 0) oCommand.Parameters.AddWithValue("@Co_Index", oConduceConductor.itemConductor);
                if (oConduceConductor.tipoDocConductor != null) oCommand.Parameters.AddWithValue("@Ca06_IdConductor", oConduceConductor.tipoDocConductor);
                if (oConduceConductor.tipoConductor != null) oCommand.Parameters.AddWithValue("@Co_TipoConductor", oConduceConductor.tipoConductor);
                if (oConduceConductor.licenciaConductor != null) oCommand.Parameters.AddWithValue("@Co_LicenciaConducir", oConduceConductor.licenciaConductor);
                if (oConduceConductor.nombresConductor != null) oCommand.Parameters.AddWithValue("@Co_NombresConductor", oConduceConductor.nombresConductor);
                if (oConduceConductor.apellidosConductor != null) oCommand.Parameters.AddWithValue("@Co_ApellidosConductor", oConduceConductor.apellidosConductor);
                if (oConduceConductor.nroDocConductor != null) oCommand.Parameters.AddWithValue("@Co_NroDocumentoIdentidad", oConduceConductor.nroDocConductor);


                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }
    }
}
