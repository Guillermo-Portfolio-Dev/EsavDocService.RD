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
    public class brExportacion : brGenerico
    {
        public bool Guardar(beExportacion eComprobante, List<beExportacionDescuentoRecargo> lDescuentoRecargo, 
            List<beExportacionFormaPago> lFormaPago, List<beExportacionPaginacion> lPaginacion, 
            List<beExportacionDetalle> lDetalle, 
            List<beExportacionDetalleCodigoItem> lDetalleCI, List<beExportacionDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            bool status = false;
            numero = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (conn)
                    {
                        conn.Open();
                        status = new daExportacion().Guardar(conn, eComprobante, out numero);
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
                                    status = new daExportacion().GuardarDescuentoRecargo(conn, item);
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
                                    status = new daExportacion().GuardarFormaPago(conn, item);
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
                                    status = new daExportacion().GuardarPaginacion(conn, item);
                                }
                            }
                        }
                        if (status)
                        {
                            if (lDetalle != null)
                            {
                                foreach (var item in lDetalle)
                                {
                                    item.numero = numero;
                                    item.serie_id = eComprobante.serie_id;
                                    item.cat01_id = eComprobante.cat01_id;
                                    item.emisor_id = eComprobante.emisor_id;
                                    status = new daExportacionDetalle().Guardar(conn, item);

                                    if (status)
                                    {
                                        if (lDetalleCI != null)
                                        {
                                            List<beExportacionDetalleCodigoItem> lDetalleCITemp = lDetalleCI.Where(x => x.item == item.item).ToList();
                                            foreach (var itemCI in lDetalleCITemp)
                                            {
                                                itemCI.numero = numero;
                                                itemCI.serie_id = eComprobante.serie_id;
                                                itemCI.cat01_id = eComprobante.cat01_id;
                                                itemCI.emisor_id = eComprobante.emisor_id;
                                                status = new daExportacionDetalle().GuardarCodigoItem(conn, itemCI);
                                            }
                                        }
                                    }
                                    if (status)
                                    {
                                        if (lDetalleSDR != null)
                                        {
                                            List<beExportacionDetalleSubDescuentoRecargo> lDetalleSDRTemp = lDetalleSDR.Where(x => x.item == item.item).ToList();
                                            foreach (var itemSDR in lDetalleSDRTemp)
                                            {
                                                itemSDR.numero = numero;
                                                itemSDR.serie_id = eComprobante.serie_id;
                                                itemSDR.cat01_id = eComprobante.cat01_id;
                                                itemSDR.emisor_id = eComprobante.emisor_id;
                                                status = new daExportacionDetalle().GuardarSubDescuentoRecargo(conn, itemSDR);
                                            }
                                        }
                                    }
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
                _ = LogAsync("Guardar_ComprobanteExportacion", ex, this.GetType().ToString());
            }
            return status;
        }
    }
}
