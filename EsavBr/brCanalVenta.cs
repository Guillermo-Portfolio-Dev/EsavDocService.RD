using EsavBe;
using Microsoft.WindowsAzure.Storage.Table;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBr
{
    public class brCanalVenta : brGenerico
    {
        public async Task<bool> SaveCanalVenta(string emisor_id, string sede, string canalVenta, string accion, string rowKey = null)
        {
            try
            {
                CloudTable tabla = TablaEsavdoc($"CV{emisor_id}");
                await tabla.CreateIfNotExistsAsync();

                TableOperation operation;

                switch (accion)
                {
                    // 1 = INSERTAR
                    case "1":
                        {
                            var id = Guid.NewGuid().ToString();

                            var entity = new DynamicTableEntity
                            {
                                PartitionKey = emisor_id,
                                RowKey = id
                            };

                            entity.Properties["Id"] = new EntityProperty(id);
                            entity.Properties["Descripcion"] = new EntityProperty(canalVenta);
                            entity.Properties["Sede"] = new EntityProperty(sede);
                            entity.Properties["FechaCreacion"] = new EntityProperty(
                                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            );

                            operation = TableOperation.Insert(entity);
                            break;
                        }

                    // 2 = ACTUALIZAR
                    case "2":
                        {
                            if (string.IsNullOrEmpty(rowKey))
                                throw new Exception("RowKey es obligatorio para actualizar");

                            // Obtener entidad existente
                            var retrieve = TableOperation.Retrieve<DynamicTableEntity>(emisor_id, rowKey);
                            var result = await tabla.ExecuteAsync(retrieve);

                            if (result.Result == null)
                                throw new Exception("Canal de venta no encontrado");

                            var entity = (DynamicTableEntity)result.Result;

                            entity.Properties["Descripcion"] = new EntityProperty(canalVenta);
                            entity.Properties["Sede"] = new EntityProperty(sede);

                            operation = TableOperation.Replace(entity);
                            break;
                        }

                    // 3 = ELIMINAR
                    case "3":
                        {
                            if (string.IsNullOrEmpty(rowKey))
                                throw new Exception("RowKey es obligatorio para eliminar");

                            var entity = new DynamicTableEntity
                            {
                                PartitionKey = emisor_id,
                                RowKey = rowKey,
                                ETag = "*"
                            };

                            operation = TableOperation.Delete(entity);
                            break;
                        }

                    default:
                        throw new Exception("Acción no válida");
                }

                await tabla.ExecuteAsync(operation);
                return true;
            }
            catch (Exception ex)
            {
                await LogAsync("SaveCanalVenta", ex);
                return false;
            }
        }

        public async Task<bool> GuardarCanalVentaProducto(string emisor_id, string sede_id, List<beCanalVenta> canalVenta)
        {
            bool status = false;
            string palabraClave = "INVENTARIO";

            var carpetaGeneral = (emisor_id.Trim() + "/" + palabraClave).ToUpper();
            var carpetaSede = (emisor_id.Trim() + "/" + palabraClave + "/" + sede_id).ToUpper();
            string carpetaUsada = carpetaGeneral;

            try
            {
                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DefaultValueHandling = DefaultValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                List<beInventario> lInventarioStorage = new List<beInventario>();
                string data = string.Empty;

                // =========================
                // 1️ LEER INVENTARIO (SEDE → GENERAL)
                // =========================
                using (var stream = new MemoryStream())
                {
                    bool descargado = false;

                    // 1️ Intentar por sede si viene
                    if (!string.IsNullOrWhiteSpace(sede_id))
                    {
                        DescargaBlob(stream, carpetaSede, $"{emisor_id}.json");
                        if (stream.Length > 0)
                        {
                            descargado = true;
                            carpetaUsada = carpetaSede;
                        }
                        else
                        {
                            stream.SetLength(0);
                        }
                    }

                    // 2️ Fallback legacy
                    if (!descargado)
                    {
                        DescargaBlob(stream, carpetaGeneral, $"{emisor_id}.json");
                        carpetaUsada = carpetaGeneral;
                    }

                    if (stream.Length > 0)
                    {
                        stream.Position = 0;
                        using (var reader = new StreamReader(stream, Encoding.GetEncoding(1252)))
                        {
                            data = reader.ReadToEnd();
                        }
                    }
                }

                if (!string.IsNullOrWhiteSpace(data))
                {
                    lInventarioStorage = JsonConvert
                        .DeserializeObject<List<beInventario>>(data, settings)
                        ?? new List<beInventario>();
                }

                // =========================
                // 2️ APLICAR CANALES POR PRODUCTO
                // =========================
                foreach (var canalProductoEntrada in canalVenta)
                {
                    if (canalProductoEntrada == null ||
                        string.IsNullOrWhiteSpace(canalProductoEntrada.producto_id))
                        continue;

                    var producto = lInventarioStorage
                        .Find(x => x.codigo == canalProductoEntrada.producto_id);

                    if (producto == null)
                        continue;

                    if (producto.canalVenta == null)
                    {
                        producto.canalVenta = new List<beCanalVenta>();
                    }

                    // Un solo beCanalVenta por producto
                    var canalProductoInventario = producto.canalVenta
                        .Find(x => x.producto_id == producto.codigo);

                    if (canalProductoInventario == null)
                    {
                        canalProductoInventario = new beCanalVenta
                        {
                            producto_id = producto.codigo,
                            canalVentaItems = new List<beCanalVentaItem>()
                        };

                        producto.canalVenta.Add(canalProductoInventario);
                    }

                    if (canalProductoEntrada.canalVentaItems == null)
                        continue;

                    foreach (var canal in canalProductoEntrada.canalVentaItems)
                    {
                        if (canal == null || string.IsNullOrWhiteSpace(canal.canal_id))
                            continue;

                        var canalExistente = canalProductoInventario.canalVentaItems
                            .Find(x => x.canal_id == canal.canal_id);

                        if (canalExistente == null)
                        {
                            // Nuevo canal
                            canalProductoInventario.canalVentaItems.Add(canal);
                        }
                        else
                        {
                            // Actualizar canal
                            canalExistente.descripcion = canal.descripcion;
                            canalExistente.precio_venta = canal.precio_venta;
                            canalExistente.monto_total = canal.monto_total;
                            canalExistente.porcentaje = canal.porcentaje;
                        }
                    }
                }

                // =========================
                // 3️ GUARDAR INVENTARIO
                // =========================
                using (var streamSubida = new MemoryStream())
                using (var writer = new StreamWriter(streamSubida, Encoding.GetEncoding(1252)))
                {
                    writer.Write(JsonConvert.SerializeObject(lInventarioStorage, settings));
                    writer.Flush();
                    streamSubida.Position = 0;

                    await SubirBlob(carpetaUsada, emisor_id + ".json", streamSubida);
                }

                status = true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("GuardarCanalVentaProducto", ex);
            }

            return status;
        }
        public async Task<bool> UpdateCanalVentaProducto(string emisor_id, string sede_id, string producto_id, string canal_venta_id, decimal nuevo_precio, decimal monto_total, decimal porcentaje, int accion)
        {
            bool status = false;
            string palabraClave = "INVENTARIO";

            var carpetaGeneral = (emisor_id.Trim() + "/" + palabraClave).ToUpper();
            var carpetaSede = (emisor_id.Trim() + "/" + palabraClave + "/" + sede_id).ToUpper();
            string carpetaUsada = carpetaGeneral;

            try
            {
                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DefaultValueHandling = DefaultValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                List<beInventario> lInventarioStorage = new List<beInventario>();
                string data = string.Empty;

                // =========================
                // 1️ LEER INVENTARIO (SEDE → GENERAL)
                // =========================
                using (var stream = new MemoryStream())
                {
                    bool descargado = false;

                    // 1️ Intentar por sede si viene
                    if (!string.IsNullOrWhiteSpace(sede_id))
                    {
                        DescargaBlob(stream, carpetaSede, $"{emisor_id}.json");
                        if (stream.Length > 0)
                        {
                            descargado = true;
                            carpetaUsada = carpetaSede;
                        }
                        else
                        {
                            stream.SetLength(0);
                        }
                    }

                    // 2️ Fallback legacy
                    if (!descargado)
                    {
                        DescargaBlob(stream, carpetaGeneral, $"{emisor_id}.json");
                        carpetaUsada = carpetaGeneral;
                    }

                    if (stream.Length > 0)
                    {
                        stream.Position = 0;
                        using (var reader = new StreamReader(stream, Encoding.GetEncoding(1252)))
                        {
                            data = reader.ReadToEnd();
                        }
                    }
                }

                if (!string.IsNullOrWhiteSpace(data))
                {
                    lInventarioStorage = JsonConvert
                        .DeserializeObject<List<beInventario>>(data, settings)
                        ?? new List<beInventario>();

                    var producto = lInventarioStorage
                        .FirstOrDefault(x => x.codigo == producto_id);

                    if (producto == null)
                        return false;

                    if (producto.canalVenta == null || !producto.canalVenta.Any())
                        return false;

                    // Buscar canal padre
                    var canalVenta = producto.canalVenta
                        .FirstOrDefault(cv => cv.canalVentaItems
                            .Any(ci => ci.canal_id == canal_venta_id));

                    if (canalVenta == null)
                        return false;

                    var canalItem = canalVenta.canalVentaItems
                        .FirstOrDefault(ci => ci.canal_id == canal_venta_id);

                    if (canalItem == null)
                        return false;

                    switch (accion)
                    {
                        case 2: // ACTUALIZAR
                            canalItem.precio_venta = nuevo_precio;
                            canalItem.monto_total = monto_total;
                            canalItem.porcentaje = porcentaje;
                            break;

                        case 3: // ELIMINAR
                            canalVenta.canalVentaItems.Remove(canalItem);

                            // si ya no quedan items, eliminar el canalVenta completo
                            if (!canalVenta.canalVentaItems.Any())
                            {
                                producto.canalVenta.Remove(canalVenta);
                            }
                            break;

                        default:
                            return false;
                    }
                }

                // =========================
                // 3️ GUARDAR INVENTARIO
                // =========================
                using (var streamSubida = new MemoryStream())
                using (var writer = new StreamWriter(streamSubida, Encoding.GetEncoding(1252)))
                {
                    writer.Write(JsonConvert.SerializeObject(lInventarioStorage, settings));
                    writer.Flush();
                    streamSubida.Position = 0;

                    await SubirBlob(carpetaUsada, emisor_id + ".json", streamSubida);
                }

                status = true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("GuardarCanalVentaProducto", ex);
            }

            return status;
        }

    }
}
