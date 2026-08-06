using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBe
{
    public class beResumen : TableEntity
    {
        public string Ticket { get; set; }
        public string RNC { get; set; }
        public Int64 Correlativo { get; set; }
        public string NumeroMesa { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; }
        public string NombreIdentificador { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }
    public class beResumenReporte : TableEntity
    {
        public string RNC { get; set; }
        public string Serie { get; set; }
        public int Numero { get; set; }
        public string RazonSocialCliente { get; set; }
        public string FechaEmision { get; set; }
        public decimal MontoTotal { get; set; }
        public string cat02_id { get; set; }
        public string cat02_idDescripcion { get; set; }
    }
    public class beCorrelativo : TableEntity
    {
        public string RNC { get; set; }
        public Int64 Correlativo { get; set; }
    }

}
