namespace EsavBe
{
    public class beCuentaxCobrar
    {
        public string correlativo { get; set; }
        public string tipoDocumento { get; set; }
        public string cliente { get; set; }
        public string creacion { get; set; }
        public string vencimiento { get; set; }
        public decimal total { get; set; }
        public decimal gravadoTotal { get; set; }
        public decimal totalItbis { get; set; }
        public decimal cobrado { get; set; }
        public decimal porCobrar { get; set; }
        public decimal totalxCobrar { get; set; }
        public string moneda { get; set; }
        public string estado { get; set; }
        public string rncComprador { get; set; }
        public string direccionComprador { get; set; }
        public string monedaAbreviacion { get; set; }
        public string idCuentaContable { get; set; }
        public string numeroCuentaContable { get; set; }
    }
}
