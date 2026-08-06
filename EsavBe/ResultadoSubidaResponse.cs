namespace EsavBe
{
    public class ResultadoSubidaResponse
    {
        public string IdProceso { get; set; }
        public string NombreXml { get; set; }
        public string NombrePdf { get; set; }
        public bool SubidoCorrectamente { get; set; }
        public string MensajeError { get; set; }
    }
}
