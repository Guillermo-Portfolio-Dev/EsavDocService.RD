using System;
using System.Collections.Generic;

namespace EsavBe
{
    public class beTransferencia
    {
        public string key { get; set; }
        public List<beInventario> producto { get; set; }
        public beSedeTraslado sede { get; set; }
        public beProveedor proveedor { get; set; }
        public string IdEmisor { get; set; }
        public string estado { get; set; }
        public string observacion { get; set; }
        public string imagen { get; set; }
        public string rutaEmisionManual { get; set; }
        public DateTime fechaActual { get; set; }
    }
}
