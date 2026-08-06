using System.Collections.Generic;

namespace EsavBe
{
    public class beUsuario : beUtil
    {
        public string emisor_id { get; set; }
        public string username { get; set; }
        public string codigo { get; set; }
        public string credencial { get; set; }
        public byte[] password { get; set; }
        public string nombres { get; set; }
        public string apellidos { get; set; }
        public string email { get; set; }
        public string cargo { get; set; }
        public string telefono { get; set; }
        public byte[] foto { get; set; }
        public int rolId { get; set; }
        public bool esavpay { get; set; }
        public bool ReporteCierreTurno { get; set; }
        public string FechaCierreTurno { get; set; }
        public string FechaInicioTurno { get; set; }
        public int EstadoCierreTurno { get; set; }
        public string TipoEmisor { get; set; }
        public bool Emis_ReporteDiario { get; set; }
        public bool Emis_ReporteDocumentos { get; set; }
        public bool Emis_IndicadorFormaPago { get; set; }
        public bool CuentaContable { get; set; }
        public short EnProduccion { get; set; }
        public string Emis_ObservacionCobranzas { get; set; } = string.Empty;
        public string Usua_MassiveFiles { get; set; } = string.Empty;
        public bool Emis_MassiveFiles { get; set; }
        public bool Emis_Indicador2FA { get; set; }
        public List<beRol> lRolUsuario { get; set; }
        //public beEmisor emisor { get; set; }
        public List<beSerie> lSerieUsuario { get; set; }
        public List<beSede> lSedeUsuario { get; set; }

        //public beSerie serie { get; set; }
    }
}
