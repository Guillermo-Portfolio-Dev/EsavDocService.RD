using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBe
{
    public class beAnulacion
    {
        public string RNCEmisor { get; set; }
        public int CantidadeNCFAnulados { get; set; }
        public int IdAnulacion { get; set; }
        public string SedeId { get; set; }
        public string Version { get; set; }
        public DateTime FechaAnulacion { get; set; }
        public string Usuario { get; set; }
        public string RazonSocialEmisor { get; set; }
    }
    public class beDetalleAnulacion
    {
        public int NoLinea { get; set; }
        public int IdAnulacion { get; set; }
        public string RNCEmisor { get; set; }
        public string TipoeCF { get; set; }
        public string SerieId { get; set; }
        public string SecuenciaeNCFDesde { get; set; }
        public string SecuenciaeNCFHasta { get; set; }
        //public List<beTablaRangoSecuencias> RangoSecuencias { get; set; }
        public int CantidadeNCFAnulados { get; set; }
        public int CorrelativoFinal { get; set; }
        public string SedeId { get; set; }
        public DateTime FechaAnulacion { get; set; }
    }
    //public class beTablaRangoSecuencias
    //{
    //    public string SecuenciaeNCFDesde { get; set; }
    //    public string SecuenciaeNCFHasta { get; set; }
    //}
}
