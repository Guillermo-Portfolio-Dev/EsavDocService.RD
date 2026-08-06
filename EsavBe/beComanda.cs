using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBe
{
    public class beComanda: beComprobante
    {
        public List<beProducto> lProducto { get; set; }

        public int esavpay { get; set; } /*COBRO*/
        public string FormaPago { get; set; }
        public int numeroMesa { get; set; }
        public DateTime FechaCierre { get; set; }
        public string estado { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string nombreIdentificador { get; set; }
        public decimal montoGravadoTotal { get; set; }
        public decimal montoGravadoI1 { get; set; }
        public decimal montoGravadoI2 { get; set; }
        public decimal montoGravadoI3 { get; set; }
        public decimal ITBISt1 { get; set; }
        public decimal ITBISt2 { get; set; }
        public decimal ITBISt3 { get; set; }
        public decimal TotalITBIS { get; set; }
        public decimal TotalITBISt1 { get; set; }
        public decimal TotalITBISt2 { get; set; }
        public decimal TotalITBISt3 { get; set; }
        public decimal montoImpuestoAdicional { get; set; }
        public DateTime fechaVencSecuencia { get; set; }
        public bool esManual { get; set; }
        public string ticket { get; set; }
        public int correlativoFinal { get; set; }
        public bool esDividirCuenta { get; set; }
        public List<beComandaImpuestoAdicional> lImpuestoAdicional { get; set; }
        //public List<beComandaDetalleImpuestoAdicional> lDetalleIA { get; set; }
        //public List<beComandaDetalleSubCantidad> lDetalleSC { get; set; }
        //public List<beComandaDetalleCodigoItem> lDetalleCI { get; set; }
    }
    public class beProducto
    {
        public string cod_id { get; set; }
        public string codigo { get; set; }
        public string codCategoriaInventario { get; set; }
        public string descripcion { get; set; }
        public string nombreItem { get; set; }
        public string standar { get; set; }
        public string unidad { get; set; }
        public string codigo_unidad { get; set; }
        public string cat03_idAbrev { get; set; }
        public decimal precio { get; set; }
        public int isc { get; set; }
        public string cat07_id { get; set; }
        public string cat62_id { get; set; }
        public string unidadReferencia { get; set; }
        public int cantidadProducto { get; set; }
        public string moneda { get; set; }
        public string estadoProductoComanda { get; set; }
        public string productoId { get; set; }
        public string Observacion { get; set; }
        public int item { get; set; }
        public decimal monto_ISCe { get; set; }
        public decimal monto_ISCav { get; set; }
        public decimal monto_ISC { get; set; }
        public decimal gravado { get; set; }
        public beImpuestoAdicional ImpuestoAdicional { get; set; }
        public List<beComandaDetalleImpuestoAdicional> lDetalleIA { get; set; }
        public List<beComandaDetalleSubCantidad> lDetalleSC { get; set; }
        public List<beComandaDetalleCodigoItem> lDetalleCI { get; set; }

    }
    public class beComandaImpuestoAdicional
    {
        public string emisor_id { get; set; }
        public string serie_id { get; set; }
        public int numero { get; set; }
        public string cat01_id { get; set; }
        public string cat05_id { get; set; }
        public decimal cat05_tasa { get; set; }
        public string cat05_abrev { get; set; }
        public decimal monto { get; set; }
    }

}
