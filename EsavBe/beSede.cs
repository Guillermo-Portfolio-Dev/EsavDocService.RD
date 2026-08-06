namespace EsavBe
{
    public class beSede : beUtil
    {
        public string id { get; set; }
        public string sede { get; set; }
        public string emisorId { get; set; }
        public int tiposede_id { get; set; }
        public string tiposede { get; set; }
        public string nombre { get; set; }
        public string direccion { get; set; }
        public string referencia { get; set; }
        public string ubigeo_id { get; set; }
        public string distrito { get; set; }
        public string municipio { get; set; }
        public string provincia { get; set; }
        public string email { get; set; }
        public string telefono { get; set; }
        public string telefono2 { get; set; }
        public string logo { get; set; }
        public string plataforma { get; set; }
        public bool emisionFacil { get; set; }
        public beEmisor emisor { get; set; }
        public string EIma_PaginaWeb { get; set; }
        public byte[] EIma_Logo { get; set; }
        public string usuario_id { get; set; }
        public string serie_id { get; set; }
    }
    public class beSedeTraslado
    {
        public string sedeDestino { get; set; }
        public string sedeOrigen { get; set; }
        public string NombreOrigen { get; set; }
        public string NombreDestino { get; set; }
    }
}
