using System;

namespace EsavBe
{
    public class beSerie : beUtil
    {
        public string id_serie { get; set; }
        public string emisor_id { get; set; }
        public string cat01_id { get; set; }
        public string cat01_idRef { get; set; }
        public int correlativoInicial { get; set; }
        public int correlativoActual { get; set; }
        public int correlativoFinal { get; set; }
        public DateTime fechaVencSecuencia { get; set; }
        //public string[] sede_id { get; set; }
        public string[] sede_id { get; set; }
        public bool EsPrimeraSede { get; set; }
        public string CSuc_EstiloCss { get; set; }
        public string CSuc_ColorCss { get; set; }
        public string CSuc_NombreFuncionDll { get; set; }
        public string FRIm_IdFormatoRepresentacionImpresaDefault { get; set; }
        public beUsuario usuario { get; set; }
        public int NumeroItemsPaginacion { get; set; }

    }
}
