    using System;
using Microsoft.WindowsAzure.Storage.Table;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.IO;
using System.Net.Mime;
using EsavBe;
using EsavDa;
using System.Globalization;

namespace EsavBr
{
    public class brReporte : brGenerico
    {
        public string SolicitarReporteContable(string Desde, string Hasta, string tipoDoc, string IdEmisor, string IdUsuario)
        {
            TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
            DateTime now = TimeZoneInfo.ConvertTime(DateTime.Now, timeZone);
            //DateTime modifiedDateTime = now.AddHours(-1);
            string[] respuesta = { "-5", "Hubo un problema al generar la solicitud", "" };
            if (IdEmisor == null || IdUsuario == null)
            {
                return JsonConvert.SerializeObject(respuesta);
            }

            string id = Guid.NewGuid().ToString();
            var aDesde = Desde.Split('/');
            var aHasta = Hasta.Split('/');

            try
            {
                if(tipoDoc.ToLower() == "cm") respuesta[2] = $"Reporte de Comanda del {String.Join("-", aDesde.Reverse())} al {String.Join("-", aHasta.Reverse())}.zip";
                else respuesta[2] = $"Reporte Contable del {String.Join("-", aDesde.Reverse())} al {String.Join("-", aHasta.Reverse())}.zip";

                DynamicTableEntity register = new DynamicTableEntity
                {
                    PartitionKey = IdEmisor,
                    RowKey = id
                };
                register.Properties.Add("User", new EntityProperty(IdUsuario));
                register.Properties.Add("Status", new EntityProperty("R"));
                register.Properties.Add("DateR", new EntityProperty(now));
                register.Properties.Add("Name", new EntityProperty(respuesta[2]));
                register.Properties.Add("TipoDoc", new EntityProperty(tipoDoc.ToLower()));
                var GuardoTabla = InsertarOActualizarTabla(TablaEsavdoc("SolicitudesReporte"), register);
                if (GuardoTabla)
                {
                    var mensaje = $"{IdEmisor}|{IdUsuario}|{Desde}|{Hasta}|CONTABLE|{id}|{tipoDoc}";

                    AddMessage(QueueEsavdoc("solicitudes-reporte"), mensaje);
                    respuesta[0] = "0";
                    respuesta[1] = id;
                }
            }
            catch (Exception ex)
            {
                _ = LogAsync("SolicitarReporteContable", ex);
            }

            return JsonConvert.SerializeObject(respuesta);


        }
        //public string DescargarReporteContable(string id, string nombre, string IdEmisor)
        //{
        //    string[] Fichero = { "", "", "" };
        //    var respuesta = JsonConvert.SerializeObject(Fichero);
        //    try
        //    {
        //        MemoryStream st = new MemoryStream();

        //        DescargaBlob(st, $"REPORTES/{IdEmisor}/CONTABLE/{id}", nombre);
        //        st.Position = 0;
        //        Fichero[0] = Convert.ToBase64String(st.ToArray());
        //        Fichero[1] = nombre;
        //        Fichero[2] = MediaTypeNames.Application.Zip;
        //        if (Fichero[0] != null)
        //        {
        //            EliminarBlob($"REPORTES/{IdEmisor}/CONTABLE/{id}", nombre);
        //            EliminarRegistroTabla(TablaEsavdoc("SolicitudesReporte"), IdEmisor, id, "*");
        //        }
        //        respuesta = JsonConvert.SerializeObject(Fichero);
        //    }
        //    catch (Exception ex)
        //    {
        //        _ = LogAsync("DescargarReporteContable", ex);
        //        throw;
        //    }
        //    return respuesta;
        //}
        public bool EliminarSolicitud(string id, string nombre, string IdEmisor)
        {
            var seDescargo = false;
            var seEliminoBlob = false;
            try
            {
                List<beFilterConditionTable> lCondiciones = new List<beFilterConditionTable>
                            {
                                new beFilterConditionTable { Columna = "PartitionKey", OComparation = QueryComparisons.Equal, Value = IdEmisor},
                                new beFilterConditionTable { Columna = "RowKey", OComparation = QueryComparisons.Equal, Value = id,Operator=TableOperators.And }
                            };

                List<DynamicTableEntity> result = ListarTabla("SolicitudesReporte", lCondiciones);
                foreach (DynamicTableEntity entity in result)
                {
                    entity.Properties["Status"] = new EntityProperty("D");
                    var seActualizo = InsertarOActualizarTabla(TablaEsavdoc("SolicitudesReporte"), entity);
                    if (entity.Properties["TipoDoc"].StringValue != "cm")
                    {
                        if (seActualizo) seEliminoBlob = EliminarBlob($"REPORTES/{IdEmisor}/CONTABLE/{id}", nombre);
                        if (seEliminoBlob)
                        {
                            EliminarRegistroTabla(TablaEsavdoc("SolicitudesReporte"), IdEmisor, id, "*");
                        }
                    }
                    else
                    {
                        if (seActualizo) seEliminoBlob = EliminarBlob($"REPORTES/{IdEmisor}/CONTABLE-COMANDA/{id}", nombre);
                        if (seEliminoBlob)
                        {
                            EliminarRegistroTabla(TablaEsavdoc("SolicitudesReporte"), IdEmisor, id, "*");
                        }
                    }
                }
                seDescargo = true;

            }
            catch (Exception ex)
            {
                _ = LogAsync("DescargarReporteContable", ex);
                seDescargo = false;
            }
            return seDescargo;

        }
     
    }
}
