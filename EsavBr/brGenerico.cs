using System;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Text;
using EsavBe;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Table;
using Microsoft.ServiceBus.Messaging;
using Microsoft.WindowsAzure.Storage.Blob;
using System.Threading;
using System.Collections.Generic;
using Microsoft.WindowsAzure.Storage.Queue;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using Azure.Storage.Blobs.Specialized;
using System.Globalization;

namespace EsavBr
{
    public class brGenerico
    {
        private static string _CadenaEsavDocConfig = ConfigurationManager.ConnectionStrings["dbEsavDocConfig"].ConnectionString;
        protected internal SqlConnection connConfig = new SqlConnection(_CadenaEsavDocConfig);

        private static string _CadenaEsavDoc = ConfigurationManager.ConnectionStrings["dbEsavDoc"].ConnectionString;
        protected internal SqlConnection conn = new SqlConnection(_CadenaEsavDoc);

        protected SqlConnection CrearConexion()
        {
            return new SqlConnection(_CadenaEsavDoc);
        }
        protected SqlConnection CrearConexionConfig()
        {
            return new SqlConnection(_CadenaEsavDocConfig);
        }

        //private static string _CadenaEsavDocPay = ConfigurationManager.ConnectionStrings["dbEsavPayDom"].ConnectionString;
        //protected internal SqlConnection connPay = new SqlConnection(_CadenaEsavDocPay);/*SOLO PARA DEMO*/

        public static string ruta = AppDomain.CurrentDomain.BaseDirectory + ConfigurationManager.AppSettings["RutaLog"];
        public static string rutaSeguimiento = AppDomain.CurrentDomain.BaseDirectory + ConfigurationManager.AppSettings["RutaLogSeguimiento"];
        private static string ConexionStorage = ConfigurationManager.AppSettings["ConnStorage"];
        private static string CadenaBus = ConfigurationManager.AppSettings["ConnBus"];
        private static string ConexionStorageDom = ConfigurationManager.AppSettings["ConnStorageDom"];
        protected static string dbBaseDefault = ConfigurationManager.AppSettings["dbBaseDefault"];
        private static string RutaStorage = ConfigurationManager.AppSettings["BaseStorage"];
        private static string ContenedorStorage = ConfigurationManager.AppSettings["ContenedorStorage"];
        public static string RutaUrlQr = ConfigurationManager.AppSettings["RutaUrlQr"];

        protected static async Task LogAsync(string titulo, Exception ex, string getType = "")
        {
            using (StreamWriter log = new StreamWriter(ruta, true))
            {
                await log.WriteLineAsync($"-------------{titulo} ---------------");
                await log.WriteLineAsync(DateTime.Now.ToString());
                await log.WriteLineAsync(getType + "-" + ex.TargetSite.Name);
                await log.WriteLineAsync(ex.Message);
                await log.WriteLineAsync(ex.StackTrace);
                await log.WriteLineAsync("---------------------------------------");
            }
        }
        public async Task LogSeguimiento(string titulo)
        {
            using (StreamWriter log = new StreamWriter(rutaSeguimiento, true))
            {
                await log.WriteLineAsync($"-------------{titulo} ---------------");
                await log.WriteLineAsync(DateTime.Now.ToString());
            }
        }

