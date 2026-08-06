using EsavBe;
using EsavDa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace EsavBr
{
    public class brAnulacion : brGenerico
    {
        public bool Guardar(beAnulacion anulacion, List<beDetalleAnulacion> lDetalle, out int Id_Anulados)
        {
            bool seGuardo = false;
            Id_Anulados = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    conn.Open();
                    seGuardo = new daAnulacion().Guardar(conn, anulacion, out Id_Anulados);
                    if (seGuardo)
                    {
                        if (lDetalle != null)
                        {
                            foreach (var item in lDetalle)
                            {
                                string numero = item.SecuenciaeNCFHasta.Substring(3, 10);
                                var correlativoActual = int.Parse(numero);
                                item.IdAnulacion = Id_Anulados;
                                item.RNCEmisor = anulacion.RNCEmisor;
                                item.FechaAnulacion = anulacion.FechaAnulacion;
                                item.SedeId = anulacion.SedeId;
                                seGuardo = new daAnulacionDetalle().Guardar(conn, item, correlativoActual);
                            }
                        }
                    }
                    if (seGuardo) scope.Complete();
                    conn.Dispose();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                seGuardo = false;
                Id_Anulados = 0;
                _ = LogAsync("Guardar_Anulacion", ex, this.GetType().ToString());
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open) conn.Close();
            }
            return seGuardo;
        }
    }
}
