using EsavBe;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EsavDa
{
    public class daSerie
    {
        public bool Guardar(SqlConnection cnn, SqlTransaction trx, beSerie oSerie)
        {
            bool seGuardo = false;

            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_Serie_Guardar", cnn, trx))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Accion", oSerie.Accion);
                cmd.Parameters.AddWithValue("@id", oSerie.id_serie);
                cmd.Parameters.AddWithValue("@emisor_id", oSerie.emisor_id);
                cmd.Parameters.AddWithValue("@cat01_id", oSerie.cat01_id);
                cmd.Parameters.AddWithValue("@cat01_idRef", oSerie.cat01_idRef);
                cmd.Parameters.AddWithValue("@EsPrimeraSede", oSerie.EsPrimeraSede);

                if (oSerie.correlativoInicial > 0)
                    cmd.Parameters.AddWithValue("@correlativoInicial", oSerie.correlativoInicial);

                //if (oSerie.correlativoActual > 0)
                cmd.Parameters.AddWithValue("@correlativoActual", oSerie.correlativoActual);

                //if (oSerie.correlativoFinal > 0)
                    cmd.Parameters.AddWithValue("@correlativoFinal", oSerie.correlativoFinal);

                if (oSerie.fechaVencSecuencia != DateTime.MinValue)
                    cmd.Parameters.AddWithValue("@fechaVencSecuencia", oSerie.fechaVencSecuencia);

                cmd.Parameters.AddWithValue("@Usuario", oSerie.Usuario);

                cmd.Parameters.AddWithValue("@sede_id", oSerie.sede_id[0]);

                if (oSerie.Fecha != null)
                    cmd.Parameters.AddWithValue("@Fecha", oSerie.Fecha);

                if (!string.IsNullOrEmpty(oSerie.FRIm_IdFormatoRepresentacionImpresaDefault))
                    cmd.Parameters.AddWithValue("@FRIm_IdFormatoRepresentacionImpresaDefault", oSerie.FRIm_IdFormatoRepresentacionImpresaDefault);

                if (!string.IsNullOrEmpty(oSerie.CSuc_EstiloCss))
                    cmd.Parameters.AddWithValue("@CSuc_EstiloCss", oSerie.CSuc_EstiloCss);

                if (!string.IsNullOrEmpty(oSerie.CSuc_ColorCss))
                    cmd.Parameters.AddWithValue("@CSuc_ColorCss", oSerie.CSuc_ColorCss);

                if (!string.IsNullOrEmpty(oSerie.CSuc_NombreFuncionDll))
                    cmd.Parameters.AddWithValue("@CSuc_NombreFuncionDll", oSerie.CSuc_NombreFuncionDll);

                if (oSerie.NumeroItemsPaginacion > 0)
                    cmd.Parameters.AddWithValue("@Cant_Item", oSerie.NumeroItemsPaginacion);

                int filas = cmd.ExecuteNonQuery();
                seGuardo = filas > 0;
            }

            return seGuardo;
        }
        public bool GuardarSerieUsuario(SqlConnection cnn, beSerie oSerie)
        {
            bool seGuardo = false;

            foreach (var sede in oSerie.sede_id)
            {
                using (SqlCommand cmd = new SqlCommand("spTransaccion_SerieUsuario_Guardar", cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@serie_id", oSerie.id_serie);
                    cmd.Parameters.AddWithValue("@cat01_id", oSerie.cat01_id);
                    cmd.Parameters.AddWithValue("@cat01_idRef", oSerie.cat01_idRef ?? "");
                    cmd.Parameters.AddWithValue("@emisor_id", oSerie.emisor_id);
                    cmd.Parameters.AddWithValue("@usuario_id", oSerie.usuario.username);
                    cmd.Parameters.AddWithValue("@sede_id", sede);
                    cmd.Parameters.AddWithValue("@correlativoActual", oSerie.correlativoActual);
                    cmd.Parameters.AddWithValue("@correlativoFinal", oSerie.correlativoFinal);

                    int filas = cmd.ExecuteNonQuery();
                    if (filas != -1)
                        seGuardo = true;
                }
            }

            return seGuardo;
        }
        public bool LimpiarSerieUsuario(SqlConnection cnn, string emisor_id, string username)
        {
            bool seGuardo = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_SerieUsuario_Limpiar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emisor_id", emisor_id);
                cmd.Parameters.AddWithValue("@usuario_id", username);

                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) seGuardo = true;

            }
            return seGuardo;
        }
    }
}
