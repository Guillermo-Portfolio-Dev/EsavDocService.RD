using System;

namespace EsavBe
{
    public class beActivos
    {
        public string Acti_Id { get; set; }
        public string Acti_Nombre { get; set; }
        public bool Acti_EsTangible { get; set; }
        public string Acti_Referencia { get; set; }
        public string Acti_Tipo { get; set; }
        public DateTime Acti_FechaAdquisicion { get; set; }
        public string Acti_Proveedor { get; set; }
        public decimal Acti_CostoAdquisicion { get; set; }
        public string Acti_MonedaCostoAdquisicion { get; set; }
        public string Acti_Cantidad { get; set; }
        public decimal Acti_MontoTotalInversion { get; set; }
        public string Acti_MonedaMontoTotalInversion { get; set; }
        public string Acti_CuentaContable { get; set; }
        public string Acti_CuentaDepreciacion { get; set; }
        public string Acti_CuentaContableGasto { get; set; }
        public decimal Acti_ValorResidual { get; set; }
        public string Acti_MonedaValorResidual { get; set; }
        public DateTime Acti_FechaInicioDepreciacion { get; set; }
        public string Acti_MetodoDepreciacion { get; set; }
        public string Acti_PeriodoDepreciacion { get; set; }
        public bool Acti_FormaCalculo { get; set; }
        public string Acti_VidaUtil { get; set; }
        public bool Acti_ContabilizarCreacion { get; set; }
        public string Acti_IdEmisor { get; set; }
    }
}
