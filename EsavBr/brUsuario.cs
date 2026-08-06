using EsavBe;
using EsavDa;
using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.Transactions;

namespace EsavBr
{
    public class brUsuario : brGenerico
    {
        public bool Validar(string idEmisor, string username, byte[] password, out beUsuario outUsuario, out List<beSede> outSede, out List<beMenu> outMenu)
        {
            bool status = true;
            outUsuario = new beUsuario();
            outSede = new List<beSede>();
            outMenu = new List<beMenu>();
            List<beMenu> menuGeneral = new List<beMenu>();
            try
            {
                using (connConfig)
                {
                    connConfig.Open();
                    var result = new daUsuario().Validar(connConfig, idEmisor, username, password);
                    outUsuario = result.Item1;
                    outSede = result.Item2;
                    menuGeneral = result.Item3;
                    status = (!string.IsNullOrEmpty(outUsuario.codigo));
                    connConfig.Dispose();
                    connConfig.Close();

                    if (menuGeneral.Count > 0)
                    {
                        outMenu = GetMenu(menuGeneral);
                    }
                }
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("UsuarioValidar", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return status;
        }
        public bool Guardar(beUsuario oUsuario)
        {
            bool status = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (connConfig)
                    {
                        connConfig.Open();
                        oUsuario.password = oUsuario.credencial == null ? null : getSha512Hash(oUsuario.credencial);
                        status = new daUsuario().Guardar(connConfig, oUsuario);
                        if (status)
                        {
                            if (oUsuario.lSedeUsuario != null)
                            {
                                status = new daSede().LimpiarSedeUsuario(connConfig, oUsuario.emisor_id, oUsuario.username);
                                foreach (var item in oUsuario.lSedeUsuario)
                                {

                                    item.emisorId = oUsuario.emisor_id;
                                    item.usuario_id = oUsuario.username;
                                    status = new daSede().GuardarSedeUsuario(connConfig, item);
                                }
                            }
                        }
                        if (status)
                        {
                            if (oUsuario.lSerieUsuario != null)
                            {
                                status = new daSerie().LimpiarSerieUsuario(connConfig, oUsuario.emisor_id, oUsuario.username);
                                foreach (var item in oUsuario.lSerieUsuario)
                                {
                                    item.emisor_id = oUsuario.emisor_id;
                                    item.usuario.username = oUsuario.username;
                                    status = new daSerie().GuardarSerieUsuario(connConfig, item);
                                }
                            }
                        }
                        if (status)
                        {
                            if (oUsuario.lRolUsuario != null)
                            {
                                status = new daRol().LimpiarRolUsuario(connConfig, oUsuario.emisor_id, oUsuario.username);
                                foreach (var item in oUsuario.lRolUsuario)
                                {
                                    item.emisor_id = oUsuario.emisor_id;
                                    item.usuario_id = oUsuario.username;
                                    status = new daRol().GuardarRolUsuario(connConfig, item);
                                }
                            }
                        }
                        if (status) scope.Complete();
                        connConfig.Dispose();
                        connConfig.Close();
                    }
                }
            }
            catch (Exception ex)
            {

                _ = LogAsync("Usuario_Guardar", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return status;
        }
        private static List<beMenu> GetMenu(List<beMenu> lMenu)
        {
            List<beMenu> menuAll = new List<beMenu>();
            foreach (var line in lMenu)
            {
                if (line.menu_id != 0) break;
                line.submenu = new List<beMenu>();
                line.submenu = GetChild(lMenu, line);
                line.submenu2 = new List<beMenu>();
                line.submenu2 = GetChild2(lMenu, line);
                line.submenu3 = new List<beMenu>();
                line.submenu3 = GetChild3(lMenu, line);
                menuAll.Add(line);
            }
            return menuAll;
        }
        private static List<beMenu> GetChild(List<beMenu> parents, beMenu line)
        {
            List<beMenu> menuChild = new List<beMenu>();
            foreach (var lineC in parents)
            {
                if (line.id == lineC.menu_id && lineC.TipoMenuId == "1")
                {
                    lineC.submenu = new List<beMenu>();
                    lineC.submenu = GetChild(parents, lineC);
                    menuChild.Add(lineC);
                }
            }
            return menuChild;
        }
        private static List<beMenu> GetChild2(List<beMenu> parents, beMenu line)
        {
            List<beMenu> menuChild = new List<beMenu>();
            foreach (var lineC in parents)
            {
                if (line.id == lineC.menu_id && lineC.TipoMenuId == "2")
                {
                    lineC.submenu = new List<beMenu>();
                    lineC.submenu = GetChild2(parents, lineC);
                    menuChild.Add(lineC);
                }
            }
            return menuChild;
        }
        private static List<beMenu> GetChild3(List<beMenu> parents, beMenu line)
        {
            List<beMenu> menuChild = new List<beMenu>();
            foreach (var lineC in parents)
            {
                if (line.id == lineC.menu_id && lineC.TipoMenuId == "3")
                {
                    lineC.submenu = new List<beMenu>();
                    lineC.submenu = GetChild3(parents, lineC);
                    menuChild.Add(lineC);
                }
            }
            return menuChild;
        }
        public bool ActualizarPassword(string idEmisor, string username, string credencial)
        {
            bool proceso = false;
            byte[] password = null;
            try
            {
                using (connConfig)
                {
                    connConfig.Open();
                    password = getSha512Hash(credencial);
                    new daUsuario().ActualizarPassword(connConfig, idEmisor, username, password);
                }
                proceso = true;
            }
            catch (Exception ex)
            {
                proceso = false;
                _ = LogAsync($"Usuario_Actualizar", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return proceso;
        }
        public bool EliminarUsuario(string idEmisor, string username)
        {
            bool status = false;
            try
            {
                connConfig.Open();
                status = new daUsuario().EliminarUsuario(connConfig, idEmisor, username);
                connConfig.Dispose();
                connConfig.Close();
            }
            catch (Exception ex)
            {
                _ = LogAsync("EliminarUsuario", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return status;
        }
        public bool ActualizarCierreTurno(string IdEmisor, string IdUsuario, int EstadoCierre, beCierreTurnoCaja turnoCaja)
        {
            bool status = false;
            try
            {
                using (connConfig)
                {
                    connConfig.Open();
                    status = new daUsuario().ActualizarCierreTurno(connConfig, IdEmisor, IdUsuario, EstadoCierre);
                    if (status) new daUsuario().GuardarLogTurno(connConfig, IdEmisor, IdUsuario, EstadoCierre, turnoCaja);
                    connConfig.Dispose();
                    connConfig.Close();
                }
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("ActualizarCierreTurno", ex);
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return status;
        }
        public beRespuesta RegistrarActividad(beUsuarioActividad actividad)
        {
            beRespuesta res = new beRespuesta();
            try
            {
                if (connConfig.State == System.Data.ConnectionState.Open)
                {
                    new daUsuario().fRegistrarActividad(connConfig, actividad);
                    res.Estado = true;
                    res.Mensaje = "Actividad registrada";
                }
                else
                {
                    using (connConfig)
                    {
                        connConfig.Open();
                        new daUsuario().fRegistrarActividad(connConfig, actividad);
                        res.Estado = true;
                        res.Mensaje = "Actividad registrada";
                    }
                }
            }
            catch (Exception ex)
            {
                _ = LogAsync(string.Format("RegistrarActividad|{0}|{1}|{2}|{3}",
                    actividad.IdEmisor, actividad.IdUsuario,
                    actividad.Modulo, actividad.Accion), ex);
                res.Estado = false;
                res.Mensaje = "Error al registrar actividad";
            }
            return res;
        }
        public bool RegistrarUsuarioActividad(beUsuarioActividad actividad)
        {
            bool status = false;
            try
            {
                var rowKey = Guid.NewGuid().ToString();
                var entity = new DynamicTableEntity(
                    DateTime.Now.ToString("yyyy-MM-dd"),   // PartitionKey estable
                    rowKey
                );

                entity.Properties.Add("RNC", new EntityProperty(actividad.IdEmisor));
                entity.Properties["USUARIO"] = new EntityProperty(actividad.IdUsuario.ToUpper());
                entity.Properties.Add("MODULO", new EntityProperty(actividad.Modulo));
                entity.Properties.Add("ACCION", new EntityProperty(actividad.Accion));
                entity.Properties.Add("FECHA", new EntityProperty(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss")));
                entity.Properties.Add("DESCRIPCION", new EntityProperty(actividad.Descripcion));
                entity.Properties.Add("REFERENCIA", new EntityProperty(actividad.Referencia));
                entity.Properties.Add("IP", new EntityProperty(actividad.IP));
                entity.Properties.Add("NAVEGADOR", new EntityProperty(actividad.Navegador));
                entity.Properties["DISPOSITIVO"] = new EntityProperty(actividad.Dispositivo);

                status = InsertarOActualizarTabla(TablaEsavdoc($"UsuarioActividad{actividad.IdEmisor}"), entity);
            }
            catch (Exception ex)
            {
                _ = LogAsync("RegistrarUsuarioActividad", ex);
            }

            return status;
        }
    }
}
