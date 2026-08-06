using EsavBe;
using EsavDa;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Script.Serialization;

namespace EsavBr
{
    public class brFacturaConsumo : brGenerico
    {
        public bool Guardar(beFacturaConsumo eComprobante, List<beFacturaConsumoDescuentoRecargo> lDescuentoRecargo,
    List<beFacturaConsumoFormaPago> lFormaPago, List<beFacturaConsumoImpuestoAdicional> lImpuestoAdicional,
    List<beFacturaConsumoPaginacion> lPaginacion, 
    List<beFacturaConsumoDetalle> lDetalle, List<beFacturaConsumoDetalleCodigoItem> lDetalleCI,
    List<beFacturaConsumoDetalleImpuestoAdicional> lDetalleIA, List<beFacturaConsumoDetalleSubCantidad> lbDetalleSC,
    List<beFacturaConsumoDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero,string Guid)
        {
            bool status = false;
            numero = 0;
            try
            {                
                if (eComprobante.fechaEmision != new DateTime(0001, 01, 01, 00, 00, 00))
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        using (conn)
                        {
                            conn.Open();
                            status = new daFacturaConsumo().Guardar(conn, eComprobante, out numero, Guid);
                            if (status)
                            {
                                if (lDescuentoRecargo != null)
                                {
                                    foreach (var item in lDescuentoRecargo)
                                    {
                                        item.numero = numero;
                                        item.serie_id = eComprobante.serie_id;
                                        item.cat01_id = eComprobante.cat01_id;
                                        item.emisor_id = eComprobante.emisor_id;
                                        status = new daFacturaConsumo().GuardarDescuentoRecargo(conn, item);
                                    }
                                }
                            }
                            if (status)
                            {
                                if (lFormaPago != null)
                                {
                                    foreach (var item in lFormaPago)
                                    {
                                        item.numero = numero;
                                        item.serie_id = eComprobante.serie_id;
                                        item.cat01_id = eComprobante.cat01_id;
                                        item.emisor_id = eComprobante.emisor_id;
                                        status = new daFacturaConsumo().GuardarFormaPago(conn, item);
                                    }
                                }
                            }
                            if (status)
                            {
                                if (lImpuestoAdicional != null)
                                {
                                    foreach (var item in lImpuestoAdicional)
                                    {
                                        item.numero = numero;
                                        item.serie_id = eComprobante.serie_id;
                                        item.cat01_id = eComprobante.cat01_id;
                                        item.emisor_id = eComprobante.emisor_id;
                                        status = new daFacturaConsumo().GuardarImpuestoAdicional(conn, item);
                                    }
                                }
                            }
                            if (status)
                            {
                                if (lPaginacion != null)
                                {
                                    foreach (var item in lPaginacion)
                                    {
                                        item.numero = numero;
                                        item.serie_id = eComprobante.serie_id;
                                        item.cat01_id = eComprobante.cat01_id;
                                        item.emisor_id = eComprobante.emisor_id;
                                        status = new daFacturaConsumo().GuardarPaginacion(conn, item);
                                    }
                                }
                            }
                            if (status)
                            {
                                if (lDetalle != null)
                                {
                                    //int index = 1;
                                    foreach (var item in lDetalle)
                                    {
                                        item.numero = numero;
                                        item.serie_id = eComprobante.serie_id;
                                        item.cat01_id = eComprobante.cat01_id;
                                        item.emisor_id = eComprobante.emisor_id;
                                        status = new daFacturaConsumoDetalle().Guardar(conn, item);

                                        if (status)
                                        {
                                            if (lDetalleCI != null)
                                            {
                                                List<beFacturaConsumoDetalleCodigoItem> lDetalleCITemp = lDetalleCI.Where(x => x.item == item.item).ToList();
                                                foreach (var itemCI in lDetalleCITemp)
                                                {
                                                    itemCI.numero = numero;
                                                    itemCI.serie_id = eComprobante.serie_id;
                                                    itemCI.cat01_id = eComprobante.cat01_id;
                                                    itemCI.emisor_id = eComprobante.emisor_id;
                                                    status = new daFacturaConsumoDetalle().GuardarCodigoItem(conn, itemCI);
                                                }
                                            }
                                        }
                                        if (status)
                                        {
                                            if (lDetalleIA != null)
                                            {
                                                List<beFacturaConsumoDetalleImpuestoAdicional> lDetalleIATemp = lDetalleIA.Where(x => x.item == item.item).ToList();
                                                foreach (var itemIA in lDetalleIATemp)
                                                {
                                                    itemIA.numero = numero;
                                                    itemIA.serie_id = eComprobante.serie_id;
                                                    itemIA.cat01_id = eComprobante.cat01_id;
                                                    itemIA.emisor_id = eComprobante.emisor_id;
                                                    status = new daFacturaConsumoDetalle().GuardarImpuestoAdicional(conn, itemIA);
                                                }
                                            }
                                        }

                                        if (status)
                                        {
                                            if (lbDetalleSC != null)
                                            {
                                                List<beFacturaConsumoDetalleSubCantidad> lDetalleSCTemp = lbDetalleSC.Where(x => x.item == item.item).ToList();
                                                foreach (var itemSC in lDetalleSCTemp)
                                                {
                                                    itemSC.numero = numero;
                                                    itemSC.serie_id = eComprobante.serie_id;
                                                    itemSC.cat01_id = eComprobante.cat01_id;
                                                    itemSC.emisor_id = eComprobante.emisor_id;
                                                    status = new daFacturaConsumoDetalle().GuardarSubCantidad(conn, itemSC);
                                                }
                                            }
                                        }

                                        if (status)
                                        {
                                            if (lDetalleSDR != null)
                                            {
                                                List<beFacturaConsumoDetalleSubDescuentoRecargo> lDetalleSDRTemp = lDetalleSDR.Where(x => x.item == item.item).ToList();
                                                foreach (var itemSDR in lDetalleSDRTemp)
                                                {
                                                    itemSDR.numero = numero;
                                                    itemSDR.serie_id = eComprobante.serie_id;
                                                    itemSDR.cat01_id = eComprobante.cat01_id;
                                                    itemSDR.emisor_id = eComprobante.emisor_id;
                                                    status = new daFacturaConsumoDetalle().GuardarSubDescuentoRecargo(conn, itemSDR);
                                                }
                                            }
                                        }
                                        //index++;
                                    }
                                }
                            }
                            if (status)
                            {
                                new daStockDocumentoEmitidos().UpdateStockDocumentoEmitido(conn, eComprobante.emisor_id);
                                new brDocumentosEmitidos().ProcesoStockDocumentos(conn, eComprobante.cat01_id, eComprobante.emisor_id);
                            }

                            if (status) scope.Complete();

                            conn.Dispose();
                            conn.Close();
                        }
                    }

                    using (TransactionScope scope = new TransactionScope())
                    {
                        using (connConfig)
                        {
                            connConfig.Open();
                            if (status)
                            {
                                if (lCampoAdicional != null)
                                {
                                    foreach (beEmisorCampoAdicionalRegistro item in lCampoAdicional)
                                    {
                                        item.IdEmisor = eComprobante.emisor_id;
                                        item.Serie = eComprobante.serie_id;
                                        item.Numero = numero;
                                        status = new daEmisorCampoAdicionalRegistro().Guardar(connConfig, item);

                                        if (!status)
                                        {
                                            scope.Dispose();
                                            break;
                                        }
                                    }
                                }
                            }

                            if (status) scope.Complete();
                            connConfig.Dispose();
                            connConfig.Close();
                        }
                    }
                }

                if (!status) { _ = LogSeguimiento($"{eComprobante.fechaEmision}"); }

            }
            catch (Exception ex)
            {
                status = false;
                numero = 0;
                _ = LogAsync("Guardar_FacturaConsumo", ex, this.GetType().ToString());
            }
            return status;
        }
    }
}
