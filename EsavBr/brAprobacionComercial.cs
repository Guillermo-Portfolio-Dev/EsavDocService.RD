using EsavBe;
using EsavDa;
using System;
using System.Collections.Generic;

namespace EsavBr
{
    public class brAprobacionComercial : brGenerico
    {
        public bool Guardar(List<beAprobacionComercial> lAC)
        {
            bool seGuardo = false;
            try
            {
                if (lAC != null)
                {
                    conn.Open();
                    foreach (var item in lAC)
                    {
                        string serie = item.eCF.Substring(0, 3);
                        string numero = item.eCF.Substring(3, 10);
                        var numeroParseado = int.Parse(numero);

                        seGuardo = new daAprobacionComercial().Guardar(conn, item.Comprador_id, serie, numeroParseado, item.estado, item.MotivoRechazo);
                        if (seGuardo)
                        {
                            _ = EnviarCola($"web-dgii-aprobacion-comercial", $"{item.Emisor_id}|{item.eCF}|{item.FechaEmision}|{item.MontoTotal}|{item.Comprador_id}|{item.estado}|{item.MotivoRechazo}");
                        }
                    }
                    conn.Dispose();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                _ = LogAsync("AprobacionComercial_Guardar", ex, this.GetType().ToString());
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open) conn.Close();
            }
            return seGuardo;
        }
    }
}
