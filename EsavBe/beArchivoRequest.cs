using System.Runtime.Serialization;

namespace EsavBe
{
    [DataContract]
    public class beArchivoRequest
    {
        [DataMember] public string NombreXml { get; set; }
        [DataMember] public byte[] XmlContenido { get; set; }
        [DataMember] public string NombrePdf { get; set; }
        [DataMember] public byte[] PdfContenido { get; set; }
        [DataMember] public string RncCliente { get; set; }
    }
}
