using EsavBe;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EsavDa
{
    public class daUsuario
    {
        public Tuple<beUsuario, List<beSede>, List<beMenu>> Validar(SqlConnection cnn, string idEmisor, string username, byte[] password)
        {
            beUsuario eUsuario = new beUsuario();
            List<beSede> lSede = new List<beSede>();
            List<beMenu> lMenu = new List<beMenu>();
            using (SqlCommand cmd = new SqlCommand("dbo.spUsuarioValidar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 60;
                cmd.Parameters.AddWithValue("@emisor_id", idEmisor);
                cmd.Parameters.AddWithValue("@id", username);
                cmd.Parameters.AddWithValue("@pass", password);
                using (SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            eUsuario.emisor_id = DBNull.Value.Equals(dr["emisor_id"]) ? "" : (string)dr["emisor_id"];
                            eUsuario.codigo = DBNull.Value.Equals(dr["id"]) ? "" : (string)dr["id"];
                            eUsuario.nombres = DBNull.Value.Equals(dr["nombres"]) ? "" : (string)dr["nombres"];
                            eUsuario.apellidos = DBNull.Value.Equals(dr["apellidos"]) ? "" : (string)dr["apellidos"];
                            eUsuario.email = DBNull.Value.Equals(dr["email"]) ? "" : (string)dr["email"];
                            eUsuario.cargo = DBNull.Value.Equals(dr["cargo"]) ? "" : (string)dr["cargo"];
                            eUsuario.telefono = DBNull.Value.Equals(dr["telefono"]) ? "" : (string)dr["telefono"];
                            eUsuario.rolId = DBNull.Value.Equals(dr["RolId"]) ? 0 : (int)dr["RolId"];
                            //eUsuario.esavpay = DBNull.Value.Equals(dr["Esavpay"]) ? false : (bool)dr["Esavpay"];/*SOLO PARA DEMO*/
                            eUsuario.ReporteCierreTurno = DBNull.Value.Equals(dr["ReporteCierreTurno"]) ? false : (bool)dr["ReporteCierreTurno"];
                            eUsuario.TipoEmisor = DBNull.Value.Equals(dr["TipoEmisor"]) ? "" : (string)dr["TipoEmisor"];
                            eUsuario.Emis_ReporteDiario = DBNull.Value.Equals(dr["ReporteDiario"]) ? false : (bool)dr["ReporteDiario"];
                            eUsuario.Emis_ReporteDocumentos = DBNull.Value.Equals(dr["ReporteDocumentos"]) ? false : (bool)dr["ReporteDocumentos"];
                            eUsuario.Emis_IndicadorFormaPago = DBNull.Value.Equals(dr["IndicadorFormaPago"]) ? false : (bool)dr["IndicadorFormaPago"];
                            eUsuario.CuentaContable = DBNull.Value.Equals(dr["CuentaContable"]) ? false : (bool)dr["CuentaContable"];
                            if (!DBNull.Value.Equals(dr["Emis_EnProduccion"])) eUsuario.EnProduccion = (short)dr["Emis_EnProduccion"];
                            if (!DBNull.Value.Equals(dr["Emis_ObservacionCobranzas"])) eUsuario.Emis_ObservacionCobranzas = (string)dr["Emis_ObservacionCobranzas"];
                            if (!DBNull.Value.Equals(dr["Usua_MassiveFiles"])) eUsuario.Usua_MassiveFiles = (string)dr["Usua_MassiveFiles"];                            
                            if (!DBNull.Value.Equals(dr["Emis_MassiveFiles"])) eUsuario.Emis_MassiveFiles = (bool)dr["Emis_MassiveFiles"];                            
                            if (!DBNull.Value.Equals(dr["Emis_Indicador2FA"])) eUsuario.Emis_Indicador2FA = (bool)dr["Emis_Indicador2FA"];
                        }
                        dr.NextResult();

                        beSede eSede = null;
                        while (dr.Read())
                        {
                            eSede = new beSede();
                            eSede.emisor = new beEmisor();
                            eSede.emisor.Id = DBNull.Value.Equals(dr["idEmisor"]) ? "" : (string)dr["idEmisor"];
                            eSede.emisor.cat06_id = DBNull.Value.Equals(dr["cat06_id"]) ? "" : (string)dr["cat06_id"];
                            eSede.emisor.RazonSocial = DBNull.Value.Equals(dr["razonSocial"]) ? "" : (string)dr["razonSocial"];
                            eSede.emisor.NombreComercial = DBNull.Value.Equals(dr["nombreComercial"]) ? "" : (string)dr["nombreComercial"];
                            eSede.id = DBNull.Value.Equals(dr["idSede"]) ? "" : (string)dr["idSede"];
                            eSede.tiposede_id = DBNull.Value.Equals(dr["tiposede_id"]) ? 0 : (int)dr["tiposede_id"];
                            eSede.tiposede = DBNull.Value.Equals(dr["tiposede"]) ? "" : (string)dr["tiposede"];
                            eSede.sede = DBNull.Value.Equals(dr["sede"]) ? "" : (string)dr["sede"];
                            eSede.direccion = DBNull.Value.Equals(dr["direccion"]) ? "" : (string)dr["direccion"];
                            eSede.referencia = DBNull.Value.Equals(dr["referencia"]) ? "" : (string)dr["referencia"];
                            eSede.ubigeo_id = DBNull.Value.Equals(dr["ubigeo_id"]) ? "" : (string)dr["ubigeo_id"];
                            eSede.provincia = DBNull.Value.Equals(dr["provincia"]) ? "" : (string)dr["provincia"];
                            eSede.municipio = DBNull.Value.Equals(dr["municipio"]) ? "" : (string)dr["municipio"];
                            eSede.distrito = DBNull.Value.Equals(dr["distrito"]) ? "" : (string)dr["distrito"];
                            eSede.email = DBNull.Value.Equals(dr["email"]) ? "" : (string)dr["email"];
                            eSede.telefono = DBNull.Value.Equals(dr["telefono"]) ? "" : (string)dr["telefono"];
                            eSede.telefono2 = DBNull.Value.Equals(dr["telefono2"]) ? "" : (string)dr["telefono2"];
                            eSede.EIma_PaginaWeb = DBNull.Value.Equals(dr["PaginaWeb"]) ? "" : (string)dr["PaginaWeb"];
                            //eSede.logo = DBNull.Value.Equals(dr["logo"]) ? "" : Convert.ToBase64String((byte[])dr["logo"]);
                            eSede.plataforma = DBNull.Value.Equals(dr["plataforma"]) ? "" : (string)dr["plataforma"];
                            eSede.emisionFacil = DBNull.Value.Equals(dr["EmisionFacil"]) ? false : (bool)dr["EmisionFacil"];
                            lSede.Add(eSede);
                        }
                        dr.NextResult();

                        beMenu eMenu = null;
                        while (dr.Read())
                        {
                            eMenu = new beMenu();
                            eMenu.id = DBNull.Value.Equals(dr["id"]) ? (short)0 : (short)dr["id"];
                            eMenu.menu_id = DBNull.Value.Equals(dr["menu_id"]) ? (short)0 : (short)dr["menu_id"];
                            eMenu.name = DBNull.Value.Equals(dr["name"]) ? "" : (string)dr["name"];
                            eMenu.url = DBNull.Value.Equals(dr["url"]) ? "" : (string)dr["url"];
                            eMenu.orden = DBNull.Value.Equals(dr["orden"]) ? (byte)0 : (byte)dr["orden"];
                            eMenu.icono = DBNull.Value.Equals(dr["icono"]) ? "" : (string)dr["icono"];
                            eMenu.TipoMenuId = DBNull.Value.Equals(dr["Tipo_MenuID"]) ? "" : (string)dr["Tipo_MenuID"];
                            lMenu.Add(eMenu);
                        }
                    }
                    dr.Close();
                }
                cmd.Dispose();
            }
            return new Tuple<beUsuario, List<beSede>, List<beMenu>>(eUsuario, lSede, lMenu);
        }
        public bool Guardar(SqlConnection cnn, beUsuario oUsuario)
        {
            bool seGuardo = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_Usuario_Guardar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@Accion", oUsuario.emisor.Accion);
                cmd.Parameters.AddWithValue("@emisor_id", oUsuario.emisor_id);
                cmd.Parameters.AddWithValue("@id", oUsuario.username);
                //cmd.Parameters.AddWithValue("@codigo", oUsuario.codigo);
                cmd.Parameters.AddWithValue("@password", oUsuario.password);
                cmd.Parameters.AddWithValue("@nombres", oUsuario.nombres);
                cmd.Parameters.AddWithValue("@apellidos", oUsuario.apellidos);
                cmd.Parameters.AddWithValue("@email", oUsuario.email);
                cmd.Parameters.AddWithValue("@foto", oUsuario.foto);
                cmd.Parameters.AddWithValue("@cargo", oUsuario.cargo);
                cmd.Parameters.AddWithValue("@telefono", oUsuario.telefono);
                cmd.Parameters.AddWithValue("@Usuario", oUsuario.Usuario);
                if (oUsuario.Fecha != null) cmd.Parameters.AddWithValue("@Fecha", oUsuario.Fecha);
                cmd.Parameters.AddWithValue("@activo", oUsuario.Activo);
                //cmd.Parameters.AddWithValue("@esavpay", oUsuario.esavpay);/*SOLO PARA DEMO*/

                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) seGuardo = true;

            }
            return seGuardo;
        }
        public bool ActualizarPassword(SqlConnection cnn, string idEmisor, string username, byte[] password)
        {
            bool status = false;
            using (SqlCommand oCommand = new SqlCommand("dbo.spTransaccion_Usuario_ActualizarPassword", cnn))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@emisor_Id", idEmisor);
                oCommand.Parameters.AddWithValue("@id", username);
                oCommand.Parameters.AddWithValue("@password", password);

                int FilaAfectadas = oCommand.ExecuteNonQuery();
                status = (FilaAfectadas != -1);
            }
            return status;
        }
        public bool EliminarUsuario(SqlConnection cnn, string idEmisor, string username)
        {
            bool status = false;
            using (SqlCommand cmd = new SqlCommand("spTransaccion_Usuario_Eliminar", cnn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (idEmisor != null) cmd.Parameters.AddWithValue("@emisor_id", idEmisor);
                if (username != null) cmd.Parameters.AddWithValue("@id", username);

                int FilaAfectadas = cmd.ExecuteNonQuery();
                if (FilaAfectadas != -1) status = true;

            }
            return status;
        }
        public bool ActualizarCierreTurno(SqlConnection oConnection, string IdEmisor, string IdUsuario, int EstadoCierre)
        {
            bool TransaccionCorrecta = false;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_Usuario_ActualizarCierreTurno", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                if (IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", IdEmisor);
                if (IdUsuario != null) oCommand.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                if (EstadoCierre >= 0) oCommand.Parameters.AddWithValue("@estado", EstadoCierre);

                int FilaAfectadas = oCommand.ExecuteNonQuery();
                TransaccionCorrecta = (FilaAfectadas != -1);
            }
            return TransaccionCorrecta;
        }
        public string GuardarLogTurno(SqlConnection con, string IdEmisor, string IdUsuario, int estado, beCierreTurnoCaja turnoCaja)
        {
            bool TransaccionCorrecta = false;
            using (SqlCommand command = new SqlCommand("sp_Transaccion_GuardarLogTurno", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@IdEmisor", IdEmisor);
                command.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                command.Parameters.AddWithValue("@Estado", estado);
                command.Parameters.AddWithValue("@MontoIncioDOP", turnoCaja.MontoInicioDOP);
                command.Parameters.AddWithValue("@MontoFinDOP", turnoCaja.MontoFinDOP);
                command.Parameters.AddWithValue("@MontoIncioUSD", turnoCaja.MontoInicioUSD);
                command.Parameters.AddWithValue("@MontoFinUSD", turnoCaja.MontoFinUSD);
                command.Parameters.AddWithValue("@MontoIncioEUR", turnoCaja.MontoInicioEUR);
                command.Parameters.AddWithValue("@MontoFinEUR", turnoCaja.MontoFinEUR);

                string jsonDolaresInicial = turnoCaja.DolaresInicial != null ? JsonConvert.SerializeObject(turnoCaja.DolaresInicial) : "{}";
                string jsonPesosInicial = turnoCaja.PesosInicial != null ? JsonConvert.SerializeObject(turnoCaja.PesosInicial) : "{}";
                string jsonEurosInicial = turnoCaja.EurosInicial != null ? JsonConvert.SerializeObject(turnoCaja.EurosInicial) : "{}";

                string jsonDolaresActualizado = turnoCaja.DolaresActualizado != null ? JsonConvert.SerializeObject(turnoCaja.DolaresActualizado) : "{}";
                string jsonPesosActualizado = turnoCaja.PesosActualizado != null ? JsonConvert.SerializeObject(turnoCaja.PesosActualizado) : "{}";
                string jsonEurosActualizado = turnoCaja.EurosActualizado != null ? JsonConvert.SerializeObject(turnoCaja.EurosActualizado) : "{}";

                command.Parameters.AddWithValue("@DolaresInicial", jsonDolaresInicial);
                command.Parameters.AddWithValue("@PesosInicial", jsonPesosInicial);
                command.Parameters.AddWithValue("@EurosInicial", jsonEurosInicial);

                command.Parameters.AddWithValue("@DolaresActualizado", jsonDolaresActualizado);
                command.Parameters.AddWithValue("@PesosActualizado", jsonPesosActualizado);
                command.Parameters.AddWithValue("@EurosActualizado", jsonEurosActualizado);


                SqlParameter outputParam = new SqlParameter("@MensajeBalance", SqlDbType.VarChar, 500)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputParam);

                int FilaAfectadas = command.ExecuteNonQuery();
                TransaccionCorrecta = (FilaAfectadas != -1);

                turnoCaja.MensajeBalance = outputParam.Value.ToString();
            }

            return (turnoCaja.MensajeBalance);
        }
        public void fRegistrarActividad(SqlConnection cn, beUsuarioActividad act)
        {
            using (SqlCommand cmd = new SqlCommand(
                "dbo.uspTransaccion_UsuarioActividad_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Emis_IdEmisor", act.IdEmisor);
                cmd.Parameters.AddWithValue("@Usua_IdUsuario", act.IdUsuario);
                cmd.Parameters.AddWithValue("@Modulo", act.Modulo);
                cmd.Parameters.AddWithValue("@Accion", act.Accion);
                cmd.Parameters.AddWithValue("@Descripcion",
                    string.IsNullOrEmpty(act.Descripcion) ? (object)DBNull.Value : act.Descripcion);
                cmd.Parameters.AddWithValue("@Referencia",
                    string.IsNullOrEmpty(act.Referencia) ? (object)DBNull.Value : act.Referencia);
                cmd.Parameters.AddWithValue("@IP",
                    string.IsNullOrEmpty(act.IP) ? (object)DBNull.Value : act.IP);
                cmd.Parameters.AddWithValue("@Navegador",
                    string.IsNullOrEmpty(act.Navegador) ? (object)DBNull.Value : act.Navegador);
                cmd.Parameters.AddWithValue("@Dispositivo",
                    string.IsNullOrEmpty(act.Dispositivo) ? (object)DBNull.Value : act.Dispositivo);
                cmd.ExecuteNonQuery();
            }
        }

    }

}
