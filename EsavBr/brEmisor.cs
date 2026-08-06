using EsavBe;
using EsavDa;
using System;
using System.Threading.Tasks;

namespace EsavBr
{
    public class brEmisor : brGenerico
    {
        public bool Guardar(beEmisor oEmisor)
        {
            bool status = false;

            try
            {
                //using (TransactionScope scope = new TransactionScope())
                //{

                using (connConfig)
                {
                    connConfig.Open();
                    status = new daEmisor().Guardar(connConfig, oEmisor);
                    connConfig.Dispose();
                    connConfig.Close();
                }
                //}
            }
            catch (Exception ex)
            {
                _ = LogAsync("Emisor_Guardar", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }

            return status;
        }
        public async Task<bool> ActivarAuth2FAA(string emisor, bool activar)
        {
            bool status = false;

            try
            {
                using (connConfig)
                {
                    using (connConfig)
                    {
                        await connConfig.OpenAsync();
                        status = await new daEmisor().Activar2FAA(connConfig, emisor, activar);
                    }
                }

                return status;

            }
            catch (Exception ex)
            {
                await LogAsync("ActivarAuth2FAA", ex);
                return false;
            }
        }

    }
}
