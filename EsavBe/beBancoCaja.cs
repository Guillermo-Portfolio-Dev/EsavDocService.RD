using System;

namespace EsavBe
{
    public class beBancoCaja
    {
        public string Banc_Id { get; set; }
        public string Banc_TipoCuenta { get; set; }
        public string Banc_Moneda { get; set; }
        public string Banc_NumeroCuenta { get; set; }
        public string Banc_NombreCuenta { get; set; }
        public decimal Banc_SaldoInicial { get; set; }
        public DateTime Banc_FechaSaldoInicial { get; set; }
        public string Banc_Descripcion { get; set; }
        public string Banc_IdEmisor { get; set; }
        public bool Banc_EsCuentaPrincipal { get; set; }
    }
}
