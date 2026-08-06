using EsavBe;
using EsavDa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;

namespace EsavBr
{
    public class brCotizacion : brGenerico
    {
        public bool Guardar(beCotizacion eCotizacion, List<beCotizacionDescuentoRecargo> lDescuentoRecargo,
            List<beCotizacionImpuestoAdicional> lImpuestoAdicional, List<beCotizacionDetalle> lDetalle,
            List<beCotizacionDetalleCodigoItem> lDetalleCI, List<beCotizacionDetalleImpuestoAdicional> lDetalleIA,
            List<beCotizacionDetalleSubCantidad> lbDetalleSC,List<beCotizacionDetalleSubDescuentoRecargo> lDetalleSDR,
            List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            bool status = false;
            numero = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    conn.Open();
                    status = new daCotizacion().Guardar(conn, eCotizacion, out numero);
                    if (status)
                    {
                        if (lImpuestoAdicional != null)
                        {
                            foreach (var item in lImpuestoAdicional)
                            {
                                item.numero = numero;
                                item.serie_id = eCotizacion.serie_id;
                                item.cat01_id = eCotizacion.cat01_id;
                                item.emisor_id = eCotizacion.emisor_id;
                                status = new daCotizacion().GuardarImpuestoAdicional(conn, item);
                            }
                        }
                    }
                    if (status)
                    {
                        if (lDescuentoRecargo != null)
                        {
                            foreach (var item in lDescuentoRecargo)
                            {
                                item.numero = numero;
                                item.serie_id = eCotizacion.serie_id;
                                item.cat01_id = eCotizacion.cat01_id;
                                item.emisor_id = eCotizacion.emisor_id;
                                status = new daCotizacion().GuardarDescuentoRecargo(conn, item);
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
                                item.serie_id = eCotizacion.serie_id;
                                item.cat01_id = eCotizacion.cat01_id;
                                item.emisor_id = eCotizacion.emisor_id;
                                status = new daCotizacionDetalle().Guardar(conn, item);
                                if (status)
                                {
                                    if (lDetalleCI != null)
                                    {
                                        List<beCotizacionDetalleCodigoItem> lDetalleCITemp = lDetalleCI.Where(x => x.item == item.item).ToList();
                                        foreach (var itemCI in lDetalleCITemp)
                                        {
                                            itemCI.numero = numero;
                                            itemCI.serie_id = eCotizacion.serie_id;
                                            itemCI.cat01_id = eCotizacion.cat01_id;
                                            itemCI.emisor_id = eCotizacion.emisor_id;
                                            status = new daCotizacionDetalle().SaveCodigoItem(conn, itemCI);
                                        }
                                    }
                                }
                                if (status)
                                {
                                    if (lDetalleIA != null)
                                    {
                                        List<beCotizacionDetalleImpuestoAdicional> lDetalleIATemp = lDetalleIA.Where(x => x.item == item.item).ToList();
                                        foreach (var itemIA in lDetalleIATemp)
                                        {
                                            itemIA.numero = numero;
                                            itemIA.serie_id = eCotizacion.serie_id;
                                            itemIA.cat01_id = eCotizacion.cat01_id;
                                            itemIA.emisor_id = eCotizacion.emisor_id;
                                            status = new daCotizacionDetalle().GuardarImpuestoAdicional(conn, itemIA);
                                        }
                                    }
                                }
                                if (status)
                                {
                                    if (lDetalleSDR != null)
                                    {
                                        List<beCotizacionDetalleSubDescuentoRecargo> lDetalleSDRTemp = lDetalleSDR.Where(x => x.item == item.item).ToList();
                                        foreach (var itemSDR in lDetalleSDRTemp)
                                        {
                                            itemSDR.numero = numero;
                                            itemSDR.serie_id = eCotizacion.serie_id;
                                            itemSDR.cat01_id = eCotizacion.cat01_id;
                                            itemSDR.emisor_id = eCotizacion.emisor_id;
                                            status = new daCotizacionDetalle().GuardarSubDescuentoRecargo(conn, itemSDR);
                                        }
                                    }
                                }
                                if (status)
                                {
                                    if (lbDetalleSC != null)
                                    {
                                        List<beCotizacionDetalleSubCantidad> lDetalleSCTemp = lbDetalleSC.Where(x => x.item == item.item).ToList();
                                        foreach (var itemSC in lDetalleSCTemp)
                                        {
                                            itemSC.numero = numero;
                                            itemSC.serie_id = eCotizacion.serie_id;
                                            itemSC.cat01_id = eCotizacion.cat01_id;
                                            itemSC.emisor_id = eCotizacion.emisor_id;
                                            status = new daCotizacionDetalle().GuardarSubCantidad(conn, itemSC);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    //if (status)
                    //{
                    //    new daStockDocumentoEmitidos().UpdateStockDocumentoEmitido(conn, eCotizacion.emisor_id);
                    //    new brDocumentosEmitidos().ProcesoStockDocumentos(conn, eCotizacion.cat01_id, eCotizacion.emisor_id);
                    //}

                    if (status) scope.Complete();
                    conn.Dispose();
                    conn.Close();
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
                                    item.IdEmisor = eCotizacion.emisor_id;
                                    item.Serie = eCotizacion.serie_id;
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
                _ = LogAsync("GuardarCotizacion", ex, this.GetType().ToString());
            }
            return status;
        }
    }
}
