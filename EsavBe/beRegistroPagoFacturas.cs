namespace EsavBe
{
    public class beRegistroPagoFacturas
    {
        public string RncCliente { get; set; }
        public string Serie { get; set; }
        public string Numero { get; set; }
        public string Estado { get; set; }
        public string TipoDocCliente { get; set; }
        public string ClienteRazonSocial { get; set; }
        public string Monto { get; set; }
        public string TipoMoneda { get; set; }
        public string UsuarioCreacion { get; set; }
        public string FechaPago { get; set; }
        public string MonedaPago { get; set; }
        public string Observacion { get; set; }
        public string IdBanco { get; set; }
        public string ArchivoAdjunto { set; get; }
    }
}
