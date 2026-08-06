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
    public class brSede : brGenerico
    {
        public string getLogo(string idEmisor, string idSede)
        {
            string logo = "";
            try
            {
                using (connConfig)
                {
                    connConfig.Open();
                    logo = new daSede().getLogo(connConfig, idEmisor, idSede);
                    connConfig.Dispose();
                    connConfig.Close();
                }
            }
            catch (Exception ex)
            {
                logo = "";
                _ = LogAsync("getLogo", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return logo;
        }
        public bool Guardar(beSede oSede)
        {
            string idSede;
            bool status = false;
            try
            {
                using (connConfig)
                {
                    connConfig.Open();
                    //oSede.EIma_Logo = getSha512Hash(oSede.logo);
                    oSede.EIma_Logo = oSede.logo == null ? null : Convert.FromBase64String(oSede.logo) ;
                    status = new daSede().Guardar(connConfig, oSede, out idSede);
                    connConfig.Dispose();
                    connConfig.Close();
                }
                

            }
            catch (Exception ex)
            {

                _ = LogAsync("Sede_Guardar", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return status;
        }
        public string Eliminar(string id, string emisor_id, out bool status)
        {
            status = false;
            string mensaje = string.Empty;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    connConfig.Open();
                    mensaje = new daSede().Eliminar(connConfig, id, emisor_id, out status);
                    if (status) scope.Complete();
                    connConfig.Dispose();
                    connConfig.Close();
                }

            }
            catch (Exception ex)
            {
                _ = LogAsync("EliminarSede", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return mensaje;
        }
    }
}
