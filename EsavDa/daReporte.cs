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
    public class daReporte
    {
        //public List<beReporteCierreTurno> ListaReporteCierreTurno(SqlConnection oConnection, string IdEmisor, string IdUsuario)
        //{
        //    List<beReporteCierreTurno> lReporte = new List<beReporteCierreTurno>();

        //    using (SqlCommand oCommand = new SqlCommand("dbo.uspReporte_CierreTurno_Listar", oConnection))
        //    {
        //        oCommand.CommandType = CommandType.StoredProcedure;
        //        oCommand.CommandTimeout = 600;
        //        oCommand.Parameters.AddWithValue("@IdEmisor", IdEmisor);
        //        oCommand.Parameters.AddWithValue("@IdUsuario", IdUsuario);
        //        SqlDataReader odr = oCommand.ExecuteReader();

        //        if (odr.HasRows)
        //        {
        //            while (odr.Read())
        //            {
        //                beReporteCierreTurno eReporte = new beReporteCierreTurno();
        //                eReporte.Producto = DBNull.Value.Equals(odr["Producto"]) ? "" : (string)odr["Producto"];
        //                eReporte.Cantidad = DBNull.Value.Equals(odr["Cantidad"]) ? 0M : (decimal)odr["Cantidad"];
        //                eReporte.PrecioTotal = DBNull.Value.Equals(odr["PrecioTotal"]) ? 0M : (decimal)odr["PrecioTotal"];

        //                eReporte.FechaInicio = DBNull.Value.Equals(odr["FInicio"]) ? "" : ((DateTime)odr["FInicio"]).ToString("dd/MM/yyyy HH:mm:ss");
        //                eReporte.FechaCierre = DBNull.Value.Equals(odr["FCierre"]) ? "" : ((DateTime)odr["FCierre"]).ToString("dd/MM/yyyy HH:mm:ss");
        //                lReporte.Add(eReporte);
        //            }
        //        }
        //    }
        //    return lReporte;
        //}
    }
}
