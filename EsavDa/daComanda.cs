using EsavBe;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavDa
{
    public class daComanda
    {
        //public bool Guardar(SqlConnection cnn, beComanda eComanda, out int outNumero)
        //{
        //    bool status = false;
        //    outNumero = 0;
        //    using (SqlCommand cmd = new SqlCommand("dbo.spTransaccion_Comanda_Guardar", cnn))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@serie_id", eComanda.serie_id);
        //        cmd.Parameters.AddWithValue("@version", eComanda.version);
        //        cmd.Parameters.AddWithValue("@cat01_id", eComanda.cat01_id);
        //        if (eComanda.fechaVencSecuencia != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencSecuencia", eComanda.fechaVencSecuencia);
        //        cmd.Parameters.AddWithValue("@envioDiferido", eComanda.envioDiferido);
        //        cmd.Parameters.AddWithValue("@cat16_id", eComanda.cat16_id);
        //        cmd.Parameters.AddWithValue("@cat51_id", eComanda.cat51_id);
        //        cmd.Parameters.AddWithValue("@cat60_id", eComanda.cat60_id);
        //        if (eComanda.fechaLimitePago != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaLimitePago", eComanda.fechaLimitePago);
        //        cmd.Parameters.AddWithValue("@terminoPago", eComanda.terminoPago);
        //        cmd.Parameters.AddWithValue("@cat61_id", eComanda.cat61_id);
        //        cmd.Parameters.AddWithValue("@numeroCuentaPago", eComanda.numeroCuentaPago);
        //        cmd.Parameters.AddWithValue("@bancoPago", eComanda.bancoPago);
        //        if (eComanda.fechaDesde != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaDesde", eComanda.fechaDesde);
        //        if (eComanda.fechaHasta != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaHasta", eComanda.fechaHasta);
        //        cmd.Parameters.AddWithValue("@totalPaginas", eComanda.totalPaginas);
        //        cmd.Parameters.AddWithValue("@sede_id", eComanda.sede_id);
        //        cmd.Parameters.AddWithValue("@emisor_id", eComanda.emisor_id);
        //        cmd.Parameters.AddWithValue("@cat06_idEmisor", eComanda.cat06_idEmisor);
        //        cmd.Parameters.AddWithValue("@razonSocialEmisor", eComanda.razonSocialEmisor);
        //        cmd.Parameters.AddWithValue("@nombreComercialEmisor", eComanda.nombreComercialEmisor);
        //        cmd.Parameters.AddWithValue("@nombreSede", eComanda.nombreSede);
        //        cmd.Parameters.AddWithValue("@direccionEmisor", eComanda.direccionEmisor);
        //        cmd.Parameters.AddWithValue("@ubigeoEmisor", eComanda.ubigeoEmisor);
        //        cmd.Parameters.AddWithValue("@distritoEmisor", eComanda.distritoEmisor);
        //        cmd.Parameters.AddWithValue("@municipioEmisor", eComanda.municipioEmisor);
        //        cmd.Parameters.AddWithValue("@provinciaEmisor", eComanda.provinciaEmisor);
        //        cmd.Parameters.AddWithValue("@telefonoEmisor", eComanda.telefonoEmisor);
        //        cmd.Parameters.AddWithValue("@emailEmisor", eComanda.emailEmisor);
        //        cmd.Parameters.AddWithValue("@webSiteEmisor", eComanda.webSiteEmisor);
        //        cmd.Parameters.AddWithValue("@actividadEconomica", eComanda.actividadEconomica);
        //        cmd.Parameters.AddWithValue("@codigoVendedor", eComanda.codigoVendedor);
        //        cmd.Parameters.AddWithValue("@numeroComandaInterna", eComanda.numeroFacturaInterna);
        //        cmd.Parameters.AddWithValue("@numeroPedidoInterno", eComanda.numeroPedidoInterno);
        //        cmd.Parameters.AddWithValue("@zonaVenta", eComanda.zonaVenta);
        //        cmd.Parameters.AddWithValue("@rutaVenta", eComanda.rutaVenta);
        //        cmd.Parameters.AddWithValue("@infoAdicionalEmisor", eComanda.infoAdicionalEmisor);
        //        if (eComanda.fechaEmision != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmision", eComanda.fechaEmision);
        //        //if (eComanda.fechaVencimiento != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaVencimiento", eComanda.fechaVencimiento);
        //        cmd.Parameters.AddWithValue("@idComprador", eComanda.idComprador);
        //        cmd.Parameters.AddWithValue("@cat06_idComprador", eComanda.cat06_idComprador);
        //        cmd.Parameters.AddWithValue("@razonSocialComprador", eComanda.razonSocialComprador);
        //        cmd.Parameters.AddWithValue("@contactoComprador", eComanda.contactoComprador);
        //        cmd.Parameters.AddWithValue("@emailComprador", eComanda.emailComprador);
        //        cmd.Parameters.AddWithValue("@direccionComprador", eComanda.direccionComprador);
        //        cmd.Parameters.AddWithValue("@ubigeoComprador", eComanda.ubigeoComprador);
        //        cmd.Parameters.AddWithValue("@distritoComprador", eComanda.distritoComprador);
        //        cmd.Parameters.AddWithValue("@municipioComprador", eComanda.municipioComprador);
        //        cmd.Parameters.AddWithValue("@provinciaComprador", eComanda.provinciaComprador);
        //        if (eComanda.fechaEntrega != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEntrega", eComanda.fechaEntrega);
        //        cmd.Parameters.AddWithValue("@contactoEntrega", eComanda.contactoEntrega);
        //        cmd.Parameters.AddWithValue("@direccionEntrega", eComanda.direccionEntrega);
        //        cmd.Parameters.AddWithValue("@telefonoEntrega", eComanda.telefonoEntrega);
        //        if (eComanda.fechaOrdenCompra != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaOrdenCompra", eComanda.fechaOrdenCompra);
        //        cmd.Parameters.AddWithValue("@numeroOrdenCompra", eComanda.numeroOrdenCompra);
        //        cmd.Parameters.AddWithValue("@codigoInternoComprador", eComanda.codigoInternoComprador);
        //        cmd.Parameters.AddWithValue("@responsablePago", eComanda.responsablePago);
        //        cmd.Parameters.AddWithValue("@infoAdicionalComprador", eComanda.infoAdicionalComprador);
        //        if (eComanda.fechaEmbarque != DateTime.MinValue) cmd.Parameters.AddWithValue("@fechaEmbarque", eComanda.fechaEmbarque);
        //        cmd.Parameters.AddWithValue("@numeroEmbarque", eComanda.numeroEmbarque);
        //        cmd.Parameters.AddWithValue("@numeroContenedor", eComanda.numeroContenedor);
        //        cmd.Parameters.AddWithValue("@numeroReferencia", eComanda.numeroReferencia);
        //        cmd.Parameters.AddWithValue("@pesoBruto", eComanda.pesoBruto);
        //        cmd.Parameters.AddWithValue("@pesoNeto", eComanda.pesoNeto);
        //        cmd.Parameters.AddWithValue("@cat03_idPesoBruto", eComanda.cat03_idPesoBruto);
        //        cmd.Parameters.AddWithValue("@cat03_idPesoNeto", eComanda.cat03_idPesoNeto);
        //        cmd.Parameters.AddWithValue("@cantidadBulto", eComanda.cantidadBulto);
        //        cmd.Parameters.AddWithValue("@cat03_idBulto", eComanda.cat03_idBulto);
        //        cmd.Parameters.AddWithValue("@volumenBulto", eComanda.volumenBulto);
        //        cmd.Parameters.AddWithValue("@cat03_idVolumenBulto", eComanda.cat03_idVolumenBulto);
        //        cmd.Parameters.AddWithValue("@conductor", eComanda.conductor);
        //        cmd.Parameters.AddWithValue("@documentoTransporte", eComanda.documentoTransporte);
        //        cmd.Parameters.AddWithValue("@ficha", eComanda.ficha);
        //        cmd.Parameters.AddWithValue("@placa", eComanda.placa);
        //        cmd.Parameters.AddWithValue("@rutaTransporte", eComanda.rutaTransporte);
        //        cmd.Parameters.AddWithValue("@zonaTransporte", eComanda.zonaTransporte);
        //        cmd.Parameters.AddWithValue("@numeroAlbaran", eComanda.numeroAlbaran);
        //        cmd.Parameters.AddWithValue("@montoGravadoTotal", eComanda.montoGravadoTotal);
        //        cmd.Parameters.AddWithValue("@montoGravadoI1", eComanda.montoGravadoI1);
        //        cmd.Parameters.AddWithValue("@montoGravadoI2", eComanda.montoGravadoI2);
        //        cmd.Parameters.AddWithValue("@montoGravadoI3", eComanda.montoGravadoI3);
        //        cmd.Parameters.AddWithValue("@montoExento", eComanda.montoExento);
        //        cmd.Parameters.AddWithValue("@ITBISt1", eComanda.ITBISt1);
        //        cmd.Parameters.AddWithValue("@ITBISt2", eComanda.ITBISt2);
        //        cmd.Parameters.AddWithValue("@ITBISt3", eComanda.ITBISt3);
        //        cmd.Parameters.AddWithValue("@TotalITBIS", eComanda.TotalITBIS);
        //        cmd.Parameters.AddWithValue("@TotalITBISt1", eComanda.TotalITBISt1);
        //        cmd.Parameters.AddWithValue("@TotalITBISt2", eComanda.TotalITBISt2);
        //        cmd.Parameters.AddWithValue("@TotalITBISt3", eComanda.TotalITBISt3);
        //        cmd.Parameters.AddWithValue("@montoImpuestoAdicional", eComanda.montoImpuestoAdicional);
        //        cmd.Parameters.AddWithValue("@montoTotal", eComanda.montoTotal);
        //        cmd.Parameters.AddWithValue("@montoNoComandable", eComanda.montoNoFacturable);
        //        cmd.Parameters.AddWithValue("@montoPeriodo", eComanda.montoPeriodo);
        //        cmd.Parameters.AddWithValue("@saldoAnterior", eComanda.saldoAnterior);
        //        cmd.Parameters.AddWithValue("@montoAvancePago", eComanda.montoAvancePago);
        //        cmd.Parameters.AddWithValue("@ValorPagar", eComanda.ValorPagar);
        //        cmd.Parameters.AddWithValue("@TotalMontoITBISRetenido", eComanda.TotalMontoITBISRetenido);
        //        cmd.Parameters.AddWithValue("@TotalMontoRetencionRenta", eComanda.TotalMontoRetencionRenta);
        //        cmd.Parameters.AddWithValue("@TotalMontoITBISPercibido", eComanda.TotalMontoITBISPercibido);
        //        cmd.Parameters.AddWithValue("@TotalMontoPercepcionRenta", eComanda.TotalMontoPercepcionRenta);
        //        cmd.Parameters.AddWithValue("@cat02_id", eComanda.cat02_id);
        //        cmd.Parameters.AddWithValue("@tipoCambio", eComanda.tipoCambio);
        //        cmd.Parameters.AddWithValue("@anulado", eComanda.anulado);
        //        cmd.Parameters.AddWithValue("@created_by", eComanda.created_by);
        //        cmd.Parameters.AddWithValue("@correlativoFinal", eComanda.correlativoFinal);

        //        cmd.Parameters.AddWithValue("@numero", eComanda.numero).Direction = ParameterDirection.Output;

        //        int filasAfectadas = cmd.ExecuteNonQuery();
        //        if (filasAfectadas != -1)
        //        {
        //            outNumero = (int)cmd.Parameters["@numero"].Value;
        //            status = true;
        //        }
        //    }
        //    return status;
        //}
    }
}
