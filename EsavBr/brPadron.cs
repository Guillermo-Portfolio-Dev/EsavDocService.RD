using EsavBe;
using EsavDa;
using System;
using System.Threading.Tasks;

namespace EsavBr
{
    public class brPadron : brGenerico
    {
        public async Task<bePadronRnc> Obtener(String Id)
        {
            bePadronRnc padron = new bePadronRnc();
            daPadronRnc odaPadronRnc = new daPadronRnc();
            using (connConfig)
            {
                try
                {
                    await connConfig.OpenAsync();
                    padron = await odaPadronRnc.fObtener(connConfig, Id);
                }
                catch (Exception ex)
                {
                    _ = LogAsync("PadronRnc_Obtener", ex, this.GetType().ToString());
                }
            }
            return padron;
        }
    }
}
