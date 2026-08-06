using EsavBe;
using EsavDa;
using System;

namespace EsavBr
{
    public class brGestionar : brGenerico
    {
        public bool GestionarBancoCaja(beBancoCaja bancoCaja, int accion)
        {
            bool status = false;

            try
            {
                using (connConfig)
                {
                    connConfig.Open();
                    status = new daGestionar().GestionarBancoCaja(connConfig, bancoCaja, accion);
                    connConfig.Dispose();
                    connConfig.Close();
                }
            }
            catch (Exception ex)
            {
                _ = LogAsync("GestionarBancoCaja", ex);
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }

            return status;
        }
        public bool GestionarActivos(beActivos activos, int accion)
        {
            bool status = false;

            try
            {
                using (connConfig)
                {
                    connConfig.Open();
                    status = new daGestionar().GestionarActivos(connConfig, activos, accion);
                    connConfig.Dispose();
                    connConfig.Close();
                }
            }
            catch (Exception ex)
            {
                _ = LogAsync("GestionarActivos", ex);
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }

            return status;
        }
    }
}
