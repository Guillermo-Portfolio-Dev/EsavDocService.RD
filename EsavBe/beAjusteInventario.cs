using System.Collections.Generic;

namespace EsavBe
{
    public class beAjusteInventario
    {

        public string Almacen { get; set; }
        public string Fecha { get; set; }
        public string Numeracion { get; set; }
        public string Observaciones { get; set; }
        public string Usuario { get; set; }
        public List<beAjusteInventarioDetalle> inventarioDetalles { get; set; }
    }

    public class beAjusteInventarioDetalle
    {
        public string CodigoProductoInventario { get; set; }
        public int StockActual { get; set; }
        public string Producto { get; set; }
        public string TipoAjuste { get; set; }
        public int Cantidad { get; set; }
        public double CostoPromedio { get; set; }
        public int CantidadFinal { get; set; }
        public int CantidadFinalHoy { get; set; }
        public double TotalAjustado { get; set; }
    }
}
