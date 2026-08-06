using EsavBe;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using static DGII_RD.E_CF_1_0;

namespace EsavDa
{
    public class daRCompras
    {
        public async Task<bool> ExisteDuplicado(SqlConnection con, string RncComprador, string RncProveedor, string serie, string numero)
        {
            bool existe = false;

            using (SqlCommand cmd = new SqlCommand("spDocumento_Duplicado_Esavcompras", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@emisor_id", SqlDbType.VarChar).Value = RncComprador;
                cmd.Parameters.Add("@proveedor_id", SqlDbType.VarChar).Value = RncProveedor;
                cmd.Parameters.Add("@numero", SqlDbType.VarChar).Value = numero;
                cmd.Parameters.Add("@serie_id", SqlDbType.VarChar).Value = serie;
                using (SqlDataReader odr = await cmd.ExecuteReaderAsync())
                {
                    if (odr.HasRows)
                    {
                        while (await odr.ReadAsync())
                        {
                            existe = odr.IsDBNull(odr.GetOrdinal("Existe")) ? false : odr.GetInt32(odr.GetOrdinal("Existe")) > 0 ? true : false;
                        }
                    }
                }
            }

            return existe;

        }
        public bool Guardar(SqlConnection conn, eCF documento, string Serie, int Numero, string serieModifica, DateTime fechaRecepcion, string Cat06_idProveedor = "2")
        {
            bool seGuardo = false;
            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_ReporteEsavCompras_Guardar", conn))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Comprador_id", documento.Encabezado.Comprador.RNCComprador.Value);
                    cmd.Parameters.AddWithValue("@serie_id", Serie);
                    cmd.Parameters.AddWithValue("@serie_idModifica", serieModifica);
                    cmd.Parameters.AddWithValue("@numero", Numero);
                    cmd.Parameters.AddWithValue("@FechaEmision", documento.Encabezado.Emisor.FechaEmision.Value);
                    cmd.Parameters.AddWithValue("@Cat06_idProveedor", Cat06_idProveedor);
                    cmd.Parameters.AddWithValue("@IDProveedor", documento.Encabezado.Emisor.RNCEmisor.Value);
                    cmd.Parameters.AddWithValue("@RazonSocialProveedor", documento.Encabezado.Emisor.RazonSocialEmisor.Value);
                    cmd.Parameters.AddWithValue("@Cat02_ID", "DOP");
                    if (documento.Encabezado.Totales.MontoTotal != null)
                    {
                        cmd.Parameters.AddWithValue("@MontoTotal", Convert.ToDecimal(documento.Encabezado.Totales.MontoTotal?.Value));
                    }
                    if (documento.Encabezado.Totales.TotalITBIS1 != null)
                    {
                        cmd.Parameters.AddWithValue("@TotalItbis1", Convert.ToDecimal(documento.Encabezado.Totales.TotalITBIS1?.Value));
                    }
                    if (documento.Encabezado.Totales.TotalITBIS2 != null)
                    {
                        cmd.Parameters.AddWithValue("@TotalItbis2", Convert.ToDecimal(documento.Encabezado.Totales.TotalITBIS2?.Value));
                    }
                    if (documento.Encabezado.Totales.TotalITBIS3 != null)
                    {
                        cmd.Parameters.AddWithValue("@TotalItbis3", Convert.ToDecimal(documento.Encabezado.Totales.TotalITBIS3?.Value));
                    }
                    if (documento.Encabezado.Totales.MontoGravadoTotal != null)
                    {
                        cmd.Parameters.AddWithValue("@MontoGravadoTotal", Convert.ToDecimal(documento.Encabezado.Totales.MontoGravadoTotal?.Value));
                    }
                    if (documento.Encabezado.Totales.MontoGravadoTotal != null)
                    {
                        cmd.Parameters.AddWithValue("@MontoGravadoI1", Convert.ToDecimal(documento.Encabezado.Totales.MontoGravadoI1?.Value));
                    }
                    if (documento.Encabezado.Totales.MontoGravadoI2 != null)
                    {
                        cmd.Parameters.AddWithValue("@MontoGravadoI2", Convert.ToDecimal(documento.Encabezado.Totales.MontoGravadoI2?.Value));
                    }
                    if (documento.Encabezado.Totales.MontoGravadoI3 != null)
                    {
                        cmd.Parameters.AddWithValue("@MontoGravadoI3", Convert.ToDecimal(documento.Encabezado.Totales.MontoGravadoI3?.Value));
                    }
                    if (documento.Encabezado.Totales.MontoExento != null)
                    {
                        cmd.Parameters.AddWithValue("@MontoExento", Convert.ToDecimal(documento.Encabezado.Totales.MontoExento?.Value));
                    }
                    if (documento.Encabezado.Totales.MontoImpuestoAdicional != null)
                    {
                        cmd.Parameters.AddWithValue("@MontoImpuestoAdicional", Convert.ToDecimal(documento.Encabezado.Totales.MontoImpuestoAdicional?.Value));
                    }
                    if (documento.Encabezado.Totales.MontoNoFacturable != null)
                    {
                        cmd.Parameters.AddWithValue("@MontoNoFacturable", Convert.ToDecimal(documento.Encabezado.Totales.MontoNoFacturable?.Value));
                    }
                    if (documento.Encabezado.Totales.MontoPeriodo != null)
                    {
                        cmd.Parameters.AddWithValue("@MontoPeriodo", Convert.ToDecimal(documento.Encabezado.Totales.MontoPeriodo?.Value));
                    }
                    if (documento.Encabezado.Totales.ValorPagar != null)
                    {
                        cmd.Parameters.AddWithValue("@ValorPagar", Convert.ToDecimal(documento.Encabezado.Totales.ValorPagar?.Value));
                    }
                    if (documento.Encabezado.Totales.TotalITBISRetenido != null)
                    {
                        cmd.Parameters.AddWithValue("@ItbisRetenido", Convert.ToDecimal(documento.Encabezado.Totales.TotalITBISRetenido?.Value));
                    }
                    if (documento.Encabezado.Totales.TotalITBISPercepcion != null)
                    {
                        cmd.Parameters.AddWithValue("@ItbisPercibido", Convert.ToDecimal(documento.Encabezado.Totales.TotalITBISPercepcion?.Value));
                    }
                                     
                    cmd.Parameters.AddWithValue("@AcuseRecibo", fechaRecepcion);
                    cmd.Parameters.AddWithValue("@AprobacionComercial", false);
                    cmd.Parameters.AddWithValue("@created_by", "");


                    int FilaAfectadas = cmd.ExecuteNonQuery();
                    if (FilaAfectadas != -1) seGuardo = true;
                }
                catch (SqlException ex)
                {

                    throw;
                }

            }
            return seGuardo;
        }

        public async Task<bool> Guardar(SqlConnection conn, beRCompras eComprobante)
        {
            bool seGuardo = false;

            using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_ReporteEsavCompras_Guardar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Asegurar fechas válidas
                DateTime fechaEmision = eComprobante.fechaEmision < new DateTime(1753, 1, 1)
                    ? DateTime.Now
                    : eComprobante.fechaEmision;

                DateTime fechaRecepcion = eComprobante.fechaRepcepcion < new DateTime(1753, 1, 1)
                    ? DateTime.Now
                    : eComprobante.fechaRepcepcion;

                cmd.Parameters.AddWithValue("@Comprador_id", eComprobante.rncComprador ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@serie_id", eComprobante.serie ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@serie_idModifica", eComprobante.serieModifica ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@numero", eComprobante.numero);
                cmd.Parameters.AddWithValue("@FechaEmision", fechaEmision);
                cmd.Parameters.AddWithValue("@Cat06_idProveedor", eComprobante.Cat06_idProveedorr ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IDProveedor", eComprobante.rncProveedor ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@RazonSocialProveedor", eComprobante.razonSocialProveedor ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Cat02_ID", eComprobante.cat02_id ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@MontoTotal", eComprobante.montoTotal);
                cmd.Parameters.AddWithValue("@TotalItbis1", eComprobante.TotalITBISt1);
                cmd.Parameters.AddWithValue("@TotalItbis2", eComprobante.TotalITBISt2);
                cmd.Parameters.AddWithValue("@TotalItbis3", eComprobante.TotalITBISt3);
                cmd.Parameters.AddWithValue("@MontoGravadoTotal", eComprobante.MontoGravadoTotal);
                cmd.Parameters.AddWithValue("@MontoGravadoI1", eComprobante.MontoGravadoI1);
                cmd.Parameters.AddWithValue("@MontoGravadoI2", eComprobante.MontoGravadoI2);
                cmd.Parameters.AddWithValue("@MontoGravadoI3", eComprobante.MontoGravadoI3);
                cmd.Parameters.AddWithValue("@MontoExento", eComprobante.MontoExento);
                cmd.Parameters.AddWithValue("@MontoImpuestoAdicional", eComprobante.MontoImpuestoAdicional);
                cmd.Parameters.AddWithValue("@MontoNoFacturable", eComprobante.MontoNoFacturable);
                cmd.Parameters.AddWithValue("@MontoPeriodo", eComprobante.MontoPeriodo);
                cmd.Parameters.AddWithValue("@ValorPagar", eComprobante.ValorPagar);
                cmd.Parameters.AddWithValue("@ItbisRetenido", eComprobante.ItbisRetenido);
                cmd.Parameters.AddWithValue("@ItbisPercibido", eComprobante.ItbisPercibido);
                cmd.Parameters.AddWithValue("@AcuseRecibo", fechaRecepcion);
                cmd.Parameters.AddWithValue("@AprobacionComercial", false);
                cmd.Parameters.AddWithValue("@created_by", eComprobante.created_by ?? "");
                cmd.Parameters.AddWithValue("@esManual", 1);

                try
                {
                    int filasAfectadas = await cmd.ExecuteNonQueryAsync();
                    seGuardo = filasAfectadas != -1;
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("Error SQL: " + ex.Message);
                    Console.WriteLine("Código: " + ex.Number);
                    Console.WriteLine("Procedimiento: " + ex.Procedure);
                    Console.WriteLine("Línea: " + ex.LineNumber);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error general: " + ex.Message);
                }
            }

            return seGuardo;
        }
    }
}
