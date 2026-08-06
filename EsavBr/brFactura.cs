using EsavBe;
using EsavDa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;

namespace EsavBr
{
    public class brFactura : brGenerico
    {
        public bool Save(beFactura eComprobante, List<beFacturaDescuentoRecargo> lDescuentoRecargo, 
            List<beFacturaFormaPago> lFormaPago, List<beFacturaImpuestoAdicional> lImpuestoAdicional, 
            List<beFacturaPaginacion> lPaginacion,
            List<beFacturaDetalle> lDetalle, List<beFacturaDetalleCodigoItem> lDetalleCI, 
            List<beFacturaDetalleImpuestoAdicional> lDetalleIA, List<beFacturaDetalleSubCantidad> lbDetalleSC, 
            List<beFacturaDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            bool status = false;
            numero = 0;
            try
            {
                using(TransactionScope scope = new TransactionScope())
                {
                    using (conn)
                    {
                        conn.Open();
                        //_ = LogSeguimiento("Incio_Guardar31");/*LOG_SEGUIMIENTO*/
                        status = new daFactura().Save(conn, eComprobante, out numero);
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
                                    status = new daFactura().SaveDescuentoRecargo(conn, item);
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
                                    status = new daFactura().SaveFormaPago(conn, item);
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
                                    status = new daFactura().SaveImpuestoAdicional(conn, item);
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
                                    status = new daFactura().GuardarPaginacion(conn, item);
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
                                    status = new daFacturaDetalle().Save(conn, item);

                                    if (status)
                                    {
                                        if (lDetalleCI != null)
                                        {
                                            List<beFacturaDetalleCodigoItem> lDetalleCITemp = lDetalleCI.Where(x => x.item == item.item).ToList();
                                            foreach (var itemCI in lDetalleCITemp)
                                            {
                                                itemCI.numero = numero;
                                                itemCI.serie_id = eComprobante.serie_id;
                                                itemCI.cat01_id = eComprobante.cat01_id;
                                                itemCI.emisor_id = eComprobante.emisor_id;
                                                status = new daFacturaDetalle().SaveCodigoItem(conn, itemCI);
                                            }
                                        }
                                    }
                                    if (status)
                                    {
                                        if (lDetalleIA != null)
                                        {
                                            List<beFacturaDetalleImpuestoAdicional> lDetalleIATemp = lDetalleIA.Where(x => x.item == item.item).ToList();
                                            foreach (var itemIA in lDetalleIATemp)
                                            {
                                                itemIA.numero = numero;
                                                itemIA.serie_id = eComprobante.serie_id;
                                                itemIA.cat01_id = eComprobante.cat01_id;
                                                itemIA.emisor_id = eComprobante.emisor_id;
                                                status = new daFacturaDetalle().SaveImpuestoAdicional(conn, itemIA);
                                            }
                                        }
                                    }

                                    if (status)
                                    {
                                        if (lbDetalleSC != null)
                                        {
                                            List<beFacturaDetalleSubCantidad> lDetalleSCTemp = lbDetalleSC.Where(x => x.item == item.item).ToList();
                                            foreach (var itemSC in lDetalleSCTemp)
                                            {
                                                itemSC.numero = numero;
                                                itemSC.serie_id = eComprobante.serie_id;
                                                itemSC.cat01_id = eComprobante.cat01_id;
                                                itemSC.emisor_id = eComprobante.emisor_id;
                                                status = new daFacturaDetalle().SaveSubCantidad(conn, itemSC);
                                            }
                                        }
                                    }

                                    if (status)
                                    {
                                        if (lDetalleSDR != null)
                                        {
                                            List<beFacturaDetalleSubDescuentoRecargo> lDetalleSDRTemp = lDetalleSDR.Where(x => x.item == item.item).ToList();
                                            foreach (var itemSDR in lDetalleSDRTemp)
                                            {
                                                itemSDR.numero = numero;
                                                itemSDR.serie_id = eComprobante.serie_id;
                                                itemSDR.cat01_id = eComprobante.cat01_id;
                                                itemSDR.emisor_id = eComprobante.emisor_id;
                                                status = new daFacturaDetalle().SaveSubDescuentoRecargo(conn, itemSDR);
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
            catch (Exception ex)
            {
                status = false;
                numero = 0;
                _ = LogAsync("Save", ex, this.GetType().ToString());
            }
            //_ = LogSeguimiento("Guardar31");/*LOG_SEGUIMIENTO*/
            return status;
        }
    }
}
