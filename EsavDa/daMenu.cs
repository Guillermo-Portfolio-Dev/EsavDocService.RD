using EsavBe;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace EsavDa
{
    public class daMenu
    {
        public List<beMenu> Listar(SqlConnection conn, string idEmisor)
        {
            List<beMenu> lMenu = new List<beMenu>();
            try
            {
                using (SqlCommand cmd = new SqlCommand("dbo.spMenuEmisorLista", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 60;
                    cmd.Parameters.AddWithValue("@emisor_id", idEmisor);

                    using (SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                    {
                        if (dr.HasRows)
                        {
                            beMenu eMenu = null;
                            while (dr.Read())
                            {
                                eMenu = new beMenu();
                                eMenu.id = DBNull.Value.Equals(dr["id"]) ? (short)0 : (short)dr["id"];
                                eMenu.menu_id = DBNull.Value.Equals(dr["menu_id"]) ? (short)0 : (short)dr["menu_id"];
                                eMenu.name = DBNull.Value.Equals(dr["name"]) ? "" : (string)dr["name"];
                                eMenu.url = DBNull.Value.Equals(dr["url"]) ? "" : (string)dr["url"];
                                eMenu.orden = DBNull.Value.Equals(dr["orden"]) ? (byte)0 : (byte)dr["orden"];
                                eMenu.icono = DBNull.Value.Equals(dr["icono"]) ? "" : (string)dr["icono"];
                                lMenu.Add(eMenu);
                            }
                        }
                        dr.Close();
                    }
                    cmd.Dispose();
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lMenu;
        }
    }
}
