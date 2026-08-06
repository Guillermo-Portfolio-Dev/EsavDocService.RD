using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBe
{
    public class beConfiguracionEmisor : beUtil
    {
        public string IdEmisor { get; set; }
        public string IdFormatoRepresentacionImpresaDefault { get; set; }
        public string EstiloCss { get; set; }
        public string ColorCss { get; set; }
        public string VistaPdf { get; set; }
        public string VistaCorreo { get; set; }
        public string NombreFuncionDll { get; set; }
        public string Ca02_IdDefault { get; set; }
        public string TipoProducto { get; set; }
        public string Ca03_IdDefault { get; set; }
        public int CantidadDecimal { get; set; }
        public int CantidadDecimalDetalle { get; set; }
        public string FormatoNumerico { get; set; }
        public string FormatoNumericoDetalle { get; set; }
        public string ComentarioLegal { get; set; }
        public string NroResolucion { get; set; }
        public string Anotacion { get; set; }
        public string ReporteVentaBtnVenta { get; set; }
        public string IdSede { get; set; }
        public string CSuc_MontoDescripcion { get; set; }
        public bool CSuc_EmisionFacil { get; set; }
        public bool CSuc_EsavPAy { get; set; }
        public string CSuc_MontoPesos { get; set; }
        public bool CSuc_RestrDescuento { get; set; }
        public string CSuc_PasswordDescuento { get; set; }

    }
}
