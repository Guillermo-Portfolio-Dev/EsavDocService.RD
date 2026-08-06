using EsavBe;
using EsavDa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBr
{
    public class brMenu : brGenerico
    {
        public List<beMenu> Listar(string idEmisor)
        {
            List<beMenu> lMenu = new List<beMenu>();
            List<beMenu> _lMenu = new List<beMenu>();
            try
            {
                using (connConfig)
                {
                    connConfig.Open();                   
                    _lMenu = new daMenu().Listar(connConfig, idEmisor);
                    connConfig.Dispose();
                    connConfig.Close();
                }

                if (_lMenu.Count > 0)
                {
                    lMenu = GetMenu(_lMenu);
                }
            }
            catch (Exception ex)
            {
                _= LogAsync("ListaMenu", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return lMenu;
        }
        private static List<beMenu> GetMenu(List<beMenu> lMenu)
        {
            List<beMenu> menuAll = new List<beMenu>();
            foreach (var line in lMenu)
            {
                if (line.menu_id != 0) break;
                line.submenu = new List<beMenu>();
                line.submenu = GetChild(lMenu, line);
                menuAll.Add(line);
            }
            return menuAll;
        }
        private static List<beMenu> GetChild(List<beMenu> parents, beMenu line)
        {
            List<beMenu> menuChild = new List<beMenu>();
            foreach (var lineC in parents)
            {
                if (line.id == lineC.menu_id)
                {
                    lineC.submenu = new List<beMenu>();
                    lineC.submenu = GetChild(parents, lineC);
                    menuChild.Add(lineC);
                }
            }
            return menuChild;
        }
    }
}
