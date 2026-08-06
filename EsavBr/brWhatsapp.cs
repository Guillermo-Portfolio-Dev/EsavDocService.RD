using EsavBe;
using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace EsavBr
{
    public class brWhatsapp : brGenerico
    {
        //private static readonly byte[] Key = Convert.FromBase64String("z5fZqPjHNsPXL1q65Q4pXKJ5EjTmnRt4P3g6G+zKJgA=");
        private static readonly byte[] IV = Convert.FromBase64String("8R3r+PwMnOQsAyWxQPU1AA==");
        private const string Alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
        private static readonly string Key = "8R3r+PwMnOQsAyWxQPU1AA==";
        //string _Key = "8R3r+PwMnOQsAyWxQPU1AA==";

        public bool GuardarEnvioWhatsapp(beWhatsapp data, out string link)
        {
            link = string.Empty;
            bool status = false;
            string partitionKey = DateTime.Now.ToString("yyyy-MM-dd");
            string rowKey = Guid.NewGuid().ToString();

            DynamicTableEntity entidad = new DynamicTableEntity(partitionKey, rowKey);

            void AsignarPropiedad(string key, string value)
            {
                if (!string.IsNullOrEmpty(value))
                    entidad.Properties[key] = new EntityProperty(value);
            }

            AsignarPropiedad("Numero", data.Numero);
            AsignarPropiedad("Rnc", data.Rnc);
            AsignarPropiedad("RazonSocial", data.RazonSocial);
            AsignarPropiedad("ArchivoPDF", $"{data.Archivo}");
            AsignarPropiedad("FechaSolicitud", DateTime.UtcNow.ToString("dd-MM-yyyy HH:mm:ss"));
            AsignarPropiedad("Usuario", data.Usuario);

            var azureUrl = ObtenerUrlAzureBlob(data.Rnc, data.Fecha, data.Archivo);
            AsignarPropiedad("UrlBlob", azureUrl);

            //link = Encriptar(azureUrl);
            link = Encrypt(azureUrl);
            //var desc = Decrypt(link);


            try
            {
                var table = TablaEsavdoc($"RegistroWhatsapp{data.Rnc}");
                table.CreateIfNotExists();
                var operation = TableOperation.InsertOrMerge(entidad);
                table.Execute(operation);
                status = true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("GuardarEnvioWhatsapp", ex);
            }

            return status;
        }

        static string Encrypt(string plainText)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(Key);
                aes.IV = new byte[16];

                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                    cs.Write(plainBytes, 0, plainBytes.Length);
                    cs.FlushFinalBlock();

                    // Convertimos el resultado en Base64 para acortar la longitud
                    return Convert.ToBase64String(ms.ToArray())
                        .Replace("+", "-") // Evitamos caracteres problemáticos en URLs
                        .Replace("/", "_")
                        .Replace("=", ""); // Eliminamos padding
                }
            }
        }

        static string Decrypt(string encryptedText)
        {
            // Restauramos los caracteres especiales de Base64
            encryptedText = encryptedText.Replace("-", "+").Replace("_", "/");
            int padding = encryptedText.Length % 4;
            if (padding > 0) encryptedText += new string('=', 4 - padding);

            byte[] bytes = Convert.FromBase64String(encryptedText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(Key);
                aes.IV = new byte[16];

                using (MemoryStream ms = new MemoryStream(bytes))
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (StreamReader reader = new StreamReader(cs))
                {
                    return reader.ReadToEnd();
                }
            }
        }
    }
}
