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
    public class daConduceVehiculo
    {
        public bool Guardar(SqlConnection oConnection, ConduceVehiculo oConduceVehiculo)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_ConduceVehiculo_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                if (oConduceVehiculo.rucEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oConduceVehiculo.rucEmisor);
                if (oConduceVehiculo.serie != null) oCommand.Parameters.AddWithValue("@Serie", oConduceVehiculo.serie);
                if (oConduceVehiculo.numero != null) oCommand.Parameters.AddWithValue("@Numero", oConduceVehiculo.numero);
                if (oConduceVehiculo.itemVehiculo != 0) oCommand.Parameters.AddWithValue("@Ve_Index", oConduceVehiculo.itemVehiculo);
                if (oConduceVehiculo.nroPlaca != null) oCommand.Parameters.AddWithValue("@Ve_NroPlaca", oConduceVehiculo.nroPlaca);
                if (oConduceVehiculo.marcaAuto != null) oCommand.Parameters.AddWithValue("@Ve_MarcaAuto", oConduceVehiculo.marcaAuto);
                oCommand.Parameters.AddWithValue("@Ve_Principal", oConduceVehiculo.Principal);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }
    }
}
