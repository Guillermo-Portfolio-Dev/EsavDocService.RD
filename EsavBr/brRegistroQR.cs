using EsavBe;
using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;

namespace EsavBr
{
    public class brRegistroQR : brGenerico
    {
        public List<beRegistroQR> GenerarQR(string emisorId, int inicioMesa, int totalMesas, string identificador, string sede_id)
        {
            List<beRegistroQR> lMesas = new List<beRegistroQR>();
            beRegistroQR Mesa;
            var carpeta = $"{emisorId}/LISTA-MESAS-QR".ToUpper();
            var total = inicioMesa + totalMesas;
            var emisorIdStr = Convert.ToBase64String(Encoding.UTF8.GetBytes(emisorId));
            var identificadorStr = Convert.ToBase64String(Encoding.UTF8.GetBytes(identificador));
            var sedeIdStr = Convert.ToBase64String(Encoding.UTF8.GetBytes(sede_id));
            try
            {
                for (int i = inicioMesa; i < total; i++)
                {
                    Mesa = new beRegistroQR();
                    Mesa.numeroMesa = i;
                    var numeroMesaStr = Convert.ToBase64String(Encoding.UTF8.GetBytes(Mesa.numeroMesa.ToString()));
                    Mesa.identificador = identificador;
                    QrEncoder qrEncoder = new QrEncoder(ErrorCorrectionLevel.H);
                    var contenQr = RutaUrlQr.Replace("[rnc]", emisorIdStr).Replace("[nromesa]", numeroMesaStr).Replace("[nombre]", identificadorStr).Replace("[sede_id]", sedeIdStr);
                    QrCode qrCode = qrEncoder.Encode(contenQr);
                    var fCodeSize = new FixedCodeSize(500, QuietZoneModules.Two);
                    fCodeSize.QuietZoneModules = QuietZoneModules.Four;
                    GraphicsRenderer renderer = new GraphicsRenderer(fCodeSize, Brushes.Black, Brushes.White);
                    using (var ms = new MemoryStream())
                    {
                        renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, ms);
                        Mesa.QR = Convert.ToBase64String(ms.ToArray());
                        //_ = SubirBlob(carpeta, $"{emisorId.Trim()}-{Mesa.numeroMesa}.png", StreamFromByte(ms.ToArray()));
                    }
                    Mesa.UrlQr = contenQr;
                    lMesas.Add(Mesa);
                }
                _ = SubirBlob(carpeta, $"{emisorId.Trim()}.json", StreamFromString(JsonConvert.SerializeObject(lMesas)));
            }
            catch (Exception ex)
            {

                _ = LogAsync("GenerarQR", ex, this.GetType().ToString());
            }
            return lMesas;
        }
        public string GeneraListarQR(string emisorId, int inicioMesa, int finalMesa, int totalMesas, string identificador, string sede_id)
        {
            string[] respuesta = { "-5", "Hubo un problema al generar la solicitud" };
            if (emisorId == null && inicioMesa == 0)
            {
                return JsonConvert.SerializeObject(respuesta);
            }
            List<beRegistroQR> lMesas = new List<beRegistroQR>();
            beRegistroQR Mesa;
            var carpeta = $"{emisorId}/LISTA-MESAS-QR".ToUpper();
            finalMesa = inicioMesa + totalMesas - 1;
            try
            {
                respuesta[1] = $"Lista de Imágenes Qr generadas del {inicioMesa} al {finalMesa}";
                for (int i = inicioMesa; i <= totalMesas; i++)
                {
                    Mesa = new beRegistroQR();
                    Mesa.numeroMesa = i;
                    Mesa.identificador = identificador;
                    QrEncoder qrEncoder = new QrEncoder(ErrorCorrectionLevel.H);
                    var contenQr = RutaUrlQr.Replace("[rnc]", emisorId).Replace("[nromesa]", Convert.ToString(Mesa.numeroMesa)).Replace("[nombre]", identificador).Replace("[sede_id]", sede_id);
                    QrCode qrCode = qrEncoder.Encode(contenQr);
                    var fCodeSize = new FixedCodeSize(500, QuietZoneModules.Two);
                    fCodeSize.QuietZoneModules = QuietZoneModules.Four;
                    GraphicsRenderer renderer = new GraphicsRenderer(fCodeSize, Brushes.Black, Brushes.White);
                    using (var ms = new MemoryStream())
                    {
                        renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, ms);
                        Mesa.QR = Convert.ToBase64String(ms.ToArray());
                        //_ = SubirBlob(carpeta, $"{emisorId.Trim()}-{Mesa.numeroMesa}.png", StreamFromByte(ms.ToArray()));
                    }

                    lMesas.Add(Mesa);
                    if (SubirBlob(carpeta, $"{emisorId.Trim()}.json", StreamFromString(JsonConvert.SerializeObject(lMesas))).IsCompleted)
                    {
                        respuesta[0] = "0";
                    }
                }


            }
            catch (Exception ex)
            {

                _ = LogAsync("GenerarQR", ex, this.GetType().ToString());
            }
            return JsonConvert.SerializeObject(respuesta);
        }
    }
}
