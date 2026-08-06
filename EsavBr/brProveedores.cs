using EsavBe;
using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EsavBr
{
    public class brProveedores : brGenerico
    {
        public async Task<bool> GuardarProveedores(List<beProveedor> proveedores, int accion)
        {
            try
            {
                if (proveedores == null || proveedores.Count == 0)
                    return false;

                var table = TablaEsavdoc($"PROVEEDORES{proveedores.First().RncComprador}");
                await table.CreateIfNotExistsAsync();

                const int batchSize = 100;

                for (int i = 0; i < proveedores.Count; i += batchSize)
                {
                    var batch = new TableBatchOperation();
                    var subset = proveedores.Skip(i).Take(batchSize);

                    foreach (var item in subset)
                    {
                        var entidad = new DynamicTableEntity("PROVEEDORES", item.RncProveedor)
                        {
                            ETag = "*"
                        };

                        entidad.Properties["RncComprador"] = new EntityProperty(item.RncComprador ?? "");
                        entidad.Properties["RazonSocialProveedor"] = new EntityProperty(item.RazonSocialProveedor ?? "");
                        entidad.Properties["TipoDocProveedor"] = new EntityProperty(item.TipoDocProveedor ?? "");
                        entidad.Properties["Telefono"] = new EntityProperty(item.Telefono ?? "");
                        entidad.Properties["RncProveedor"] = new EntityProperty(item.RncProveedor ?? "");
                        entidad.Properties["CorreoPrincial"] = new EntityProperty(item.CorreoPrincial ?? "");
                        entidad.Properties["CorreCopia"] = new EntityProperty(item.CorreoCopia ?? "");
                        entidad.Properties["NumeroCuenta"] = new EntityProperty(item.Cuenta ?? "");

                        if (accion == 1 || accion == 2)
                            batch.InsertOrMerge(entidad);
                        else if (accion == 3)
                            batch.Delete(entidad);
                    }

                    if (batch.Count > 0)
                        await table.ExecuteBatchAsync(batch);
                }

                return true;
            }
            catch (Exception ex)
            {
                await LogAsync("GuardarProveedores", ex);
                return false;
            }
        }

    }
}
