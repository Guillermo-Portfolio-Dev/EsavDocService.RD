using EsavBe;
using EsavDa;
using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EsavBr
{
    public class brFacturacion : brGenerico
    {
        public bool GuardarFacturacionConfig(beFacturacion data, string idEmisor)
        {
            bool status = false;
            try
            {
                using (connConfig)
                {
                    connConfig.Open();
                    status = new daFacturacion().Guardar(connConfig, data, idEmisor);
                    connConfig.Dispose();
                    connConfig.Close();
                }
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("GuardarFacturacionConfig", ex);
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return status;
        }
        public bool GuardarFacturacionPago(beRegistroPagoFacturas data)
        {
            bool status = false;
            try
            {
                using (connConfig)
                {
                    connConfig.Open();
                    status = new daFacturacion().GuardarFacturacionPago(connConfig, data);
                    connConfig.Dispose();
                    connConfig.Close();
                }
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("GuardarFacturacionPago", ex);
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return status;
        }
        public bool ActualizarFacturacionPagoStorage(beRegistroPagoFacturas data)
        {
            bool status = false;
            DynamicTableEntity entidad = null;

            var entidades = ListarTabla($"RP132035305", new List<beFilterConditionTable> {
                    new beFilterConditionTable() {Columna="RowKey",Value=$"31-{data.Serie}{data.Numero.PadLeft(10,'0')}",OComparation=QueryComparisons.Equal }});

            if (entidades != null && entidades.Count() > 0)
                foreach (DynamicTableEntity _entidad in entidades) entidad = _entidad;

            void AsignarPropiedad(string key, string value)
            {
                if (!string.IsNullOrEmpty(value))
                    entidad.Properties[key] = new EntityProperty(value);
            }

            AsignarPropiedad("CodigoEstadoPago", data.Estado);
            AsignarPropiedad("ObservacionPago", data.Observacion);
            AsignarPropiedad("IdBanco", data.IdBanco);
            AsignarPropiedad("ArchivoAdjunto", data.ArchivoAdjunto);
            AsignarPropiedad("FechaPago", data.FechaPago);
            AsignarPropiedad("MonedaPago", data.FechaPago);

            try
            {
                var table = TablaEsavdoc("RP132035305");
                var operation = TableOperation.InsertOrMerge(entidad);
                table.Execute(operation);
                status = true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("GuardarFacturacionPagoStorage", ex);
            }

            return status;
        }
    }
}
