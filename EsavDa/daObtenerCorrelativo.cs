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
    public class daObtenerCorrelativo
    {
        public bool Obtener(SqlConnection conn,beComanda comanda, out int outNumero)
        {
            bool status = false;
            outNumero = 0;
            using (SqlCommand cmd = new SqlCommand("spObtener_Correlativo", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add("@serie_id", SqlDbType.VarChar).Value = comanda.serie_id;
                cmd.Parameters.Add("@numero", SqlDbType.VarChar).Value = outNumero;
                cmd.Parameters.Add("@emisor_id", SqlDbType.VarChar).Value = comanda.emisor_id;
                cmd.Parameters.Add("@sede_id ", SqlDbType.VarChar).Value = comanda.sede_id;
                cmd.Parameters.Add("@correlativoFinal", SqlDbType.VarChar).Value = comanda.correlativoFinal;
                cmd.Parameters.Add("@cat01_id", SqlDbType.VarChar).Value = comanda.cat01_id;
                cmd.Parameters.Add("@created_by", SqlDbType.VarChar).Value = comanda.created_by;

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    if (filasAfectadas != -1)
                    {
                        outNumero = (int)cmd.Parameters["@numero"].Value;
                        status = true;
                    }                                
            }
            return status;
        }
    }
}
