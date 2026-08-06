using System.Collections.Generic;

namespace EsavBe
{
    public class beMenu : beUtil
    {
        public string emisor_id { get; set; }
        public short id { get; set; }
        public short menu_id { get; set; }
        public string name { get; set; }
        public string url { get; set; }
        public byte orden { get; set; }
        public string icono { get; set; }
        public string TipoMenuId { get; set; }
        public List<beMenu> submenu { get; set; }
        public List<beMenu> submenu2 { get; set; }
        public List<beMenu> submenu3 { get; set; }
    }
}
