using System.Collections.Generic;

namespace EsavBe
{
    public class beEstadoCuentaObj
    {
        public eCabecera eCabecera { get; set; }
        public eTotal eTotal { get; set; }
        public List<lDetalle> lDetalle { get; set; }
    }
    public class eCabecera
    {
        public string correlativo { get; set; }
        public string fechaEmision { get; set; }
        public string tipoDocEmisor { get; set; }
        public string rncEmisor { get; set; }
        public string razonSocialEmisor { get; set; }
        public string direccionEmisor { get; set; }
        public string usuario { get; set; }
        public string rncCliente { get; set; }
        public string razonSocialCliente { get; set; }
        public string direccionCliente { get; set; }
        public string emailComprador { get; set; }
        public string emailCopiaComprador { get; set; }

    }

    public class eTotal
    {
        public double tImporteTotalPesos { get; set; }
        public double tImporteTotalDolares { get; set; }
        public double tImporteTotalEuros { get; set; }
    }

    public class lDetalle
    {
        public int index { get; set; }
        public string rnc { get; set; }
        public string razonSocial { get; set; }
        public string fechaEmision { get; set; }
        public string moneda { get; set; }
        public string correlativo { get; set; }
        public double total { get; set; }
        public double cobrado { get; set; }
        public double porCobrar { get; set; }
        public string fechaPago { get; set; }
    }
}
