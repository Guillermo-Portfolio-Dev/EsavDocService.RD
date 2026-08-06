using EsavBe;
using EsavDa;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace EsavBr
{
    public class brJdm : brGenerico
    {
        public bool GuardarEstadoCobranzas(string RncCliente, string RazonSocial, short Estado, string Observacion, string Usuario)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("es-PE");
            bool status = false;
            try
            {
                using (conn)
                {
                    conn.Open();
                    status = new daJdm().GuardarEstadoCobranzas(conn, RncCliente, Estado, Observacion);
                    conn.Dispose();
                    conn.Close();
                }
                string carpeta = DateTime.Today.Year.ToString();
                string archivo = "registrocobranza.json";

                MemoryStream stream = new MemoryStream();
                List<beEstadoCobranza> Data = new List<beEstadoCobranza>();
                DescargaBlob(stream, carpeta, archivo);
                if (stream.Length > 0)
                {
                    stream.Position = 0;
                    byte[] bytes = stream.ToArray();
                    //var datos = Encoding.GetEncoding(1252).GetString(bytes);
                    var datos = Encoding.UTF8.GetString(bytes);
                    Data = JsonConvert.DeserializeObject<List<beEstadoCobranza>>(datos);
                }

                Data.Add(new beEstadoCobranza() { Estado = Estado, CodigoCobranza = CodigoEstado(Estado), DescripcionCobranza = DescripcionEstado(Estado), RazonSocial = RazonSocial, Rnc = RncCliente, Observacion = Observacion != null ? Observacion : "", Fecha = DateTime.Now.ToShortDateString(), Hora = DateTime.Now.ToShortTimeString(), Usuario = Usuario });

                _ = SubirBlob(carpeta, archivo, StreamFromString(JsonConvert.SerializeObject(Data)));
                status = true;
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("GuardarEstadoCobranzas", ex);
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open) conn.Close();
            }
            return status;
        }

        string CodigoEstado(short Estado)
        {
            string dato = "";
            switch (Estado)
            {
                case 0: dato = "C1"; break;
                case 1: dato = "C2"; break;
                case 2: dato = "C3"; break;
                case 3: dato = "C4"; break;
                case 4: dato = "C5"; break;
            }
            return dato;
        }
        string DescripcionEstado(short Estado)
        {
            string dato = "";
            switch (Estado)
            {
                case 0: dato = "Gestión de solicitud de baja"; break;
                case 1: dato = "Gestión para activar el servicio"; break;
                case 2: dato = "Aviso de Bloqueo"; break;
                case 3: dato = "Bloquear por falta de pago"; break;
                case 4: dato = "Suspensión Temporal"; break;
            }
            return dato;
        }
    }
}
