using EsavBe;
using EsavDa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace EsavBr
{
    public class brNotaDebito : brGenerico
    {
        public bool Guardar(beNotaDebito eNotaDebito, List<beNotaDebitoDescuentoRecargo> lDescuentoRecargo,
            List<beNotaDebitoFormaPago> lFormaPago, List<beNotaDebitoImpuestoAdicional> lImpuestoAdicional, List<beNotaDebitoPaginacion> lPaginacion,
            List<beNotaDebitoDetalle> lDetalle, List<beNotaDebitoDetalleCodigoItem> lDetalleCI,
            List<beNotaDebitoDetalleImpuestoAdicional> lDetalleIA, List<beNotaDebitoDetalleSubDescuentoRecargo> lDetalleSDR,
            List<beNotaDebitoDetalleSubCantidad> lDetalleSC, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            bool status = false;
            numero = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    conn.Open();
                    status = new daNotaDebito().Guardar(conn, eNotaDebito, out numero);
                    if (status)
                    {
                        if (lDescuentoRecargo != null)
                        {
                            foreach (var item in lDescuentoRecargo)
                            {
                                item.numero = numero;
                                item.serie_id = eNotaDebito.serie_id;
                                item.cat01_id = eNotaDebito.cat01_id;
                                item.emisor_id = eNotaDebito.emisor_id;
                                status = new daNotaDebito().GuardarDescuentoRecargo(conn, item);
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
                                item.serie_id = eNotaDebito.serie_id;
                                item.cat01_id = eNotaDebito.cat01_id;
                                item.emisor_id = eNotaDebito.emisor_id;
                                status = new daNotaDebito().GuardarFormaPago(conn, item);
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
                                item.serie_id = eNotaDebito.serie_id;
                                item.cat01_id = eNotaDebito.cat01_id;
                                item.emisor_id = eNotaDebito.emisor_id;
                                status = new daNotaDebito().GuardarImpuestoAdicional(conn, item);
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
                                item.serie_id = eNotaDebito.serie_id;
                                item.cat01_id = eNotaDebito.cat01_id;
                                item.emisor_id = eNotaDebito.emisor_id;
                                status = new daNotaDebito().GuardarPaginacion(conn, item);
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
                                item.serie_id = eNotaDebito.serie_id;
                                item.cat01_id = eNotaDebito.cat01_id;
                                item.emisor_id = eNotaDebito.emisor_id;
                                status = new daNotaDebitoDetalle().Guardar(conn, item);
                                if (status)
                                {
                                    if (lDetalleCI != null)
                                    {
                                        List<beNotaDebitoDetalleCodigoItem> lDetalleCITemp = lDetalleCI.Where(x => x.item == item.item).ToList();
                                        foreach (var itemCI in lDetalleCITemp)
                                        {
                                            itemCI.numero = numero;
                                            itemCI.serie_id = eNotaDebito.serie_id;
                                            itemCI.cat01_id = eNotaDebito.cat01_id;
                                            itemCI.emisor_id = eNotaDebito.emisor_id;
                                            status = new daNotaDebitoDetalle().GuardarCodigoItem(conn, itemCI);
                                        }
                                    }
                                }
                                if (status)
                                {
                                    if (lDetalleIA != null)
                                    {
                                        List<beNotaDebitoDetalleImpuestoAdicional> lDetalleIATemp = lDetalleIA.Where(x => x.item == item.item).ToList();
                                        foreach (var itemIA in lDetalleIATemp)
                                        {
                                            itemIA.numero = numero;
                                            itemIA.serie_id = eNotaDebito.serie_id;
                                            itemIA.cat01_id = eNotaDebito.cat01_id;
                                            itemIA.emisor_id = eNotaDebito.emisor_id;
                                            status = new daNotaDebitoDetalle().GuardarImpuestoAdicional(conn, itemIA);
                                        }
                                    }
                                }
                                if (status)
                                {
                                    if (lDetalleSDR != null)
                                    {
                                        List<beNotaDebitoDetalleSubDescuentoRecargo> lDetalleSDRTemp = lDetalleSDR.Where(x => x.item == item.item).ToList();
                                        foreach (var itemSDR in lDetalleSDRTemp)
                                        {
                                            itemSDR.numero = numero;
                                            itemSDR.serie_id = eNotaDebito.serie_id;
                                            itemSDR.cat01_id = eNotaDebito.cat01_id;
                                            itemSDR.emisor_id = eNotaDebito.emisor_id;
                                            status = new daNotaDebitoDetalle().GuardarSubDescuentoRecargo(conn, itemSDR);
                                        }
                                    }
                                }
                                if (status)
                                {
                                    if (lDetalleSC != null)
                                    {
                                        List<beNotaDebitoDetalleSubCantidad> lDetalleSCTemp = lDetalleSC.Where(x => x.item == item.item).ToList();
                                        foreach (var itemSC in lDetalleSCTemp)
                                        {
                                            itemSC.numero = numero;
                                            itemSC.serie_id = eNotaDebito.serie_id;
                                            itemSC.cat01_id = eNotaDebito.cat01_id;
                                            itemSC.emisor_id = eNotaDebito.emisor_id;
                                            status = new daNotaDebitoDetalle().GuardarSubCantidad(conn, itemSC);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (status)
                    {
                        new daStockDocumentoEmitidos().UpdateStockDocumentoEmitido(conn, eNotaDebito.emisor_id);
                        new brDocumentosEmitidos().ProcesoStockDocumentos(conn, eNotaDebito.cat01_id, eNotaDebito.emisor_id);
                    }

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
                                    item.IdEmisor = eNotaDebito.emisor_id;
                                    item.Serie = eNotaDebito.serie_id;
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
                _ = LogAsync("Guardar_NotaDebito", ex, this.GetType().ToString());
            }
            return status;
        }
    }
}