        public static byte[] getSha512Hash(string valor)
        {
            byte[] result = null;
            // Create a SHA256   
            using (SHA512 sha622Hash = SHA512.Create())
            {
                result = sha622Hash.ComputeHash(Encoding.UTF8.GetBytes(valor));
            }
            return result;
        }
        public bool DeleteEntityAsync(string tabla, string columna, string key)
        {
            bool mensaje = false;
            beResumen resumen = new beResumen();
            try
            {
                var account = CloudStorageAccount.Parse(ConexionStorage);
                var client = account.CreateCloudTableClient();
                var table = client.GetTableReference(tabla);
                var condition = TableQuery.GenerateFilterCondition(columna, QueryComparisons.Equal, key);
                TableOperation deleteOperation = TableOperation.Delete(resumen);
                TableResult result = table.ExecuteAsync(deleteOperation).Result;
            }
            catch (Exception)
            {
                throw;
            }
            return mensaje;
        }
        public async Task EnviarBus(string ColaNombre, string ColaMensaje)
        {
            QueueClient QueueClient = QueueClient.CreateFromConnectionString(CadenaBus, $"xmlrd-web-{ColaNombre.ToLower()}");
            try
            {
                var message = new BrokeredMessage(new MemoryStream(Encoding.UTF8.GetBytes(ColaMensaje)));
                QueueClient.SendAsync(message).Wait();
            }
            catch (Exception ex)
            {
                _ = LogAsync("EnviarBus", ex);
            }
            finally
            {
                await QueueClient.CloseAsync();
            }
        }
        public async Task EnviarBusPDF(string ColaNombre, string ColaMensaje)
        {
            try
            {

                QueueClient QueueClient = QueueClient.CreateFromConnectionString(CadenaBus, $"pdfrd-web-{ColaNombre.ToLower()}");
                var message = new BrokeredMessage(new MemoryStream(Encoding.UTF8.GetBytes(ColaMensaje)));
                await QueueClient.SendAsync(message);
                await QueueClient.CloseAsync();
            }
            catch (Exception ex)
            {
                _ = LogAsync("EnviarBus", ex);
            }
        }
        public async Task<Uri> SubirBlob(string carpeta, string nombre, Stream data)
        {
            try
            {
                var container = ObtenerContenedor();
                var folder = container.GetDirectoryReference($"{RutaStorage}/{carpeta}");
                var blockBlob = folder.GetBlockBlobReference(nombre);

                var upload = blockBlob.UploadFromStreamAsync(data);
                while (upload.Status != TaskStatus.RanToCompletion)
                {
                    Thread.Sleep(500);
                }

                return blockBlob.Uri;
            }
            catch (Exception ex)
            {
                _ = LogAsync("SubirContenedor", ex, this.GetType().ToString());
                return new Uri("");
            }
        }
        private CloudBlobContainer ObtenerContenedor()
        {
            var storageAccount = CloudStorageAccount.Parse(ConexionStorageDom);
            var client = storageAccount.CreateCloudBlobClient();
            var container = client.GetContainerReference(ContenedorStorage);
            var returnData = container.CreateIfNotExistsAsync();
            while (returnData.Status != TaskStatus.RanToCompletion)
            {
                Thread.Sleep(500);
            }
            return container;
        }
        public static Stream StreamFromString(string s)
        {
            return new MemoryStream(new UTF8Encoding(false).GetBytes(s)); // UTF-8 sin BOM
        }
        public async Task EnviarCola(string ColaNombre, string ColaMensaje)
        {
            try
            {
                Azure.Storage.Queues.QueueClient queue = new Azure.Storage.Queues.QueueClient(ConexionStorageDom, $"{ColaNombre.ToLower()}");
                await queue.CreateIfNotExistsAsync();
                queue.SendMessage(Convert.ToBase64String(Encoding.UTF8.GetBytes(ColaMensaje)));

            }
            catch (Exception ex)
            {
                _ = LogAsync("EnviarCola", ex, this.GetType().ToString());
            }
        }
        public async Task EnviarColaXML(string ColaNombre, string ColaMensaje, string Tipo)
        {
            try
            {
                Azure.Storage.Queues.QueueClient queue = new Azure.Storage.Queues.QueueClient(ConexionStorageDom, Tipo == "0" ? $"xmlrd-web-{ColaMensaje}" : $"xmlrd-web-{ColaMensaje}-certecf");
                await queue.CreateIfNotExistsAsync();
                queue.SendMessage(Convert.ToBase64String(Encoding.UTF8.GetBytes(ColaNombre)));

            }
            catch (Exception ex)
            {
                _ = LogAsync("EnviarCola", ex, this.GetType().ToString());
            }
        }
        public async Task EnviarColaCM(string ColaNombre, string ColaMensaje)
        {
            try
            {
                Azure.Storage.Queues.QueueClient queue = new Azure.Storage.Queues.QueueClient(ConexionStorageDom, $"web-bus-{ColaMensaje}");
                await queue.CreateIfNotExistsAsync();
                queue.SendMessage(Convert.ToBase64String(Encoding.UTF8.GetBytes(ColaNombre)));

            }
            catch (Exception ex)
            {
                _ = LogAsync("EnviarCola", ex, this.GetType().ToString());
            }
        }
        public async Task EnviarBusReporte(string ColaNombre, string ColaMensaje, string nombre)
        {
            try
            {
                Microsoft.ServiceBus.Messaging.QueueClient QueueClient = Microsoft.ServiceBus.Messaging.QueueClient.CreateFromConnectionString(CadenaBus, $"rcrd-{dbBaseDefault.ToLower()}-{ColaNombre.ToLower()}");
                var message = new BrokeredMessage(new MemoryStream(Encoding.UTF8.GetBytes(ColaMensaje)));
                QueueClient.Send(message);
                QueueClient.Close();
            }
            catch (Exception ex)
            {
                _ = LogAsync("EnviarBusReporte", ex, this.GetType().ToString());
            }
        }
        public async Task EnviarCola_(string ColaMensaje, string TipoDoc)
        {
            try
            {
                Azure.Storage.Queues.QueueClient queue = new Azure.Storage.Queues.QueueClient(ConexionStorageDom, $"web-bus-{TipoDoc}");
                await queue.CreateIfNotExistsAsync();
                queue.SendMessage(Convert.ToBase64String(Encoding.UTF8.GetBytes(ColaMensaje)));

            }
            catch (Exception ex)
            {
                _ = LogAsync("EnviarCola", ex, this.GetType().ToString());
            }
        }
        public async Task EnviarColaReporte(string ColaMensaje, string TipoDoc)
        {
            try
            {
                Azure.Storage.Queues.QueueClient queue = new Azure.Storage.Queues.QueueClient(ConexionStorageDom, $"web-reporte-{TipoDoc}");
                await queue.CreateIfNotExistsAsync();
                queue.SendMessage(Convert.ToBase64String(Encoding.UTF8.GetBytes(ColaMensaje)));

            }
            catch (Exception ex)
            {
                _ = LogAsync("EnviarColaReporte", ex, this.GetType().ToString());
            }
        }
        public static Stream StreamFromByte(byte[] s)
        {
            var stream = new MemoryStream();
            stream = new MemoryStream(s);
            stream.Position = 0;
            return stream;
        }
        public async Task DescargaBlobAsync(Stream outputStream, string carpeta, string archivo)
        {
            var container = ObtenerContenedor();
            await container.FetchAttributesAsync();

            var folder = container.GetDirectoryReference($"{RutaStorage}/{carpeta}");
            var blockBlob = folder.GetBlockBlobReference(archivo);

            if (!await blockBlob.ExistsAsync())
                return;

            await blockBlob.DownloadToStreamAsync(outputStream);
        }
        public void DescargaBlob(Stream outPutStream, string carpeta, string archivo)
        {
            var container = ObtenerContenedor();
            container.FetchAttributes();

            var folder = container.GetDirectoryReference($"{RutaStorage}/{carpeta}");
            var blockBlob = folder.GetBlockBlobReference(archivo);

            if (!blockBlob.Exists())
            {
                return;
            }

            blockBlob.FetchAttributes();
            int bufferLength = 1 * 1024 * 1024;
            long blobRemainingLength = blockBlob.Properties.Length;
            Queue<KeyValuePair<long, long>> queues = new Queue<KeyValuePair<long, long>>();
            long offset = 0;

            while (blobRemainingLength > 0)
            {
                long chunkLength = (long)Math.Min(bufferLength, blobRemainingLength);
                queues.Enqueue(new KeyValuePair<long, long>(offset, chunkLength));
                offset += chunkLength;
                blobRemainingLength -= chunkLength;
            }
            Parallel.ForEach(queues,
                new ParallelOptions()
                {
                    MaxDegreeOfParallelism = 10
                }, (queue) =>
                {
                    using (var ms = new MemoryStream())
                    {
                        blockBlob.DownloadRangeToStream(ms, queue.Key, queue.Value);
                        lock (outPutStream)
                        {
                            outPutStream.Position = queue.Key;
                            var bytes = ms.ToArray();
                            outPutStream.Write(bytes, 0, bytes.Length);
                        }
                    }
                });
        }
        public bool EliminarBlob(string carpeta, string archivo)
        {
            try
            {
                var container = ObtenerContenedor();
                var folder = container.GetDirectoryReference($"{carpeta}");
                try
                {
                    var blockBlob = folder.GetBlobReference(archivo);
                    blockBlob.DeleteIfExists();
                }
                catch (Exception)
                {
                    return true;
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool InsertarTabla(string tabla, DynamicTableEntity dato)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("es-DO");
            bool data = false;

            var account = CloudStorageAccount.Parse(ConexionStorageDom);
            var client = account.CreateCloudTableClient();
            var table = client.GetTableReference(tabla);
            try
            {
                table.CreateIfNotExists();
                TableOperation insertOperation = TableOperation.InsertOrReplace(dato);
                table.Execute(insertOperation);
                data = true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("InsertarTabla", ex, this.GetType().ToString());
            }
            return data;
        }
        public bool InsertarTabla(string tabla, beResumenReporte dato)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("es-PE");
            bool data = false;

            var account = CloudStorageAccount.Parse(ConexionStorageDom);
            var client = account.CreateCloudTableClient();
            var table = client.GetTableReference(tabla);
            try
            {
                table.CreateIfNotExists();
                TableOperation insertOperation = TableOperation.InsertOrReplace(dato);
                table.Execute(insertOperation);
                data = true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("InsertarTabla", ex, this.GetType().ToString());
            }
            return data;
        }
        public bool InsertarTabla(string tabla, beCorrelativo dato)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("es-PE");
            bool data = false;

            var account = CloudStorageAccount.Parse(ConexionStorageDom);
            var client = account.CreateCloudTableClient();
            var table = client.GetTableReference(tabla);
            try
            {
                table.CreateIfNotExists();
                TableOperation insertOperation = TableOperation.InsertOrReplace(dato);
                table.Execute(insertOperation);
                data = true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("InsertarTabla", ex, this.GetType().ToString());
            }
            return data;
        }
        public List<DynamicTableEntity> ListarTabla(string tabla, string columna, string key)
        {

            var condition = TableQuery.GenerateFilterCondition(columna, QueryComparisons.Equal, key);
            var query = new TableQuery<DynamicTableEntity>().Where(condition);
            var token = new TableContinuationToken();

            var account = CloudStorageAccount.Parse(ConexionStorageDom);
            var client = account.CreateCloudTableClient();
            var table = client.GetTableReference(tabla);
            var lst = table.ExecuteQuerySegmentedAsync(query, token).Result;
            return lst.Results;
        }
        public bool InsertarOActualizarTabla(CloudTable table, DynamicTableEntity dato)
        {
            bool data = false;
            try
            {
                table.CreateIfNotExists();
                Type _type = dato.GetType();
                var entity = new DynamicTableEntity();
                TableOperation insertOperation = TableOperation.InsertOrMerge(dato);
                table.Execute(insertOperation);
                data = true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("InsertarOActualizarTabla", ex);
            }
            return data;
        }
        public async Task<bool> InsertarOActualizarTablaAsync(CloudTable table, DynamicTableEntity dato)
        {
            try
            {
                await table.CreateIfNotExistsAsync();

                var insertOrMergeOperation = TableOperation.InsertOrMerge(dato);
                await table.ExecuteAsync(insertOrMergeOperation);

                return true;
            }
            catch (Exception ex)
            {
                await LogAsync("InsertarOActualizarTablaAsync", ex);
                return false;
            }
        }
        public static CloudTable TablaEsavdoc(string tabla)
        {
            var account = CloudStorageAccount.Parse(ConexionStorageDom);
            var client = account.CreateCloudTableClient();
            return client.GetTableReference(tabla);
        }
        public bool EliminarRegistroTabla(CloudTable table, string partitionKey, string rowKey, string etag)
        {
            bool eliminar = false;
            try
            {
                table.Execute(TableOperation.Delete(new TableEntity(partitionKey, rowKey) { ETag = etag }));
                eliminar = true;
                return eliminar;
            }
            catch (Exception ex)
            {
                _ = LogAsync("EliminarRegistroTabla", ex);
                eliminar = false;
            }
            return eliminar;
        }
        public bool ActualizarEntidadTabla(string nombreTabla, DynamicTableEntity entidad)
        {
            try
            {
                var account = CloudStorageAccount.Parse(ConexionStorageDom);
                var client = account.CreateCloudTableClient();
                var table = client.GetTableReference(nombreTabla);

                var updateOperation = TableOperation.Merge(entidad);
                table.Execute(updateOperation);

                return true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("ActualizarEntidadTabla", ex);
                return false;
            }
        }
        public void AddMessage(CloudQueue Queue, string contenido, TimeSpan? timeToLive = null)
        {

            if (Queue.Exists())
            {
                CloudQueueMessage message = new CloudQueueMessage(contenido);
                Queue.AddMessage(message, timeToLive);
            }
        }
        public static CloudQueue QueueEsavdoc(string QueueName)
        {
            // Instantiate a QueueClient which will be used to create and manipulate the queue
            var storageAccount = CloudStorageAccount.Parse(ConexionStorageDom);
            var client = storageAccount.CreateCloudQueueClient();
            CloudQueue cola = client.GetQueueReference(QueueName);

            var returnData = cola.CreateIfNotExistsAsync();
            while (returnData.Status != TaskStatus.RanToCompletion)
            {
                System.Threading.Thread.Sleep(500);
            }

            if (cola.Exists()) return cola;
            else return null;
        }
        public List<DynamicTableEntity> ListarTabla(string tabla, List<beFilterConditionTable> conditions)
        {
            try
            {
                List<DynamicTableEntity> lEntities = new List<DynamicTableEntity>();

                string conditionComplex = null;
                string condition = null;
                int cantidad = conditions.Count;

                for (int i = 0; i < cantidad; i++)
                {
                    if (i == 0)
                    {
                        conditionComplex = TableQuery.GenerateFilterCondition(conditions[i].Columna, conditions[i].OComparation, conditions[i].Value);
                    }
                    else
                    {
                        condition = TableQuery.GenerateFilterCondition(conditions[i].Columna, conditions[i].OComparation, conditions[i].Value);
                        conditionComplex = TableQuery.CombineFilters(conditionComplex, conditions[i].Operator, condition);
                    }
                }
                var account = CloudStorageAccount.Parse(ConexionStorageDom);
                var client = account.CreateCloudTableClient();
                var table = client.GetTableReference(tabla);
                var query = new TableQuery<DynamicTableEntity>().Where(conditionComplex);
                var token = new TableContinuationToken();

                do
                {
                    var queryExec = table.ExecuteQuerySegmented(query, token);
                    lEntities.AddRange(queryExec.Results);
                    token = queryExec.ContinuationToken;
                } while (token != null);

                return lEntities;
            }
            catch (Exception ex)
            {
                _ = LogAsync("ListarTabla", ex, this.GetType().ToString());
                return null;
            }

        }
        public static Uri GetServiceSasUriForBlob(BlobClient blobClient, string storedPolicyName = null)
        {
            // Check whether this BlobClient object has been authorized with Shared Key.
            if (blobClient.CanGenerateSasUri)
            {
                // Create a SAS token that's valid for one hour.
                BlobSasBuilder sasBuilder = new BlobSasBuilder()
                {
                    BlobContainerName = blobClient.GetParentBlobContainerClient().Name,
                    BlobName = blobClient.Name,
                    Resource = "b"
                };

                if (storedPolicyName == null)
                {
                    sasBuilder.ExpiresOn = DateTimeOffset.UtcNow.AddYears(1);
                    sasBuilder.SetPermissions(BlobSasPermissions.Read);
                }
                else
                {
                    sasBuilder.Identifier = storedPolicyName;
                }

                Uri sasUri = blobClient.GenerateSasUri(sasBuilder);
                return sasUri;
            }
            else
            {
                Console.WriteLine(@"BlobClient must be authorized with Shared Key 
                          credentials to create a service SAS.");
                return null;
            }
        }
        public static BlobClient GetBlob(string BlobName)
        {
            return new BlobClient(ConexionStorageDom, ContenedorStorage, BlobName);
        }
        public static void SubirBlob(BlobClient blob, Stream stream)
        {
            blob.Upload(stream, true);
        }
        public async Task<Uri> SubirJson(string carpeta, string nombre, Stream data)
        {
            try
            {
                var container = ObtenerContenedorEsavDoc();
                var folder = container.GetDirectoryReference($"{RutaStorage}/{carpeta}");
                var blockBlob = folder.GetBlockBlobReference(nombre);

                var upload = blockBlob.UploadFromStreamAsync(data);
                while (upload.Status != TaskStatus.RanToCompletion)
                {
                    Thread.Sleep(500);
                }

                return blockBlob.Uri;
            }
            catch (Exception ex)
            {
                _ = LogAsync($"SubirBlob [{RutaStorage}/{carpeta}/{nombre}]", ex);
                return new Uri("");
            }
        }
        private CloudBlobContainer ObtenerContenedorEsavDoc()
        {
            var storageAccount = CloudStorageAccount.Parse(ConexionStorageDom);
            var client = storageAccount.CreateCloudBlobClient();
            var container = client.GetContainerReference(ContenedorStorage);
            var returnData = container.CreateIfNotExistsAsync();
            while (returnData.Status != TaskStatus.RanToCompletion)
            {
                Thread.Sleep(500);
            }
            return container;
        }
        public string TipoDoc(string tipo)
        {
            switch (tipo)
            {
                case "01": return "31";
                case "02": return "32";
                case "03": return "33";
                case "04": return "34";
                case "11": return "41";
                case "13": return "43";
                case "14": return "44";
                case "15": return "45";
                case "17": return "47";
                default: return "";
            }
        }
        public string ObtenerUrlAzureBlob(string rnc, string fecha, string archivo)
        {
            DateTime _fecha = DateTime.ParseExact(fecha, "ddMMyyyy", CultureInfo.GetCultureInfo("es-Do"));
            string blobName = $"DO/{rnc}/{_fecha.Year}/{_fecha.Month}/{_fecha.Day}/{archivo}";

            BlobServiceClient blobServiceClient = new BlobServiceClient(ConexionStorage);
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(ContenedorStorage);
            BlobClient blobClient = containerClient.GetBlobClient(blobName);

            BlobSasBuilder sasBuilder = new BlobSasBuilder()
            {
                BlobContainerName = ContenedorStorage,
                BlobName = blobName,
                Resource = "b",
                StartsOn = DateTimeOffset.UtcNow,
                ExpiresOn = DateTimeOffset.UtcNow.AddDays(7)
            };
            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            string sasToken = blobClient.GenerateSasUri(sasBuilder).Query;
            return $"{blobClient.Uri}{sasToken}";
        }
        public async Task<bool> InsertarOActualizarTablaAsyncTransferencia(CloudTable table, DynamicTableEntity dato)
        {
            bool data = false;
            try
            {
                _ = await table.CreateIfNotExistsAsync();
                Type _type = dato.GetType();
                var entity = new DynamicTableEntity();
                TableOperation insertOperation = TableOperation.InsertOrMerge(dato);
                table.ExecuteAsync(insertOperation).Wait();
                data = true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("InsertarOActualizarTabla", ex);
            }
            return data;
        }
    }
}
