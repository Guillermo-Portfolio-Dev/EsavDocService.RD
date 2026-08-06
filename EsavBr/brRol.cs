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
    public class brRol : brGenerico
    {
        public bool Guardar(beRol oRol)
        {
            string idRol;
            bool status = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    connConfig.Open();
                    status = new daRol().Guardar(connConfig, oRol, out idRol);
                    if (status)
                    {

                        if (oRol.lMenuEmisorRol != null)
                        {
                            if (oRol.Accion == 1)
                            {
                                status = new daRol().LimpiarMenuEmisorRol(connConfig, oRol.emisor_id, Convert.ToInt16(idRol));
                                foreach (var item in oRol.lMenuEmisorRol)
                                {
                                    item.emisor_id = oRol.emisor_id;
                                    item.id = Convert.ToInt16(idRol);
                                    item.Usuario = oRol.Usuario;
                                    item.Fecha = oRol.Fecha;
                                    status = new daRol().GuardarMenuEmisorRol(connConfig, item);
                                }
                            }
                            else
                            {
                                status = new daRol().LimpiarMenuEmisorRol(connConfig, oRol.emisor_id, (short)oRol.rol_id);
                                foreach (var item in oRol.lMenuEmisorRol)
                                {
                                    item.emisor_id = oRol.emisor_id;
                                    item.id = (short)oRol.rol_id;
                                    item.Usuario = oRol.Usuario;
                                    item.Fecha = oRol.Fecha;
                                    status = new daRol().GuardarMenuEmisorRol(connConfig, item);
                                }
                            }
                        }
                    }
                    if (status) scope.Complete();
                    connConfig.Dispose();
                    connConfig.Close();
                }
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("RolGuardar", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return status;
        }
        public bool EliminarMenuEmisorRol(string idEmisor, short rol_id)
        {
            bool status = false;
            try
            {
                connConfig.Open();
                status = new daRol().EliminarMenuEmisorRol(connConfig, idEmisor, rol_id);
                connConfig.Dispose();
                connConfig.Close();
            }
            catch (Exception ex)
            {
                _ = LogAsync("EliminarMenuEmisor_Rol", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return status;
        }
    }
}
