using EsavBe;
using EsavDa;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Transactions;

namespace EsavBr
{
    public class brCompras : brGenerico
    {
        public bool Guardar(beCompras eComprobante, List<beComprasDescuentoRecargo> lDescuentoRecargo,
            List<beComprasFormaPago> lFormaPago, List<beComprasPaginacion> lPaginacion,
            List<beComprasDetalle> lDetalle,
            List<beComprasDetalleCodigoItem> lDetalleCI, List<beComprasDetalleSubDescuentoRecargo> lDetalleSDR, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            bool status = false;
            numero = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (SqlConnection conn = CrearConexion())
                    {
                        conn.Open();
                        status = new daCompras().Guardar(conn, eComprobante, out numero);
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
                                    status = new daCompras().GuardarDescuentoRecargo(conn, item);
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
                                    status = new daCompras().GuardarFormaPago(conn, item);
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
                                    status = new daCompras().GuardarPaginacion(conn, item);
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
                                    status = new daComprasDetalle().Guardar(conn, item);

                                    if (status)
                                    {
                                        if (lDetalleCI != null)
                                        {
                                            List<beComprasDetalleCodigoItem> lDetalleCITemp = lDetalleCI.Where(x => x.item == item.item).ToList();
                                            foreach (var itemCI in lDetalleCITemp)
                                            {
                                                itemCI.numero = numero;
                                                itemCI.serie_id = eComprobante.serie_id;
                                                itemCI.cat01_id = eComprobante.cat01_id;
                                                itemCI.emisor_id = eComprobante.emisor_id;
                                                status = new daComprasDetalle().GuardarCodigoItem(conn, itemCI);
                                            }
                                        }
                                    }
                                    if (status)
                                    {
                                        if (lDetalleSDR != null)
                                        {
                                            List<beComprasDetalleSubDescuentoRecargo> lDetalleSDRTemp = lDetalleSDR.Where(x => x.item == item.item).ToList();
                                            foreach (var itemSDR in lDetalleSDRTemp)
                                            {
                                                itemSDR.numero = numero;
                                                itemSDR.serie_id = eComprobante.serie_id;
                                                itemSDR.cat01_id = eComprobante.cat01_id;
                                                itemSDR.emisor_id = eComprobante.emisor_id;
                                                status = new daComprasDetalle().GuardarSubDescuentoRecargo(conn, itemSDR);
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

                        //conn.Dispose();
                        //conn.Close();
                    }
                }

                using (TransactionScope scope = new TransactionScope())
                {
                    using (SqlConnection connConfig = CrearConexionConfig())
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
                        //connConfig.Dispose();
                        //connConfig.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                status = false;
                numero = 0;
                _ = LogAsync("Guardar_Compras", ex, this.GetType().ToString());
            }
            return status;
        }
    }
}
