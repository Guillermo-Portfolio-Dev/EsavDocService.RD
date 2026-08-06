using System.Runtime.Serialization;

namespace EsavBe
{
    [DataContract]
    public class beUsuarioActividad
    {
        // ── Campos que envía el front al registrar ──
        [DataMember] public string IdEmisor { get; set; }
        [DataMember] public string IdUsuario { get; set; }
        [DataMember] public string Modulo { get; set; }
        [DataMember] public string Accion { get; set; }
        [DataMember] public string Descripcion { get; set; }
        [DataMember] public string Referencia { get; set; }
        [DataMember] public string IP { get; set; }
        [DataMember] public string Navegador { get; set; }
        [DataMember] public string Dispositivo { get; set; }

        // ── Campos que devuelve el GET ──
        [DataMember] public long Id { get; set; }
        [DataMember] public string Fecha { get; set; }
    }
}
