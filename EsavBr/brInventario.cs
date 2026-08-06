using EsavBe;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Table;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBr
{
    public class brInventario : brGenerico
    {
        public bool Guardar(List<beInventario> lInventario, string emisor_id)
        {
            bool status = false;
            string palabraClave = "INVENTARIO";

            var carpeta = $"{emisor_id.Trim()}/{palabraClave}".ToUpper();
            try
            {
                if (lInventario != null)
                {
                    if (SubirBlob(carpeta, $"{emisor_id.Trim()}.json", StreamFromString(JsonConvert.SerializeObject(lInventario))).IsCompleted) status = true;
                }

            }
            catch (Exception ex)
            {

                status = false;
                _ = LogAsync("GuardarInventario", ex, this.GetType().ToString());
            }
            return status;
        }
        public bool GuardarInventarioStorage(List<beInventario> lInventario, string rncEmisor, string sede, string accion)
        {
            var status = false;
            string palabraClave = "INVENTARIO";
            var carpetaLegacy = $"{rncEmisor.Trim()}/{palabraClave}".ToUpper();
            string carpetaSede = $"{rncEmisor.Trim()}/{palabraClave}/{sede}".ToUpper();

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

                // ===============================
                // INTENTAR LEER POR SEDE
                // ===============================
                data = DescargarInventario(carpetaSede, rncEmisor);

                if (string.IsNullOrWhiteSpace(data))
                {
                    data = DescargarInventario(carpetaLegacy, rncEmisor);
                }

                if (!string.IsNullOrWhiteSpace(data))
                {
                    lInventarioStorage = JsonConvert.DeserializeObject<List<beInventario>>(data, settings) ?? new List<beInventario>();
                }

                // Procesar acciones
                foreach (var item in lInventario)
                {
                    switch (accion)
                    {
                        case "1": // Insertar
                            item.fechaModificacion = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                            item.stockInicial = item.stock;
                            lInventarioStorage.Add(item);
                            break;
                        case "2": // Actualizar
                            var existente = lInventarioStorage.FirstOrDefault(x => x.codigo == item.codigo);
                            if (existente != null)
                            {
                                existente.nombreItem = item.nombreItem;
                                existente.descripcion = item.descripcion;
                                existente.stock = item.stock;
                                existente.montoProducto = item.montoProducto;
                                existente.costoUnitarioProveedor = item.costoUnitarioProveedor;
                                existente.pctGanancia = item.pctGanancia;
                                existente.codigo_unidad = item.codigo_unidad;
                                existente.codCategoriaInventario = item.codCategoriaInventario;
                                existente.impuestoAdicional = item.impuestoAdicional;
                                existente.precio = item.precio;
                                existente.unidad = item.unidad;
                                existente.fechaModificacion = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                                existente.usuarioModifico = item.usuarioModifico;
                                existente.promocion = item.promocion;
                                existente.estadoPromocion = item.estadoPromocion;
                            }
                            break;
                        case "3": // Eliminar
                            lInventarioStorage.RemoveAll(x => x.codigo == item.codigo);
                            break;
                    }
                }

                using (var streamSubida = new MemoryStream())
                using (var writer = new StreamWriter(streamSubida, Encoding.GetEncoding(1252)))
                {
                    writer.Write(JsonConvert.SerializeObject(lInventarioStorage, settings));
                    writer.Flush();
                    streamSubida.Position = 0;

                    _ = SubirBlob(carpetaSede, $"{rncEmisor}.json", streamSubida);
                }

                status = true;
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("GuardarInventarioStorage", ex);
            }

            return status;
        }
        public bool UpdateCantidad(string rncEmisor, string sede, List<beInventario> producto, out string mensaje)
        {
            DateTime hoy = DateTime.Now;
            var status = false;
            mensaje = "";
            string cat62_id = "";
            string palabraClave = "INVENTARIO";
            string carpetaLegacy = $"{rncEmisor.Trim()}/{palabraClave}".ToUpper();

            string carpetaSede = $"{rncEmisor.Trim()}/{palabraClave}/{sede}".ToUpper();
            try
            {
                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DefaultValueHandling = DefaultValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                string data = string.Empty;

                // ===============================
                // LEER POR SEDE
                // ===============================
                data = DescargarInventario(carpetaSede, rncEmisor);

                // ===============================
                // SI NO EXISTE X SEDE X EMISOR
                // ===============================
                if (string.IsNullOrWhiteSpace(data))
                {
                    data = DescargarInventario(carpetaLegacy, rncEmisor);
                }

                if (string.IsNullOrWhiteSpace(data))
                    return false;

                var lInventarioStorage =
                        JsonConvert.DeserializeObject<List<beInventario>>(data, settings)
                        ?? new List<beInventario>();

                if (producto.Count() > 0)
                {
                    foreach (var p in producto)
                    {
                        if (data.Contains(p.codigo))
                        {
                            beInventario indice = lInventarioStorage.Find(a => a.codigo == p.codigo);
                            if (indice != null)
                            {
                                if (indice.cat62_id != "2")
                                {
                                    int stockRestante = indice.stock - p.stock;
                                    if (stockRestante >= 0)
                                    {
                                        indice.stock = stockRestante;
                                        status = true;
                                    }
                                    else
                                    {
                                        mensaje = $"Este producto ya no tiene stock {indice.codigo}";
                                        status = false;
                                        break;
                                    }
                                }
                                else
                                {
                                    mensaje = $"No se pude descontar a un servicio.";
                                    cat62_id = p.cat62_id;
                                    status = true;
                                    break;
                                }
                            }
                        }
                    }
                }
                else
                {
                    status = true;
                }


                if (status && cat62_id != "2" && producto.Count > 0)
                {
                    using (var streamSubida = new MemoryStream())
                    using (var writer = new StreamWriter(
                        streamSubida,
                        Encoding.GetEncoding(1252)))
                    {
                        writer.Write(
                            JsonConvert.SerializeObject(lInventarioStorage, settings));
                        writer.Flush();
                        streamSubida.Position = 0;

                        _ = SubirBlob(
                            carpetaSede,
                            $"{rncEmisor}.json",
                            streamSubida);
                    }
                }


            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("ReducirStock", ex);
            }
            return status;
        }
        public bool DevolverCantidad(string rncEmisor, List<beInventario> producto, string sede)
        {
            DateTime hoy = DateTime.Now;
            var status = false;
            string palabraClave = "INVENTARIO";
            string carpetaLegacy = $"{rncEmisor.Trim()}/{palabraClave}".ToUpper();

            string carpetaSede = $"{rncEmisor.Trim()}/{palabraClave}/{sede}".ToUpper();

            try
            {
                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DefaultValueHandling = DefaultValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                string data = string.Empty;

                // ===============================
                // LEER POR SEDE
                // ===============================
                data = DescargarInventario(carpetaSede, rncEmisor);


                // ===============================
                // SI NO EXISTE X SEDE X EMISOR
                // ===============================
                if (string.IsNullOrWhiteSpace(data))
                {
                    data = DescargarInventario(carpetaLegacy, rncEmisor);
                }

                if (string.IsNullOrWhiteSpace(data))
                    return false;

                var lInventarioStorage =
                        JsonConvert.DeserializeObject<List<beInventario>>(data, settings)
                        ?? new List<beInventario>();

                foreach (var p in producto)
                {
                    if (data.Contains(p.codigo))
                    {
                        beInventario indice = lInventarioStorage.Find(a => a.codigo == p.codigo);
                        if (indice != null)
                        {
                            indice.stock += p.stock;
                            status = true;
                        }
                    }
                }
                if (status)
                {
                    using (var streamSubida = new MemoryStream())
                    using (var writer = new StreamWriter(
                        streamSubida,
                        Encoding.GetEncoding(1252)))
                    {
                        writer.Write(
                            JsonConvert.SerializeObject(lInventarioStorage, settings));
                        writer.Flush();
                        streamSubida.Position = 0;

                        _ = SubirBlob(
                            carpetaSede,
                            $"{rncEmisor}.json",
                            streamSubida);
                    }
                }

            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("DevolverStock", ex);
            }
            return status;
        }
        public bool GuardarCompras(List<beInventarioCompras> lInventario, string emisor_id, string sede)
        {
            bool status = false;
            string palabraClave = "INVENTARIO-COMPRAS";

            string carpetaLegacy =
        $"{emisor_id.Trim()}/{palabraClave}".ToUpper();

            string carpetaSede =
                $"{emisor_id.Trim()}/{palabraClave}/{sede}".ToUpper();

            try
            {

                if (SubirBlob(carpetaSede, $"{emisor_id.Trim()}.json", StreamFromString(JsonConvert.SerializeObject(lInventario))).IsCompleted) status = true;

            }
            catch (Exception ex)
            {

                status = false;
                _ = LogAsync("GuardarInventarioCompras", ex, this.GetType().ToString());
            }
            return status;
        }
        public bool GuardarCatalogo(List<beInventarioCatalogo> lCatalogo, string emisor_id, string sede_id)
        {
            bool status = false;
            string palabraClave = "INVENTARIO-CATALOGO";

            var carpeta = $"{emisor_id.Trim()}/{palabraClave}/{sede_id}".ToUpper();
            try
            {
                if (lCatalogo != null)
                {
                    foreach (var item in lCatalogo)
                    {
                        DynamicTableEntity register = new DynamicTableEntity
                        {
                            PartitionKey = $"{emisor_id}-{sede_id}",
                            RowKey = item.codigo,
                        };
                        register.Properties.Add("Sede", new EntityProperty(sede_id));
                        register.Properties.Add("Codigo", new EntityProperty(item.codigo));
                        register.Properties.Add("Stock", new EntityProperty(item.stock));
                        var GuardoTabla = InsertarOActualizarTabla(TablaEsavdoc($"STOCKCOMANDA{emisor_id}"), register);
                        if (item.Imagen != null && item.Imagen != "")
                        {
                            _ = SubirBlob(carpeta, $"{item.nombreItem}-{item.codigo}.png", StreamFromByte(Convert.FromBase64String(item.Imagen)));
                            item.SasUriImagen = $"{GetServiceSasUriForBlob(GetBlob($"DO/{emisor_id}/{palabraClave}/{sede_id}/{item.nombreItem}-{item.codigo}.png"))}";
                        }
                    }
                    if (SubirBlob(carpeta, $"{emisor_id.Trim()}.json", StreamFromString(JsonConvert.SerializeObject(lCatalogo))).IsCompleted) status = true;
                }

            }
            catch (Exception ex)
            {

                status = false;
                _ = LogAsync("GuardarInventarioCatalogo", ex, this.GetType().ToString());
            }
            return status;
        }
        public bool ActualizarStockCatalogo(List<beInventarioCatalogo> lCatalogo, string emisor_id, string sede_id)
        {
            bool status = false;
            DynamicTableEntity entidad = null;
            try
            {
                if (lCatalogo != null)
                {
                    foreach (var item in lCatalogo)
                    {
                        var entidades = ListarTabla($"STOCKCOMANDA{emisor_id}", new List<beFilterConditionTable> {
                            new beFilterConditionTable() {Columna="PartitionKey",Value=$"{emisor_id}-{sede_id}",OComparation=QueryComparisons.Equal },
                            new beFilterConditionTable() {Columna="RowKey",Value=item.codigo,OComparation=QueryComparisons.Equal ,Operator=TableOperators.And}});
                        if (entidades != null)
                            foreach (DynamicTableEntity _entidad in entidades) entidad = _entidad;
                        if (entidad.Properties.ContainsKey("Stock")) entidad.Properties["Stock"] = new EntityProperty(item.stock);
                        var seGuardoTabla = InsertarTabla($"STOCKCOMANDA{emisor_id}", entidad);
                    }
                    status = true;
                }

            }
            catch (Exception ex)
            {

                status = false;
                _ = LogAsync("Actualizar_StockInventarioCatalogo", ex, this.GetType().ToString());
            }
            return status;
        }
        public async Task<bool> AjusteInventarioStorage(beAjusteInventario inventario, string emisor_id)
        {
            bool status = false;
            string palabraClave = "INVENTARIO";

            var carpetaGeneral = $"{emisor_id.Trim()}/{palabraClave}".ToUpper();
            var carpetaSede = $"{emisor_id.Trim()}/{palabraClave}/{inventario.Almacen}".ToUpper();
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
                    // 1. Intentar descargar desde la carpeta de la sede
                    try
                    {
                        await DescargaBlobAsync(stream, carpetaSede, $"{emisor_id}.json");
                        carpetaUsada = carpetaSede;
                    }
                    catch (StorageException ex) when (ex.RequestInformation.HttpStatusCode == 404)
                    {
                        // Si no existe, dejamos el stream vacío
                        stream.SetLength(0);
                    }


                    // 2. Si no se descargó nada, intentar carpeta general
                    if (stream.Length == 0)
                    {
                        try
                        {
                            await DescargaBlobAsync(stream, carpetaGeneral, $"{emisor_id}.json");
                            carpetaUsada = carpetaGeneral;
                        }
                        catch (StorageException ex) when (ex.RequestInformation.HttpStatusCode == 404)
                        {
                            data = string.Empty;
                        }
                    }


                    // 3. Leer solo si hay contenido
                    if (stream.Length > 0)
                    {
                        stream.Position = 0;
                        using (var reader = new StreamReader(stream, Encoding.Default))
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
                // 2️ PREPARAR HISTORIAL
                // =========================
                CloudTable tablaHistorial = TablaEsavdoc($"HistorialAjusteInventario{emisor_id}");
                tablaHistorial.CreateIfNotExists();

                //  NUMERACIÓN DEL AJUSTE
                string numeracion = string.IsNullOrWhiteSpace("")
                    ? $"AJ-{DateTime.Now:yyyyMMddHHmmss}"
                    : inventario.Numeracion;

                // =========================
                // 3️ AJUSTE + HISTORIAL
                // =========================
                foreach (var item in inventario.inventarioDetalles)
                {
                    var existente = lInventarioStorage
                        .FirstOrDefault(x => x.codigo == item.CodigoProductoInventario);

                    if (existente == null)
                        continue;

                    var entity = new DynamicTableEntity
                    {
                        PartitionKey = DateTime.Now.ToString("yyyy-MM-dd"),
                        RowKey = $"{numeracion}_{item.CodigoProductoInventario}"
                    };

                    // ===== CABECERA =====
                    entity.Properties.Add("Almacen", new EntityProperty(inventario.Almacen));
                    entity.Properties.Add("Numeracion", new EntityProperty(numeracion));
                    entity.Properties.Add("Observaciones", new EntityProperty(inventario.Observaciones ?? ""));
                    entity.Properties.Add("Usuario", new EntityProperty(inventario.Usuario));
                    entity.Properties.Add("FechaAjuste", new EntityProperty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd")));

                    // ===== DETALLE =====
                    entity.Properties.Add("CodigoProductoInventario", new EntityProperty(item.CodigoProductoInventario));
                    entity.Properties.Add("Producto", new EntityProperty(item.Producto));
                    entity.Properties.Add("StockActual", new EntityProperty(item.StockActual));
                    entity.Properties.Add("Cantidad", new EntityProperty(item.Cantidad));
                    entity.Properties.Add("CantidadFinal", new EntityProperty(item.CantidadFinal));
                    entity.Properties.Add("CantidadFinalHoy", new EntityProperty(item.CantidadFinalHoy));
                    entity.Properties.Add("TipoAjuste", new EntityProperty(item.TipoAjuste));
                    entity.Properties.Add("CostoPromedio", new EntityProperty(item.CostoPromedio));
                    entity.Properties.Add("TotalAjustado", new EntityProperty(item.TotalAjustado));

                    tablaHistorial.Execute(TableOperation.Insert(entity));

                    // ===== ACTUALIZAR INVENTARIO =====
                    existente.stock = item.CantidadFinal;
                    existente.costoUnitarioProveedor = (decimal)item.CostoPromedio;
                }

                // =========================
                // 4️ GUARDAR INVENTARIO
                // =========================
                using (var streamSubida = new MemoryStream())
                using (var writer = new StreamWriter(streamSubida, Encoding.GetEncoding(1252)))
                {
                    writer.Write(JsonConvert.SerializeObject(lInventarioStorage, settings));
                    writer.Flush();
                    streamSubida.Position = 0;

                    _ = SubirBlob(carpetaUsada, $"{emisor_id}.json", streamSubida);
                }

                status = true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("AjusteInventarioStorage", ex);
            }

            return status;
        }
        private string DescargarInventario(string carpeta, string rncEmisor)
        {
            try
            {
                using (var stream = new MemoryStream())
                {
                    DescargaBlob(stream, carpeta, $"{rncEmisor}.json");
                    stream.Position = 0;

                    using (var reader = new StreamReader(stream, Encoding.Default))
                    {
                        return reader.ReadToEnd();
                    }
                }
            }
            catch (StorageException ex)
                when (ex.RequestInformation.HttpStatusCode == 404)
            {
                return string.Empty;
            }
        }
        public bool CrudTransferenciaProductos(List<beInventario> productos, beSedeTraslado sede, string IdEmisor, int estado, string usuario, string observacion, string key, bool emitirCD, string fecha, string imagen, out string Numero)
        {
            DateTime fechaActual = DateTime.Now;
            bool status = true;
            string palabraClave = "INVENTARIO";
            string rutaPDFManual = "";
            Numero = "";
            try
            {
                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DefaultValueHandling = DefaultValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                Encoding latinEncoding = Encoding.GetEncoding(1252);
                var idTransf = Guid.NewGuid().ToString("N").Substring(0, 8);

                // SOLO SE MUEVE STOCK SI ESTADO ES ACEPTADO

                if (estado == (int)EstadoTransferencia.ACEPTADO)
                {
                    // ===============================
                    // RUTAS INVENTARIO
                    // ===============================

                    string carpetaOrigen = $"{IdEmisor}/{palabraClave}/{sede.sedeOrigen}".ToUpper();
                    string carpetaDestino = $"{IdEmisor}/{palabraClave}/{sede.sedeDestino}".ToUpper();

                    // ===============================
                    // DESCARGAR INVENTARIO ORIGEN
                    // ===============================
                    var jsonOrigen = DescargarInventario(carpetaOrigen, IdEmisor);
                    var invOrigen = string.IsNullOrWhiteSpace(jsonOrigen)
                        ? new List<beInventario>()
                        : JsonConvert.DeserializeObject<List<beInventario>>(jsonOrigen, settings);

                    // ===============================
                    // DESCARGAR INVENTARIO DESTINO
                    // ===============================
                    var jsonDestino = DescargarInventario(carpetaDestino, IdEmisor);
                    var invDestino = string.IsNullOrWhiteSpace(jsonDestino)
                        ? new List<beInventario>()
                        : JsonConvert.DeserializeObject<List<beInventario>>(jsonDestino, settings);

                    // ===============================
                    // ACTUALIZAR STOCK
                    // ===============================
                    foreach (var prod in productos)
                    {
                        var origenItem = invOrigen.FirstOrDefault(x => x.codigo == prod.codigo);
                        if (origenItem == null || origenItem.stock < prod.stock)
                            throw new Exception($"Stock insuficiente producto {prod.codigo}");

                        origenItem.stock -= prod.stock;

                        var destinoItem = invDestino.FirstOrDefault(x => x.codigo == prod.codigo);

                        if (destinoItem == null)
                        {
                            destinoItem = new beInventario
                            {
                                codigo = prod.codigo,
                                descripcion = prod.descripcion,
                                stock = 0
                            };
                            invDestino.Add(destinoItem);
                        }

                        destinoItem.stock += prod.stock;
                    }

                    // ===============================
                    // GUARDAR INVENTARIOS
                    // ===============================
                    string jsonOrigenFinal = JsonConvert.SerializeObject(invOrigen, Formatting.Indented, settings);
                    string jsonDestinoFinal = JsonConvert.SerializeObject(invDestino, Formatting.Indented, settings);

                    using (var msOrigen = new MemoryStream(latinEncoding.GetBytes(jsonOrigenFinal)))
                    using (var msDestino = new MemoryStream(latinEncoding.GetBytes(jsonDestinoFinal)))
                    {
                        _ = SubirBlob(carpetaOrigen, $"{IdEmisor}.json", msOrigen);
                        _ = SubirBlob(carpetaDestino, $"{IdEmisor}.json", msDestino);
                    }
                }

                if ((estado == (int)EstadoTransferencia.PENDIENTE || estado == (int)EstadoTransferencia.ACEPTADO) && !emitirCD)
                {
                    rutaPDFManual = $"DO/{IdEmisor}/EMISIONMANUAL/{DateTime.Now.ToString("yyyy")}/{int.Parse(DateTime.Now.ToString("MM"))}";
                    int correlativo = ObtenerSiguienteCorrelativoAsync(TablaEsavdoc($"CorrelativoPdfManual{IdEmisor}"), IdEmisor).Result;
                    string numeroComprobante = correlativo.ToString("D6");
                    Numero = $"RT-{numeroComprobante}";
                }

                status = TransferenciaXSedeAsync(productos, IdEmisor, sede, idTransf, usuario, estado, observacion, rutaPDFManual, Numero).Result;
                if (!status)
                {
                    _ = LogAsync("TransferenciaXSedeAsync fallo", null);
                }

                // ===============================
                // REGISTRAR TRANSFERENCIA
                // ===============================
                var transferencia = new beTransferencia
                {
                    key = idTransf,
                    sede = sede,
                    producto = productos,
                    IdEmisor = IdEmisor,
                    fechaActual = fechaActual,
                    observacion = observacion,
                    rutaEmisionManual = !emitirCD ? $"{rutaPDFManual}/{IdEmisor}-{Numero}.pdf" : "",
                    estado = (int)EstadoTransferencia.ACEPTADO == estado ? "ACEPTADO" : (int)EstadoTransferencia.PENDIENTE == estado ? "PENDIENTE" : "RECHAZADO"
                };

                string nombreArchivo = $"TRANSFERENCIA-{idTransf}.json";
                string rutaBlob = $"{IdEmisor}/TRANSFERENCIA/{sede.sedeDestino}/{fechaActual:yyyy}/{fechaActual:MM}";

                string jsonTransfer = JsonConvert.SerializeObject(
                    new List<beTransferencia> { transferencia },
                    Formatting.Indented,
                    settings);

                using (var msTransfer = new MemoryStream(latinEncoding.GetBytes(jsonTransfer)))
                {
                    _ = SubirBlob(rutaBlob, nombreArchivo, msTransfer);
                }

                if (!string.IsNullOrWhiteSpace(imagen) && !string.IsNullOrWhiteSpace(fecha))
                {
                    status = AceptarORechazarTransferencia(sede, IdEmisor, estado, key, fecha, observacion, imagen);
                }
            }
            catch (Exception ex)
            {
                _ = LogAsync("CrudTransferenciaProductos", ex);
                status = false;
            }

            return status;
        }
        public async Task<bool> TransferenciaXSedeAsync(List<beInventario> productos, string IdEmisor, beSedeTraslado sede, string idTransferencia, string usuario, int estado, string observacion, string rutaManual = null, string Numero = null)
        {
            bool status = false;

            try
            {
                System.Threading.Thread.CurrentThread.CurrentCulture =
                    CultureInfo.CreateSpecificCulture("es-PE");

                var tasks = new List<Task<bool>>();

                int i = 1;
                string partition = DateTime.Now.ToString("yyyy-MM-dd");

                foreach (var item in productos)
                {
                    DynamicTableEntity register = new DynamicTableEntity
                    {
                        PartitionKey = partition,
                        RowKey = $"{idTransferencia}-{i}"
                    };

                    register.Properties.Add("Transaccion", new EntityProperty(idTransferencia));
                    register.Properties.Add("Emisor", new EntityProperty(IdEmisor));
                    register.Properties.Add("CodigoItem", new EntityProperty(item.codigo));
                    register.Properties.Add("Descripcion", new EntityProperty(item.nombreItem));
                    register.Properties.Add("StockTranferido", new EntityProperty(item.stock));
                    register.Properties.Add("SedeOrigen", new EntityProperty(sede.sedeOrigen));
                    register.Properties.Add("SedeDestino", new EntityProperty(sede.sedeDestino));
                    register.Properties.Add("NombreSedeOrigen", new EntityProperty(sede.NombreOrigen));
                    register.Properties.Add("NombreSedeDestino", new EntityProperty(sede.NombreDestino));
                    register.Properties.Add("Estado", new EntityProperty((int)EstadoTransferencia.ACEPTADO == estado ? "ACEPTADO" : (int)EstadoTransferencia.PENDIENTE == estado ? "PENDIENTE" : "RECHAZADO"));
                    register.Properties.Add("Observacion", new EntityProperty(observacion));
                    register.Properties.Add("FechaTransferencia",
                        new EntityProperty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
                    register.Properties.Add("Usuario", new EntityProperty(usuario));
                    register.Properties.Add("RutaPdfManual", new EntityProperty(rutaManual));
                    register.Properties.Add("DocRelacionado", new EntityProperty(Numero));

                    tasks.Add(
                        InsertarOActualizarTablaAsyncTransferencia(
                            TablaEsavdoc($"HISTORIALTS{IdEmisor}"),
                            register));
                    i++;
                }

                var results = await Task.WhenAll(tasks);

                status = results.All(r => r);
            }
            catch (Exception ex)
            {
                await LogAsync("TransferenciaXSedeAsync", ex);
            }

            return status;
        }
        public bool AceptarORechazarTransferencia(beSedeTraslado sede, string IdEmisor, int estado, string key, string fecha, string observacion, string imagen)
        {
            bool status = false;
            try
            {
                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DefaultValueHandling = DefaultValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                var fechas = fecha.Split('-');
                string ruta = $"{IdEmisor}/TRANSFERENCIA/{sede.sedeDestino}/{fechas[0]}/{int.Parse(fechas[1])}";
                string archivo = $"TRANSFERENCIA-{key}.json";

                // Descargar blob
                var stream = new MemoryStream();
                DescargaBlob(stream, ruta, archivo);
                stream.Position = 0;

                Encoding latinEncoding = Encoding.GetEncoding(1252);
                StreamReader reader = new StreamReader(stream, latinEncoding);
                string data = reader.ReadToEnd();
                stream.Dispose();

                List<beTransferencia> registros = new List<beTransferencia>();

                if (!string.IsNullOrWhiteSpace(data))
                {
                    registros = JsonConvert.DeserializeObject<List<beTransferencia>>(data, settings)
                                ?? new List<beTransferencia>();

                    var existente = registros.FirstOrDefault(x => x.key == key);
                    if (existente != null)
                    {
                        existente.estado = (int)EstadoTransferencia.ACEPTADO == estado ? "ACEPTADO" : (int)EstadoTransferencia.PENDIENTE == estado ? "PENDIENTE" : "RECHAZADO";
                        existente.observacion = observacion;

                        string nombreImagen = $"IMG-{key}.jpg";
                        string rutaImagen = $"{ruta}/IMAGENES";

                        if (!string.IsNullOrEmpty(imagen))
                        {
                            byte[] imageBytes = Convert.FromBase64String(imagen);
                            var imageStream = new MemoryStream(imageBytes);
                            _ = SubirBlob(rutaImagen, nombreImagen, imageStream);
                            imageStream.Dispose();

                            existente.imagen = $"{rutaImagen}/{nombreImagen}";
                        }

                        status = ActualizarEstadoTransferenciaPorRowKey(IdEmisor, key, estado, observacion, existente.imagen);
                    }
                }

                if (status)
                {
                    string jsonFinal = JsonConvert.SerializeObject(registros, Formatting.Indented, settings);
                    var streamSubida = new MemoryStream();
                    StreamWriter writer = new StreamWriter(streamSubida, latinEncoding);
                    writer.Write(jsonFinal);
                    writer.Flush();
                    streamSubida.Position = 0;

                    _ = SubirBlob(ruta, archivo, streamSubida);
                    streamSubida.Dispose();
                }
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("AceptarORechazarTransferencia", ex);
            }

            return status;
        }
        public bool ActualizarEstadoTransferenciaPorRowKey(string IdEmisor, string rowKeyPrefix, int nuevoEstado, string observacion, string imagenruta)
        {
            bool status = false;

            try
            {
                var table = TablaEsavdoc($"HISTORIALTS{IdEmisor}");

                string lowerBound = rowKeyPrefix;
                string upperBound = rowKeyPrefix + char.MaxValue;

                string filter = TableQuery.CombineFilters(
                    TableQuery.GenerateFilterCondition("RowKey", QueryComparisons.GreaterThanOrEqual, lowerBound),
                    TableOperators.And,
                    TableQuery.GenerateFilterCondition("RowKey", QueryComparisons.LessThan, upperBound)
                );

                var query = new TableQuery<DynamicTableEntity>().Where(filter);
                var entities = table.ExecuteQuery(query).ToList();

                if (entities.Count == 0)
                    return false;

                var tasks = new List<Task<bool>>();

                foreach (var entity in entities)
                {
                    entity.Properties["Estado"] = new EntityProperty((int)EstadoTransferencia.ACEPTADO == nuevoEstado ? "ACEPTADO" : (int)EstadoTransferencia.PENDIENTE == nuevoEstado ? "PENDIENTE" : "RECHAZADO");
                    entity.Properties["Observacion"] = new EntityProperty(observacion ?? string.Empty);
                    entity.Properties["ImagenRuta"] = new EntityProperty(imagenruta ?? string.Empty);
                    entity.ETag = "*";

                    tasks.Add(InsertarOActualizarTablaAsyncTransferencia(table, entity));
                }

                Task.WhenAll(tasks).Wait();
                status = tasks.All(t => t.Result);
            }
            catch (Exception ex)
            {
                _ = LogAsync("ActualizarEstadoTransferenciaPorRowKey", ex);
            }

            return status;
        }
        public async Task<int> ObtenerSiguienteCorrelativoAsync(CloudTable tabla, string idEmisor)
        {
            string añoMes = DateTime.UtcNow.ToString("yyyyMM");
            var retrieveOperation = TableOperation.Retrieve<CorrelativoEntity>(idEmisor, añoMes);
            await tabla.CreateIfNotExistsAsync();
            var result = await tabla.ExecuteAsync(retrieveOperation);
            CorrelativoEntity entity = result.Result as CorrelativoEntity;

            if (entity == null)
            {
                entity = new CorrelativoEntity(idEmisor, añoMes)
                {
                    UltimoCorrelativo = 1
                };
                var insertOperation = TableOperation.Insert(entity);
                await tabla.ExecuteAsync(insertOperation);
            }
            else
            {
                entity.UltimoCorrelativo += 1;
                var replaceOperation = TableOperation.Replace(entity);
                await tabla.ExecuteAsync(replaceOperation);
            }

            return entity.UltimoCorrelativo;
        }
        public class CorrelativoEntity : TableEntity
        {
            public CorrelativoEntity(string idEmisor, string añoMes)
            {
                PartitionKey = idEmisor;
                RowKey = añoMes;
            }

            public CorrelativoEntity() { }

            public int UltimoCorrelativo { get; set; }
        }
        public bool SubirPdfManual(string idEmisor, beDocManual manual)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idEmisor) || manual==null)
                {
                    return false;
                }
                var ruta = $"{idEmisor}/EMISIONMANUAL/{DateTime.Now.ToString("yyyy")}/{int.Parse(DateTime.Now.ToString("MM"))}";

                byte[] archivoBytes = Convert.FromBase64String(manual.archivo);

                using (var archivoStream = new MemoryStream(archivoBytes))
                {
                    _ = SubirBlob(ruta, manual.nombreArchivo, archivoStream);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
