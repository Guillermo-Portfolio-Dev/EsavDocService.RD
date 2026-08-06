using EsavBe;
using EsavDa;
using Microsoft.WindowsAzure.Storage.Table;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace EsavBr
{
    public class brSubirArchivos : brGenerico
    {
        public async Task<List<ResultadoSubidaResponse>> SubirArchivos(List<beArchivoRequest> request)
        {
            var resultados = new List<ResultadoSubidaResponse>();
            var table = TablaEsavdoc("DocumentosValidacion");

            foreach (var archivo in request)
            {
                var idProceso = Path.GetFileNameWithoutExtension(archivo.NombreXml);
                var resultado = new ResultadoSubidaResponse
                {
                    IdProceso = idProceso,
                    NombreXml = archivo.NombreXml,
                    NombrePdf = archivo.NombrePdf
                };

                try
                {
                    // ============================
                    // 1. VALIDACIÓN DE NOMBRES
                    // ============================
                    var nombreXmlSinExt = Path.GetFileNameWithoutExtension(archivo.NombreXml);
                    var nombrePdfSinExt = Path.GetFileNameWithoutExtension(archivo.NombrePdf);

                    if (!string.Equals(nombreXmlSinExt, nombrePdfSinExt, StringComparison.OrdinalIgnoreCase))
                    {
                        resultado.SubidoCorrectamente = false;
                        resultado.MensajeError = "El nombre del XML y PDF no coinciden.";
                        resultados.Add(resultado);
                        continue;
                    }

                    // ============================
                    // 2. VALIDACIÓN PARA VER SI ES CLIENTE DE JDM
                    // ============================

                    var yaAceptado = await ExisteAceptadoAsync(table, archivo.RncCliente, archivo.NombreXml);

                    if (yaAceptado)
                    {
                        resultado.SubidoCorrectamente = false;
                        resultado.MensajeError = "El documento ya se encuentra aceptado y no será procesado nuevamente.";
                        resultados.Add(resultado);
                        continue;
                    }

                    var rncCliente = nombreXmlSinExt.Substring(0, 9);
                    var existeCliente = await new daEmisor().ConsultarClienteExistente(connConfig, rncCliente);

                    if (!existeCliente)
                    {
                        resultado.SubidoCorrectamente = false;
                        resultado.MensajeError = "No es cliente registrado en JDM verificar su archivo XML.";
                        resultados.Add(resultado);
                        continue;
                    }

                    var carpetaXML = "";
                    try
                    {
                        using (var xmlStream = new MemoryStream(archivo.XmlContenido))
                        {
                            carpetaXML = $"{archivo.RncCliente}/validaciones/xml/{DateTime.Now:yyyy/MM}/{archivo.NombreXml}";
                            await SubirBlob(
                                $"{archivo.RncCliente}/validaciones/xml/{DateTime.Now:yyyy/MM}",
                                archivo.NombreXml,
                                xmlStream
                            );
                        }
                    }
                    catch (Exception ex)
                    {
                        resultado.SubidoCorrectamente = false;
                        resultado.MensajeError = $"Error al subir XML: {ex.Message}";
                        resultados.Add(resultado);
                        await LogAsync("Error al subir XML", ex);
                        continue;
                    }

                    // ============================
                    // 3. SUBIR PDF
                    // ============================
                    var carpetaPDF = "";
                    try
                    {
                        using (var pdfStream = new MemoryStream(archivo.PdfContenido))
                        {
                            carpetaPDF = $"{archivo.RncCliente}/validaciones/pdf/{DateTime.Now:yyyy/MM}/{archivo.NombrePdf}";
                            await SubirBlob(
                                $"{archivo.RncCliente}/validaciones/pdf/{DateTime.Now:yyyy/MM}",
                                archivo.NombrePdf,
                                pdfStream
                            );
                        }
                    }
                    catch (Exception ex)
                    {
                        resultado.SubidoCorrectamente = false;
                        resultado.MensajeError = $"Error al subir PDF: {ex.Message}";
                        resultados.Add(resultado);
                        continue;
                    }

                    // ============================
                    // 4. GUARDAR EN TABLA
                    // ============================
                    await GuardarPendienteAsync(
                        table, idProceso, archivo.RncCliente,
                        archivo.NombreXml, archivo.NombrePdf,
                        carpetaXML, carpetaPDF
                    );

                    // ============================
                    // 5. ENVIAR A COLA
                    // ============================
                    try
                    {
                        var mensajeCola = JsonConvert.SerializeObject(new
                        {
                            IdProceso = idProceso,
                            BlobXml = carpetaXML,
                            BlobPdf = carpetaPDF,
                            EmisorId = archivo.RncCliente
                        });

                        await EnviarCola("validacion-xml", mensajeCola);
                    }
                    catch (Exception ex)
                    {
                        resultado.SubidoCorrectamente = false;
                        resultado.MensajeError = $"Error al enviar a cola: {ex.Message}";
                        resultados.Add(resultado);
                        continue;
                    }

                    // ============================
                    // 6. TODO OK
                    // ============================
                    resultado.SubidoCorrectamente = true;
                    resultado.MensajeError = "";
                    resultados.Add(resultado);
                }
                catch (Exception ex)
                {
                    resultados = null;
                    await LogAsync("SubirArchivos", ex);
                }
            }

            return resultados;
        }
        public async Task GuardarPendienteAsync(CloudTable table, string idProceso, string emisorId, string nombreXml, string nombrePdf, string carpetaXML, string carpetaPDF)
        {
            try
            {
                string filterPartition = TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, emisorId);
                string filterXml = TableQuery.GenerateFilterCondition("ArchivoXml", QueryComparisons.Equal, nombreXml);
                string filterEstado = TableQuery.GenerateFilterCondition("Estado", QueryComparisons.Equal, "Aceptado");

                string combined = TableQuery.CombineFilters(filterPartition, TableOperators.And, filterXml);

                string finalFilter = TableQuery.CombineFilters(combined, TableOperators.And, filterEstado);

                var query = new TableQuery<DynamicTableEntity>().Where(finalFilter);
                var existing = await table.ExecuteQuerySegmentedAsync(query, null);

                if (existing.Results.Any())
                    return;

                var entidad = new DynamicTableEntity(emisorId, idProceso)
                {
                    Properties = {
                { "ArchivoXml", new EntityProperty(nombreXml) },
                { "ArchivoPdf", new EntityProperty(nombrePdf) },
                { "RutaXml", new EntityProperty(carpetaXML) },
                { "RutaPdf", new EntityProperty(carpetaPDF) },
                { "Estado", new EntityProperty("Pendiente") },
                { "MensajeError", new EntityProperty(string.Empty) },
                { "FechaRegistro", new EntityProperty(DateTime.UtcNow) }
            }
                };

                await table.ExecuteAsync(TableOperation.Insert(entidad));
            }
            catch (Exception ex)
            {
                await LogAsync("GuardarPendienteAsync", ex, this.GetType().ToString());
            }
        }
        private async Task<bool> ExisteAceptadoAsync(CloudTable table, string emisorId, string nombreXml)
        {
            string filterPartition = TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, emisorId);
            string filterXml = TableQuery.GenerateFilterCondition("ArchivoXml", QueryComparisons.Equal, nombreXml);
            string filterEstado = TableQuery.GenerateFilterCondition("Estado", QueryComparisons.Equal, "Aceptado");

            string filter = TableQuery.CombineFilters(
                                TableQuery.CombineFilters(filterPartition, TableOperators.And, filterXml),
                                TableOperators.And,
                                filterEstado
                            );

            var query = new TableQuery<DynamicTableEntity>().Where(filter);
            var result = await table.ExecuteQuerySegmentedAsync(query, null);

            return result.Results.Any();
        }

    }
}
