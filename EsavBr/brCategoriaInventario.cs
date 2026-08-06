using EsavBe;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EsavBr
{
    public class brCategoriaInventario : brGenerico
    {
        public async Task<bool> Guardar(List<beCategoriaInventario> lCategoriaInventario, string emisor_id, string sede)
        {
            bool status = false;
            string palabraClave = "INVENTARIOCATEGORIA";

            var carpeta = string.IsNullOrWhiteSpace(sede)
                                ? $"{emisor_id.Trim()}/{palabraClave}"
                                : $"{emisor_id.Trim()}/{sede.Trim()}/{palabraClave}";
            try
            {
                var uri = await SubirBlob(carpeta, $"{emisor_id.Trim()}.json", StreamFromString(JsonConvert.SerializeObject(lCategoriaInventario)));
                if (uri != null) status = true;
            }
            catch (Exception ex)
            {

                status = false;
                _ = LogAsync("GuardarInventarioCategoria", ex, this.GetType().ToString());
            }
            return status;
        }
        public bool GuardarCatalogo(List<beCategoriaInventario> lCategoriaInventario, string emisor_id)
        {
            bool status = false;
            string palabraClave = "INVENTARIOCATEGORIA-CARTA";

            var carpeta = $"{emisor_id.Trim()}/{palabraClave}".ToUpper();
            try
            {

                if (SubirBlob(carpeta, $"{emisor_id.Trim()}.json", StreamFromString(JsonConvert.SerializeObject(lCategoriaInventario))).IsCompleted) status = true;

            }
            catch (Exception ex)
            {

                status = false;
                _ = LogAsync("GuardarInventarioCategoria", ex, this.GetType().ToString());
            }
            return status;
        }
    }
}
