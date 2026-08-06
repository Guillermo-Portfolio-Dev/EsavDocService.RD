using Microsoft.WindowsAzure.Storage.Table;
using System;

namespace EsavBe
{
    public class AjusteInventarioHistorialEntity : TableEntity
    {
        public string CodigoProductoInventario { get; set; }
        public string Producto { get; set; }
        public int StockActual { get; set; }
        public int Cantidad { get; set; }
        public int CantidadFinal { get; set; }
        public int CantidadFinalHoy { get; set; }
        public string TipoAjuste { get; set; }
        public decimal CostoPromedio { get; set; }
        public decimal TotalAjustado { get; set; }
        public DateTime FechaAjuste { get; set; }
        public string Usuario { get; set; }
    }


}
