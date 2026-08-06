using EsavBe;
using Microsoft.WindowsAzure.Storage.Table;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace EsavBr
{
    public class brCuentaxCobrar : brGenerico
    {
        public void CrearDataCxC(string objCola, string idemisor)
        {
            try
            {
                var jObj = JObject.Parse(objCola);
                string correlativo = ExtraerValorSeguro(jObj, "Encabezado.IdDoc.eNCF");
                string tipoDocumento = ExtraerValorSeguro(jObj, "Encabezado.IdDoc.DescripcionTipoeCF");
                string cliente = ExtraerValorSeguro(jObj, "Encabezado.Comprador.RazonSocialComprador");
                string fCreacion = ExtraerValorSeguro(jObj, "Encabezado.Emisor.FechaEmision");
                string fVencimiento = ExtraerValorSeguro(jObj, "Encabezado.IdDoc.FechaLimitePago");
                string total = ExtraerValorSeguro(jObj, "Encabezado.Totales.MontoTotal");
                string gravadoTotal = ExtraerValorSeguro(jObj, "Encabezado.Totales.MontoGravadoTotal");
                string totalItbis = ExtraerValorSeguro(jObj, "Encabezado.Totales.TotalITBIS");
                string tipoPago = ExtraerValorSeguro(jObj, "Encabezado.IdDoc.TipoPago");
                string cobrado = tipoPago == "2" ? "0" : ExtraerMontoPago(jObj, "Encabezado.IdDoc.TablaFormasPago");
                string moneda = ExtraerValorSeguro(jObj, "Encabezado.SimboloMoneda");
                string nroCuentaContable = ExtraerValorSeguro(jObj, "Encabezado.nroCuentaContable");
                string idCuentaContable = ExtraerValorSeguro(jObj, "Encabezado.cuentaContable");
                string rncComprador = ExtraerValorSeguro(jObj, "Encabezado.Comprador.RNCComprador");
                string direccionComprador = ExtraerValorSeguro(jObj, "Encabezado.Comprador.DireccionComprador");


                beCuentaxCobrar cuentaxCobrar = new beCuentaxCobrar();
                cuentaxCobrar.correlativo = correlativo;
                cuentaxCobrar.tipoDocumento = tipoDocumento;
                cuentaxCobrar.cliente = cliente;
                cuentaxCobrar.creacion = fCreacion;
                cuentaxCobrar.vencimiento = fVencimiento == "" ? fCreacion : fVencimiento;
                cuentaxCobrar.total = decimal.Parse(total);
                cuentaxCobrar.gravadoTotal = decimal.Parse(gravadoTotal);
                cuentaxCobrar.totalItbis = decimal.Parse(totalItbis);
                cuentaxCobrar.cobrado = decimal.Parse(cobrado);
                cuentaxCobrar.porCobrar = decimal.Parse(total) - decimal.Parse(cobrado);
                cuentaxCobrar.idCuentaContable = idCuentaContable;
                cuentaxCobrar.numeroCuentaContable = nroCuentaContable;
                cuentaxCobrar.moneda = moneda;
                cuentaxCobrar.rncComprador = rncComprador;
                cuentaxCobrar.direccionComprador = direccionComprador;
                cuentaxCobrar.monedaAbreviacion = moneda.Trim() == "RD$" ? "DOP" : moneda.Trim() == "$" ? "USD" : "EUR";

                GuardarCxC(cuentaxCobrar, idemisor);
            }
            catch (Exception ex)
            {
                _ = LogAsync("CrearDataCxC", ex);
            }
        }
        public void GuardarCxC(beCuentaxCobrar cuentaxCobrar, string rncEmisor)
        {
            string partitionKey = DateTime.Now.ToString("yyyy-MM-dd");
            string rowKey = $"{cuentaxCobrar.correlativo}";

            DynamicTableEntity entidad = new DynamicTableEntity(partitionKey, rowKey);

            void AsignarPropiedad(string key, string value)
            {
                if (!string.IsNullOrEmpty(value))
                    entidad.Properties[key] = new EntityProperty(value);
            }

            AsignarPropiedad("Correlativo", cuentaxCobrar.correlativo);
            AsignarPropiedad("TipoDocumento", cuentaxCobrar.tipoDocumento);
            AsignarPropiedad("Cliente", cuentaxCobrar.cliente);
            AsignarPropiedad("Creacion", $"{Convert.ToDateTime(cuentaxCobrar.creacion).ToString("dd/MM/yyyy")}");
            AsignarPropiedad("Vencimiento", $"{Convert.ToDateTime(cuentaxCobrar.vencimiento).ToString("dd/MM/yyyy")}");
            AsignarPropiedad("Total", $"{cuentaxCobrar.total}");
            AsignarPropiedad("TotalIbtis", $"{cuentaxCobrar.totalItbis}");
            AsignarPropiedad("GravadoTotal", $"{cuentaxCobrar.totalItbis}");
            AsignarPropiedad("Cobrado", $"{cuentaxCobrar.cobrado}");
            AsignarPropiedad("PorCobrar", $"{cuentaxCobrar.porCobrar}");
            AsignarPropiedad("IdCuentaContable", $"{cuentaxCobrar.idCuentaContable}");
            AsignarPropiedad("NroCuentaContable", cuentaxCobrar.numeroCuentaContable);
            AsignarPropiedad("NroCuentaContableMasked", EnmascararCuenta(cuentaxCobrar.numeroCuentaContable));
            AsignarPropiedad("Moneda", $"{cuentaxCobrar.moneda}");
            AsignarPropiedad("MonedaAbreviacion", $"{cuentaxCobrar.monedaAbreviacion}");
            AsignarPropiedad("RncComprador", $"{cuentaxCobrar.rncComprador}");
            AsignarPropiedad("DireccionComprador", $"{cuentaxCobrar.direccionComprador}");
            AsignarPropiedad("Estado", cuentaxCobrar.porCobrar == 0 ? "PAGADO" : "PENDIENTE");


            try
            {
                var table = TablaEsavdoc($"REPORTECXC{rncEmisor}");
                table.CreateIfNotExists();
                var operation = TableOperation.InsertOrMerge(entidad);
                table.Execute(operation);
            }
            catch (Exception ex)
            {
                _ = LogAsync("GuardarCxC", ex);
            }
        }
        public bool ActualizarCxC(List<beCuentaxCobrar> cuentaxCobrar, string rncEmisor)
        {
            try
            {
                DynamicTableEntity entidad = null;
                foreach (var cxc in cuentaxCobrar)
                {
                    string partitionKey = Convert.ToDateTime(cxc.creacion).ToString("yyyy-MM-dd");
                    string rowKey = cxc.correlativo;

                    entidad = new DynamicTableEntity(partitionKey, rowKey);

                    void AsignarString(string key, string value)
                    {
                        if (!string.IsNullOrEmpty(value))
                            entidad.Properties[key] = new EntityProperty(value);
                    }

                    AsignarString("IdCuentaContable", cxc.idCuentaContable);
                    AsignarString("NroCuentaContable", cxc.numeroCuentaContable);
                    AsignarString("NroCuentaContableMasked", EnmascararCuenta(cxc.numeroCuentaContable));

                    entidad.Properties["Cobrado"] = new EntityProperty((double)cxc.cobrado);
                    entidad.Properties["PorCobrar"] = new EntityProperty((double)cxc.porCobrar);
                    entidad.Properties["Estado"] = new EntityProperty(cxc.estado);


                    entidad.Properties["FechaModificacion"] = new EntityProperty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                    var table = TablaEsavdoc($"REPORTECXC{rncEmisor}");
                    table.CreateIfNotExists();
                    var operation = TableOperation.InsertOrMerge(entidad);
                    table.Execute(operation);
                }
                return true;


            }
            catch (Exception ex)
            {
                _ = LogAsync("ActualizarCxC", ex);
                return false;
            }
        }
        public bool GuardarHistorialCxC(beHistorialCxC historial)
        {
            string partitionKey = DateTime.Now.ToString("yyyy-MM-dd");
            string sufijo = Guid.NewGuid().ToString("N").Substring(0, 8);
            string rowKey = $"{historial.correlativo}-{sufijo}";

            DynamicTableEntity entidad = new DynamicTableEntity(partitionKey, rowKey);

            void AsignarPropiedad(string key, string value)
            {
                if (!string.IsNullOrEmpty(value))
                    entidad.Properties[key] = new EntityProperty(value);
            }

            AsignarPropiedad("FormaPago", historial.forma_pago);
            AsignarPropiedad("CuentaContable", historial.cuenta_contable);
            AsignarPropiedad("MontoTotalCobrar", $"{historial.monto_total_cobrar}");
            AsignarPropiedad("MontoPagado", $"{historial.monto_pagado}");
            AsignarPropiedad("Usuario", $"{historial.usuario}");
            AsignarPropiedad("ModalidadPago", $"{historial.modalidadPago}");
            AsignarPropiedad("NroOperacion", $"{historial.nroOperacion}");
            AsignarPropiedad("Fecha", $"{DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")}");

            try
            {
                var table = TablaEsavdoc($"HistorialPagoCXC{historial.rnc}");
                table.CreateIfNotExists();
                var operation = TableOperation.InsertOrMerge(entidad);
                table.Execute(operation);

                var guardo = ActualizarCxC_x_Historial(new beCuentaxCobrar { correlativo = historial.correlativo, porCobrar = historial.monto_total_cobrar, cobrado = historial.monto_pagado, creacion = historial.creacion }, historial.rnc);
                return guardo;
            }
            catch (Exception ex)
            {
                _ = LogAsync("GuardarHistorialCxC", ex);
                return false;
            }
        }
        private bool ActualizarCxC_x_Historial(beCuentaxCobrar cuentaxCobrar, string rncEmisor)
        {
            try
            {
                string rowKey = cuentaxCobrar.correlativo;
                var culture = new CultureInfo("es-PE");
                DateTime fechaCreacion = DateTime.Parse(cuentaxCobrar.creacion, culture);
                string partitionKey = fechaCreacion.ToString("yyyy-MM-dd");

                var table = TablaEsavdoc($"REPORTECXC{rncEmisor}");
                table.CreateIfNotExists();

                // Intentar recuperar el registro existente
                var retrieveOperation = TableOperation.Retrieve<DynamicTableEntity>(partitionKey, rowKey);
                var retrieveResult = table.Execute(retrieveOperation);
                var entidadExistente = retrieveResult.Result as DynamicTableEntity;

                // Si no existe el registro, retornar true (no hay nada que actualizar)
                if (entidadExistente == null)
                {
                    return true;
                }


                double cobradoActual = 0;
                double porCobrarActual = 0;

                // Manejar tanto String como Double para Cobrado
                if (entidadExistente.Properties.ContainsKey("Cobrado"))
                {
                    var cobradoProp = entidadExistente.Properties["Cobrado"];
                    if (cobradoProp.PropertyType == EdmType.Double)
                    {
                        cobradoActual = cobradoProp.DoubleValue ?? 0;
                    }
                    else if (cobradoProp.PropertyType == EdmType.String)
                    {
                        double.TryParse(cobradoProp.StringValue, out cobradoActual);
                    }
                }

                // Manejar tanto String como Double para PorCobrar
                if (entidadExistente.Properties.ContainsKey("PorCobrar"))
                {
                    var porCobrarProp = entidadExistente.Properties["PorCobrar"];
                    if (porCobrarProp.PropertyType == EdmType.Double)
                    {
                        porCobrarActual = porCobrarProp.DoubleValue ?? 0;
                    }
                    else if (porCobrarProp.PropertyType == EdmType.String)
                    {
                        double.TryParse(porCobrarProp.StringValue, out porCobrarActual);
                    }
                }

                // Calcular nuevos valores
                double montoCobrado = Convert.ToDouble(cuentaxCobrar.cobrado);
                double nuevoCobrado = cobradoActual + montoCobrado;
                double nuevoPorCobrar = porCobrarActual - montoCobrado;

                entidadExistente.Properties["Cobrado"] = new EntityProperty(nuevoCobrado);
                entidadExistente.Properties["PorCobrar"] = new EntityProperty(nuevoPorCobrar);
                entidadExistente.Properties["Estado"] = new EntityProperty(nuevoPorCobrar <= 0 ? "PAGADO" : "PENDIENTE");
                entidadExistente.Properties["FechaModificacion"] = new EntityProperty(DateTime.UtcNow);

                var operation = TableOperation.Replace(entidadExistente);
                table.Execute(operation);

                return true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("ActualizarCxC_x_Historial", ex);
                return false;
            }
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
        private string EnmascararCuenta(string cuenta)
        {
            if (string.IsNullOrEmpty(cuenta) || cuenta.Length <= 4)
                return cuenta;

            return new string('*', cuenta.Length - 4) + cuenta.Substring(cuenta.Length - 4);
        }
        public string ExtraerMontoPago(JObject jObj, string ruta)
        {
            var tablaFormasPago = jObj.SelectToken(ruta);
            if (tablaFormasPago == null) return "0.00";

            decimal total = 0;

            foreach (var item in tablaFormasPago.Children<JObject>())
            {
                var valorStr = item["MontoPago"]?["Value"]?.ToString();
                if (decimal.TryParse(valorStr, out var monto))
                {
                    total += monto;
                }
            }

            return total.ToString("0.00");
        }
    }
}
