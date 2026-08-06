using EsavBe;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EsavDa
{
    public class daGestionar
    {
        public bool GestionarBancoCaja(SqlConnection cn, beBancoCaja bancoCaja, int accion)
        {
            bool transaccion = false;
            using (SqlCommand cmd = new SqlCommand("sp_BancoCaja_CRUD", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = accion;

                if (!string.IsNullOrEmpty(bancoCaja.Banc_Id))
                    cmd.Parameters.Add("@Banc_Id", SqlDbType.VarChar, 10).Value = bancoCaja.Banc_Id;

                cmd.Parameters.Add("@Banc_TipoCuenta", SqlDbType.VarChar, 50).Value = bancoCaja.Banc_TipoCuenta ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Banc_Moneda", SqlDbType.VarChar, 50).Value = bancoCaja.Banc_Moneda ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Banc_NumeroCuenta", SqlDbType.VarChar, 50).Value = bancoCaja.Banc_NumeroCuenta ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Banc_NombreCuenta", SqlDbType.VarChar, 50).Value = bancoCaja.Banc_NombreCuenta ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Banc_SaldoInicial", SqlDbType.Decimal).Value = bancoCaja.Banc_SaldoInicial;

                if (bancoCaja.Banc_FechaSaldoInicial != DateTime.MinValue)
                    cmd.Parameters.Add("@Banc_FechaSaldoInicial", SqlDbType.Date).Value = bancoCaja.Banc_FechaSaldoInicial;
                else
                    cmd.Parameters.Add("@Banc_FechaSaldoInicial", SqlDbType.Date).Value = DBNull.Value;

                cmd.Parameters.Add("@Banc_Descripcion", SqlDbType.VarChar, 200).Value = bancoCaja.Banc_Descripcion ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Banc_IdEmisor", SqlDbType.VarChar, 11).Value = bancoCaja.Banc_IdEmisor ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Banc_EsCuentaPrincipal", SqlDbType.Bit).Value = bancoCaja.Banc_EsCuentaPrincipal;

                int filas = cmd.ExecuteNonQuery();
                transaccion = filas > 0;
            }

            return transaccion;
        }
        public bool GestionarActivos(SqlConnection cn, beActivos activos, int accion)
        {
            bool transaccion = false;

            using (SqlCommand cmd = new SqlCommand("sp_Activos_CRUD", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = accion;

                cmd.Parameters.Add("@Acti_Id", SqlDbType.VarChar, 10).Value = (object)activos.Acti_Id ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_Nombre", SqlDbType.VarChar, 250).Value = (object)activos.Acti_Nombre ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_EsTangible", SqlDbType.Bit).Value = activos.Acti_EsTangible;
                cmd.Parameters.Add("@Acti_Referencia", SqlDbType.VarChar, 500).Value = (object)activos.Acti_Referencia ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_Tipo", SqlDbType.VarChar, 250).Value = (object)activos.Acti_Tipo ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_FechaAdquisicion", SqlDbType.DateTime).Value = activos.Acti_FechaAdquisicion != DateTime.MinValue ? (object)activos.Acti_FechaAdquisicion : DBNull.Value;
                cmd.Parameters.Add("@Acti_Proveedor", SqlDbType.VarChar, 250).Value = (object)activos.Acti_Proveedor ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_CostoAdquisicion", SqlDbType.Decimal).Value = activos.Acti_CostoAdquisicion;
                cmd.Parameters.Add("@Acti_MonedaCostoAdquisicion", SqlDbType.VarChar, 3).Value = (object)activos.Acti_MonedaCostoAdquisicion ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_Cantidad", SqlDbType.VarChar, 100).Value = (object)activos.Acti_Cantidad ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_MontoTotalInversion", SqlDbType.Decimal).Value = activos.Acti_MontoTotalInversion;
                cmd.Parameters.Add("@Acti_MonedaMontoTotalInversion", SqlDbType.VarChar, 3).Value = (object)activos.Acti_MonedaMontoTotalInversion ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_CuentaContable", SqlDbType.VarChar, 250).Value = (object)activos.Acti_CuentaContable ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_CuentaDepreciacion", SqlDbType.VarChar, 250).Value = (object)activos.Acti_CuentaDepreciacion ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_CuentaContableGasto", SqlDbType.VarChar, 250).Value = (object)activos.Acti_CuentaContableGasto ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_ValorResidual", SqlDbType.Decimal).Value = activos.Acti_ValorResidual;
                cmd.Parameters.Add("@Acti_MonedaValorResidual", SqlDbType.VarChar, 3).Value = (object)activos.Acti_MonedaValorResidual ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_FechaInicioDepreciacion", SqlDbType.DateTime).Value = activos.Acti_FechaInicioDepreciacion != DateTime.MinValue ? (object)activos.Acti_FechaInicioDepreciacion : DBNull.Value;
                cmd.Parameters.Add("@Acti_MetodoDepreciacion", SqlDbType.VarChar, 250).Value = (object)activos.Acti_MetodoDepreciacion ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_PeriodoDepreciacion", SqlDbType.VarChar, 100).Value = (object)activos.Acti_PeriodoDepreciacion ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_FormaCalculo", SqlDbType.Bit).Value = activos.Acti_FormaCalculo;
                cmd.Parameters.Add("@Acti_VidaUtil", SqlDbType.VarChar, 10).Value = (object)activos.Acti_VidaUtil ?? DBNull.Value;
                cmd.Parameters.Add("@Acti_ContabilizarCreacion", SqlDbType.Bit).Value = activos.Acti_ContabilizarCreacion;
                cmd.Parameters.Add("@Acti_IdEmisor ", SqlDbType.VarChar).Value = activos.Acti_IdEmisor;

                int filas = cmd.ExecuteNonQuery();
                transaccion = filas > 0;
            }

            return transaccion;
        }
        public List<beBancoCaja> BancoCajaListar(SqlConnection cnn, string emisor)
        {
            List<beBancoCaja> ListBancoCaja = new List<beBancoCaja>();
            beBancoCaja beBanco = null;
            using (SqlCommand cmd = new SqlCommand("dbo.sp_BancoCaja_CRUD", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 60;
                cmd.Parameters.AddWithValue("@Accion", 4);
                cmd.Parameters.AddWithValue("@Banc_IdEmisor", emisor);
                using (SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            beBanco = new beBancoCaja();
                            beBanco.Banc_Id = DBNull.Value.Equals(dr["Banc_Id"]) ? "" : Convert.ToString(dr["Banc_Id"]);
                            beBanco.Banc_TipoCuenta = DBNull.Value.Equals(dr["Banc_TipoCuenta"]) ? "" : Convert.ToString(dr["Banc_TipoCuenta"]);
                            beBanco.Banc_Moneda = DBNull.Value.Equals(dr["Banc_Moneda"]) ? "" : Convert.ToString(dr["Banc_Moneda"]);
                            beBanco.Banc_NumeroCuenta = DBNull.Value.Equals(dr["Banc_NumeroCuenta"]) ? "" : Convert.ToString(dr["Banc_NumeroCuenta"]);
                            beBanco.Banc_NombreCuenta = DBNull.Value.Equals(dr["Banc_NombreCuenta"]) ? "" : Convert.ToString(dr["Banc_NombreCuenta"]);
                            beBanco.Banc_SaldoInicial = DBNull.Value.Equals(dr["Banc_SaldoInicial"]) ? 0 : Convert.ToDecimal(dr["Banc_SaldoInicial"]);
                            if (beBanco.Banc_FechaSaldoInicial != DateTime.MinValue)
                                cmd.Parameters.Add("@Banc_FechaSaldoInicial", SqlDbType.Date).Value = beBanco.Banc_FechaSaldoInicial;
                            else
                                cmd.Parameters.Add("@Banc_FechaSaldoInicial", SqlDbType.Date).Value = DBNull.Value;
                            beBanco.Banc_Descripcion = DBNull.Value.Equals(dr["Banc_Descripcion"]) ? "" : Convert.ToString(dr["Banc_Descripcion"]);
                            beBanco.Banc_EsCuentaPrincipal = DBNull.Value.Equals(dr["Banc_EsCuentaPrincipal"]) ? false : Convert.ToBoolean(dr["Banc_EsCuentaPrincipal"]);
                            ListBancoCaja.Add(beBanco);
                        }
                    }
                }
            }
            return ListBancoCaja;
        }

    }
}
