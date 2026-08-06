using EsavBe;
using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace EsavBr
{
    public class brComprobanteEstadoCuenta : brGenerico
    {
        public bool Guardar(beEstadoCuentaObj Comprobante, out string Numero)
        {
            bool status = false;
            Numero = "";
            try
            {

                int correlativo = ObtenerSiguienteCorrelativoAsync(TablaEsavdoc($"EstadoCuentaCorrelativo"), Comprobante.eCabecera.rncEmisor);

                Comprobante.eCabecera.correlativo = $"EC{correlativo.ToString().PadLeft(10, '0')}";
                Numero = Comprobante.eCabecera.correlativo;
                var fechaE = DateTime.ParseExact(
                                Comprobante.eCabecera.fechaEmision,
                                "dd/MM/yyyy",
                                CultureInfo.InvariantCulture
                                );

                var nombre = $"{Comprobante.eCabecera.rncEmisor}{Comprobante.eCabecera.correlativo}";
                var ruta = $"{Comprobante.eCabecera.rncEmisor}/{fechaE.Year}/{fechaE.Month}/{fechaE.Day}/{nombre}";
                status = CrearRegistroEC(Comprobante);
                if (status)
                    _ = SubirJson(ruta, $"{nombre}.json", new MemoryStream(Encoding.GetEncoding(1252).GetBytes(new JavaScriptSerializer().Serialize(Comprobante))));
            }
            catch (Exception ex)
            {

                _ = LogAsync("GuardarEC", ex);
            }

            return status;
        }
        public bool GuardarPdf(string archivoBase64, string fechaEmision, string rnc, string correlativo)
        {
            bool status = false;
            try
            {
                if (string.IsNullOrWhiteSpace(archivoBase64))
                    throw new ArgumentException("El archivo PDF no puede estar vacío.", nameof(archivoBase64));

                byte[] archivoBytes = Convert.FromBase64String(archivoBase64);

                var fechaE = DateTime.ParseExact(
                                fechaEmision,
                                "dd/MM/yyyy",
                                CultureInfo.InvariantCulture
                                );

                var nombre = $"{rnc}{correlativo}";
                var ruta = $"{rnc}/{fechaE.Year}/{fechaE.Month}/{fechaE.Day}";

                using (var ms = new MemoryStream(archivoBytes))
                {
                    _ = SubirBlob(ruta, $"{nombre}.pdf", ms);
                }

                status = true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("GuardarPdf", ex);
            }

            return status;
        }
        public int ObtenerSiguienteCorrelativoAsync(CloudTable tabla, string idEmisor)
        {
            var retrieveOperation = TableOperation.Retrieve<CorrelativoEntity>("CORRELATIVOEC", idEmisor);
            tabla.CreateIfNotExists();
            var result = tabla.Execute(retrieveOperation);
            CorrelativoEntity entity = result.Result as CorrelativoEntity;

            if (entity == null)
            {
                entity = new CorrelativoEntity(idEmisor)
                {
                    UltimoCorrelativo = 1
                };
                var insertOperation = TableOperation.Insert(entity);
                tabla.Execute(insertOperation);
            }
            else
            {
                entity.UltimoCorrelativo += 1;
                var replaceOperation = TableOperation.Replace(entity);
                tabla.Execute(replaceOperation);
            }

            return entity.UltimoCorrelativo;
        }
        public class CorrelativoEntity : TableEntity
        {
            public CorrelativoEntity(string idEmisor)
            {
                PartitionKey = "CORRELATIVOEC";
                RowKey = idEmisor;
            }

            public CorrelativoEntity() { }

            public int UltimoCorrelativo { get; set; }
        }
        private bool CrearRegistroEC(beEstadoCuentaObj Comprobante)
        {
            bool status = false;
            try
            {
                DynamicTableEntity register = new DynamicTableEntity();

                register.PartitionKey = DateTime.Now.ToString("yyyy-MM-dd");
                register.RowKey = $"{Comprobante.eCabecera.rncEmisor}{Comprobante.eCabecera.correlativo}";

                register.Properties.Add("RncCliente", new EntityProperty(Comprobante.lDetalle.FirstOrDefault().rnc));
                register.Properties.Add("RazonSocialCliente", new EntityProperty(Comprobante.lDetalle.FirstOrDefault().razonSocial));
                register.Properties.Add("Correlativo", new EntityProperty($"{Comprobante.eCabecera.correlativo}"));
                register.Properties.Add("FechaEmision", new EntityProperty(Comprobante.eCabecera.fechaEmision));
                register.Properties.Add("FechaPago", new EntityProperty(Comprobante.lDetalle.FirstOrDefault().fechaPago));
                register.Properties.Add("MontoTotalDolares", new EntityProperty(Comprobante.eTotal.tImporteTotalDolares));
                register.Properties.Add("MontoTotalEuros", new EntityProperty(Comprobante.eTotal.tImporteTotalEuros));
                register.Properties.Add("MontoTotalPesos", new EntityProperty(Comprobante.eTotal.tImporteTotalPesos));

                status = InsertarOActualizarTabla(TablaEsavdoc($"EC{Comprobante.eCabecera.rncEmisor}"), register);
            }
            catch (Exception ex)
            {
                _ = LogAsync("CrearRegistroEC", ex);
            }

            return status;
        }
    }
}
