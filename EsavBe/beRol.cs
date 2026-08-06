using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBe
{
    public class beRol : beUtil
    {
        public string emisor_id { get; set; }
        public string usuario_id { get; set; }
        public int rol_id { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public List<beMenu> lMenuEmisorRol { get; set; }

    }
}
