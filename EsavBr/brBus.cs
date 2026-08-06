using EsavBe;
using EsavDa;
using Microsoft.WindowsAzure.Storage.Table;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static DGII_RD.E_CF_1_0;

namespace EsavBr
{
    public class brBus : brGenerico
    {
        public bool GuardarBus(string tipoDocumentoId, string objCola, string idemisor, int numero)
        {
            bool status = false;
            var carpeta = idemisor + '/' + DateTime.Now.Year + '/' + DateTime.Now.Month + '/' + DateTime.Now.Day;
            byte[] byteArray = Encoding.UTF8.GetBytes(objCola);
            Stream stream = new MemoryStream(byteArray);
            string[] serieC = { "B01", "B02", "B03", "B04", "B11", "B12", "B13", "B14", "B15", "B17" };

            try
            {
                DateTime fechaActual = DateTime.Now;
                var ruta = $"{idemisor}/{fechaActual.Year}/{fechaActual.Month}/{fechaActual.Day}";
                byte[] Asi1252 = Encoding.GetEncoding(1252).GetBytes(objCola);
                Stream str = new MemoryStream(Asi1252);

                AlmacenarCorreoyCxCComprador(objCola, idemisor); // PARA INSERTAR RP_CORREO Y RP_CXC_COMPRADOR

                //GuardarCompraDemo(objCola); // PARA INSERTAR RP_COMPRAS SOLO PARA DEMO

                switch (tipoDocumentoId.ToUpper())
                {
                    case "CT":
                        var CT = $"{idemisor}{tipoDocumentoId.ToUpper()}{numero.ToString("0000000000")}";
                        _ = SubirBlob(carpeta, $"{idemisor.Trim()}{tipoDocumentoId.ToUpper()}{numero.ToString("0000000000")}.json", str);
                        _ = EnviarCola_($"{"DO/" + ruta}/{CT}.json", tipoDocumentoId.ToLower()); status = true;
                        _ = EnviarColaReporte($"{"DO/" + ruta}/{CT}.json", tipoDocumentoId.ToLower());
                        break;

                    case "DC":
                        var DC = $"{idemisor}{tipoDocumentoId.ToUpper()}{numero.ToString("0000000000")}";
                        _ = SubirBlob(carpeta, $"{idemisor.Trim()}{tipoDocumentoId.ToUpper()}{numero.ToString("0000000000")}.json", str);
                        _ = EnviarCola_($"{"DO/" + ruta}/{DC}.json", tipoDocumentoId.ToLower()); status = true;
                        _ = EnviarBusReporte(tipoDocumentoId, objCola, "");
                        break;

                    case "CD":
                        var CD = $"{idemisor}{tipoDocumentoId.ToUpper()}{numero.ToString("0000000000")}";
                        _ = SubirBlob(carpeta, $"{idemisor.Trim()}{tipoDocumentoId.ToUpper()}{numero.ToString("0000000000")}.json", str);
                        _ = EnviarCola_($"{"DO/" + ruta}/{CD}.json", tipoDocumentoId.ToLower()); status = true;
                        _ = EnviarBusReporte(tipoDocumentoId, objCola, "");
                        break;

                    default:
                        if (serieC.Any(c => objCola.Contains(c)))
                        {
                            var nombre = $"{idemisor}{tipoDocumentoId}{numero.ToString("00000000")}";
                            _ = SubirBlob(carpeta, $"{idemisor.Trim()}{tipoDocumentoId.ToUpper()}{numero.ToString("00000000")}.json", str);
                            _ = EnviarColaCM($"{"DO/" + ruta}/{nombre}.json", tipoDocumentoId); status = true;
                            var tipodocu = TipoDoc(tipoDocumentoId);
                            _ = EnviarBusReporte(tipodocu, objCola, "");
                        }
                        else
                        {
                            var nombre = $"{idemisor}{"E" + tipoDocumentoId}{numero.ToString("0000000000")}";
                            _ = SubirBlob(carpeta, $"{idemisor.Trim()}{"E" + tipoDocumentoId.ToUpper()}{numero.ToString("0000000000")}.json", str);
                            if (ConsultarEmisorCerteOrTeste(idemisor) == "0")
                            {
                                _ = EnviarColaXML($"{"DO/" + ruta}/{nombre}.json", tipoDocumentoId.ToLower(), "0"); status = true;
                            }
                            else
                            {
                                _ = EnviarColaXML($"{"DO/" + ruta}/{nombre}.json", tipoDocumentoId.ToLower(), "1"); status = true;
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("GuardarBus", ex, this.GetType().ToString());
            }
            return status;
        }
        private string ExtraerValorSeguro(JObject jObj, string ruta)
        {
            var token = jObj.SelectToken(ruta);
            if (token == null)
                return "";

            if (token.Type == JTokenType.String ||
                token.Type == JTokenType.Integer ||
                token.Type == JTokenType.Float ||
                token.Type == JTokenType.Boolean)
            {
                return token.ToString();
            }

            if (token.Type == JTokenType.Object)
            {
                var valProp = token["Value"];
                if (valProp != null)
                    return valProp.ToString();
            }

            return "";
        }
        private string ConsultarEmisorCerteOrTeste(string RNC)
        {
            string tipo = string.Empty;

            try
            {
                using (connConfig)
                {
                    connConfig.Open();
                    tipo = new daEmisor().ConsultarCerteOrTeste(connConfig, RNC);
                    connConfig.Dispose();
                    connConfig.Close();
                }
            }
            catch (Exception ex)
            {
                _ = LogAsync("ConsultarEmisorCerteOrTeste", ex);
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }

            return tipo;
        }
        public void AlmacenarCorreoComprador(string _rncEmisor, string _rncComprador, string _razonSocial, string _correo, string tipoDoc, string emailCopias)
        {
            try
            {
                DynamicTableEntity register = new DynamicTableEntity
                {
                    PartitionKey = "COMPRADOR",
                    RowKey = $"{_rncComprador}",
                };


                register.Properties.Add("RncCliente", new EntityProperty(_rncComprador));
                register.Properties.Add("NombreCliente", new EntityProperty(_razonSocial));
                register.Properties.Add("CorreoCliente", new EntityProperty(_correo));
                register.Properties.Add("TipoDoc", new EntityProperty(tipoDoc));
                register.Properties.Add("CorreoCopiasCliente", new EntityProperty(emailCopias));
                register.Properties.Add("FechaCreacion", new EntityProperty(DateTime.Now.ToString("yyyy-MM-dd HH:mm-ss")));

                InsertarTabla($"RPCORREOS{_rncEmisor}", register);
            }
            catch (Exception ex)
            {
                _ = LogAsync("AlmacenarCorreoComprador", ex);
            }
        }
        public bool GuardarRCompras(eCF documento)
        {
            bool seGuardo = false;
            var fechaRecepcion = DateTime.Now;

            try
            {
                var eNCF = documento.Encabezado.IdDoc.eNCF.Value;
                string serie = eNCF.Substring(0, 3);
                string numero = eNCF.Substring(3, 10);
                var numeroParseado = int.Parse(numero);

                DateTime? fechaEmision = null;
                if (!string.IsNullOrEmpty(documento.Encabezado.Emisor.FechaEmision.SomeDateString))
                {
                    if (DateTime.TryParse(documento.Encabezado.Emisor.FechaEmision.SomeDateString,
                        new System.Globalization.CultureInfo("es-DO"),
                        System.Globalization.DateTimeStyles.None,
                        out var parsedDate))
                    {
                        fechaEmision = parsedDate;
                    }
                }

                var eNCFModificado = documento.InformacionReferencia == null
                    ? null
                    : documento.InformacionReferencia.NCFModificado.Value;

                string serieModificado = eNCFModificado == null ? "" : eNCFModificado.Substring(0, 3);

                conn.Open();
                seGuardo = new daRCompras().Guardar(conn, documento, serie, numeroParseado, serieModificado, fechaRecepcion);
                conn.Dispose();
                conn.Close();

                if (seGuardo)
                {
                    _ = new brProveedores().GuardarProveedores(new List<beProveedor>()
                    {
                        new beProveedor()
                        {
                            RncComprador = documento?.Encabezado?.Comprador?.RNCComprador?.Value ?? string.Empty,
                            RazonSocialProveedor = documento?.Encabezado?.Emisor?.RazonSocialEmisor?.Value ?? string.Empty,
                            RncProveedor = documento?.Encabezado?.Emisor?.RNCEmisor?.Value ?? string.Empty,
                            CorreoPrincial = documento?.Encabezado?.Comprador?.CorreoComprador?.Value ?? string.Empty,
                            Telefono = documento?.Encabezado?.Comprador?.TelefonoAdicional?.Value ?? string.Empty,
                            Cuenta = ListarBancoCaja(documento?.Encabezado?.Comprador?.RNCComprador?.Value ?? string.Empty).Where(x => x.Banc_EsCuentaPrincipal == true)?.Select(x => x.Banc_Id).FirstOrDefault(),
                            TipoDocProveedor = "2"
                        }
                    }, 1);
                }

            }
            catch (Exception ex)
            {
                _ = LogAsync("GuardarECF_ReporteEsavCompras", ex, this.GetType().ToString());
            }
            return seGuardo;
        }
        public List<beBancoCaja> ListarBancoCaja(string idEmisor)
        {
            List<beBancoCaja> bancoCaja = new List<beBancoCaja>();
            try
            {
                if (connConfig.State != ConnectionState.Open)
                    connConfig.Open();

                bancoCaja = new daGestionar().BancoCajaListar(connConfig, idEmisor);

                connConfig.Close();
            }
            catch (Exception ex)
            {
                _ = LogAsync("ListarBancoCaja", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return bancoCaja;
        }
        private void GuardarCompraDemo(string objCola)
        {
            var settings = new JsonSerializerSettings
            {
                DateParseHandling = DateParseHandling.None, // no intenta castear automático
                DateFormatHandling = DateFormatHandling.IsoDateFormat,
                Culture = new System.Globalization.CultureInfo("es-DO"),
                Error = (sender, args) =>
                {
                    args.ErrorContext.Handled = true;
                }
            };

            objCola = Regex.Replace(objCola, @"\d{1,2}/\d{1,2}/\d{4} \d{1,2}:\d{2}:\d{2} (AM|PM)",
                    m => DateTime.Parse(m.Value, new CultureInfo("en-US")).ToString("yyyy-MM-ddTHH:mm:ss"));

            var ecf = JsonConvert.DeserializeObject<eCF>(objCola, settings);
            _ = GuardarRCompras(ecf);
        }
        private void AlmacenarCorreoyCxCComprador(string objCola, string idEmisor)
        {
            var jObj = JObject.Parse(objCola);

            string rncEmisor = ExtraerValorSeguro(jObj, "Encabezado.Emisor.RNCEmisor");
            string rncComprador = ExtraerValorSeguro(jObj, "Encabezado.Comprador.RNCComprador");
            string razonSocial = ExtraerValorSeguro(jObj, "Encabezado.Comprador.RazonSocialComprador");
            string tipoDoc = ExtraerValorSeguro(jObj, "Encabezado.IdDoc.TipoeCF");
            string email = ExtraerValorSeguro(jObj, "Encabezado.Comprador.CorreoComprador");
            string emailCopias = ExtraerValorSeguro(jObj, "Encabezado.Comprador.CorreoCopiaComprador");

            var indicadorCuentaContable = ExtraerValorSeguro(jObj, "Encabezado.indicadorCuentaContable");

            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(rncComprador))
            {
                AlmacenarCorreoComprador(rncEmisor, rncComprador, razonSocial, email, tipoDoc, emailCopias);
            }
            if (bool.TryParse(indicadorCuentaContable, out bool generarCxC) && generarCxC)
            {
                new brCuentaxCobrar().CrearDataCxC(objCola, idEmisor);
            }
        }
    }
}
