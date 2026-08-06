using EsavBe;
using EsavDa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBr
{
    public class brConfiguracionEmisor : brGenerico
    {
        public bool Guardar(beConfiguracionEmisor oConfiguracionEmisor)
        {
            bool status = false;
            try
            {
                using (connConfig)
                {
                    connConfig.Open();
                    status = new daConfiguracionEmisor().Guardar(connConfig, oConfiguracionEmisor);
                    connConfig.Dispose();
                    connConfig.Close();
                }

            }
            catch (Exception ex)
            {
                _ = LogAsync("ConfiguracionEmisor_Guardar", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }

            return status;
        }

        public bool ActualizarPasswordDescuentos(beConfiguracionEmisor config)
        {
            bool status = false;
            byte[] password = null;
            try
            {
                using (connConfig)
                {
                    password = string.IsNullOrEmpty(config.CSuc_PasswordDescuento)
                        ? null
                        : getSha512Hash(config.CSuc_PasswordDescuento);

                    connConfig.Open();
                    status = new daConfiguracionEmisor().ActualizarPasswordDescuentos(connConfig, config, password);
                }
            }
            catch (Exception ex)
            {
                _ = LogAsync($"ActualizarPasswordDescuentos", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open)
                    connConfig.Close();
            }
            return status;
        }
        public bool ValidarPasswordDescuento(string emisorId, string sedeId, string password)
        {
            bool status = false;
            byte[] pass = null;
            try
            {
                using (connConfig)
                {
                    pass = getSha512Hash(password);
                    connConfig.Open();
                    status = new daConfiguracionEmisor().ValidarPasswordDescuento(connConfig, emisorId, sedeId, pass);
                }
            }
            catch (Exception ex)
            {
                _ = LogAsync($"ValidarPasswordDescuento", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open)
                    connConfig.Close();
            }
            return status;
        }


    }
}
