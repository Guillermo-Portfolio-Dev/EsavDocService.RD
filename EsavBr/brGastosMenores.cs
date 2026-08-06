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
    public class brGastosMenores : brGenerico
    {
        public bool Guardar(beGastosMenores eComprobante, List<beGastosMenoresPaginacion> lPaginacion,
            List<beGastosMenoresDetalle> lDetalle, List<beGastosMenoresDetalleCodigoItem> lDetalleCI, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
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
                        status = new daGastosMenores().Guardar(conn, eComprobante, out numero);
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
                                    status = new daGastosMenores().GuardarPaginacion(conn, item);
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
                                    status = new daGastosMenoresDetalle().Guardar(conn, item);

                                    if (status)
                                    {
                                        if (lDetalleCI != null)
                                        {
                                            List<beGastosMenoresDetalleCodigoItem> lDetalleCITemp = lDetalleCI.Where(x => x.item == item.item).ToList();
                                            foreach (var itemCI in lDetalleCITemp)
                                            {
                                                itemCI.numero = numero;
                                                itemCI.serie_id = eComprobante.serie_id;
                                                itemCI.cat01_id = eComprobante.cat01_id;
                                                itemCI.emisor_id = eComprobante.emisor_id;
                                                status = new daGastosMenoresDetalle().GuardarCodigoItem(conn, itemCI);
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
                _ = LogAsync("Guardar_GastosMenores", ex, this.GetType().ToString());
            }
            return status;
        }
    }
}
