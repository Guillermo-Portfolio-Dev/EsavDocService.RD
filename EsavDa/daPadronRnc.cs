using EsavBe;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace EsavDa
{
    public class daPadronRnc
    {
        public async Task<bePadronRnc> fObtener(SqlConnection conn, String Id)
        {
            bePadronRnc padron = new bePadronRnc();
            using (SqlCommand oCommand = new SqlCommand("dbo.spPadronRncObtener", conn))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.Add("@Id", SqlDbType.VarChar).Value = Id;
                using (SqlDataReader oDr = await oCommand.ExecuteReaderAsync(CommandBehavior.CloseConnection))
                {
                    padron.status = oDr.HasRows;
                    if (oDr.HasRows)
                    {
                        while (oDr.Read())
                        {
                            if (!DBNull.Value.Equals(oDr["Nombre"])) padron.RazonSocial = (String)oDr["Nombre"];
                        }
                    }
                }
            }
            return padron;
        }
    }
}
