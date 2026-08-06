using EsavBe;
using EsavDa;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;

namespace EsavBr
{
    public class brFirma : brGenerico
    {
        public bool FirmaGuardar(beFirma beFirma, string EmisorId, out string Respuesta)
        {
            bool status = false;
            string palabraClave = "FIRMA";
            Respuesta = String.Empty;
            var carpeta = $"{EmisorId}/{palabraClave}/{DateTime.Today.Year}";

            try
            {
                connConfig.Open();
                if (beFirma.Data != null)
                {
                    var bytes = Convert.FromBase64String(beFirma.Data);
                    X509Certificate2 certificado = new X509Certificate2(bytes, beFirma.Clave);
                    if (SubirBlob(carpeta, beFirma.Nombre, StreamFromByte(bytes)).IsCompleted) status = true;
                    if (status)
                    {
                        status = new daEmisor().GuardarFirma(connConfig, beFirma, EmisorId);
                        Respuesta = "CORRECTA";
                    }
                }
                else
                {
                    status = new daEmisor().GuardarFirma(connConfig, beFirma, EmisorId);
                }

                connConfig.Dispose();
                connConfig.Close();

            }
            catch (Exception ex)
            {
                status = false;
                Respuesta = "INCORRECTA";
                _ = LogAsync("GuardarFirma", ex, this.GetType().ToString());
            }
            return status;
        }
        public string VerificarPassPFX(beFirma oFirma, string EmisorId)
        {
            string[] respuesta = { "-5", "Hubo un problema al generar la solicitud", "" };
            if (EmisorId == null)
            {
                return JsonConvert.SerializeObject(respuesta);
            }
            var carpeta = $"{EmisorId}/{"FIRMA"}/{DateTime.Today.Year}";
            byte[] bytes = null;
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    DescargaBlob(ms, carpeta.ToUpper(), $"{oFirma.Nombre}");
                    ms.Position = 0;
                    bytes = ms.ToArray();
                }

                X509Certificate2 certificado = new X509Certificate2(bytes, oFirma.Clave);
                if (certificado.HasPrivateKey) respuesta[0] = "Clave Válida";
                //File.WriteAllText("clave.txt", clave);
                //Environment.Exit(0);
                //i = i + 1;
            }
            catch (Exception ex)
            {
                respuesta[0] = "Clave No Válida";
            }
            return JsonConvert.SerializeObject(respuesta);
        }

    }
}
