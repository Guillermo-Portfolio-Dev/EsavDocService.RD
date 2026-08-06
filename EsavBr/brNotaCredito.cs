using EsavBe;
using EsavDa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;

namespace EsavBr
{
    public class brNotaCredito : brGenerico
    {
        public bool Guardar(beNotaCredito eNotaCredito, List<beNotaCreditoDescuentoRecargo> lDescuentoRecargo,
            List<beNotaCreditoImpuestoAdicional> lImpuestoAdicional, List<beNotaCreditoPaginacion> lPaginacion,
            List<beNotaCreditoDetalle> lDetalle, List<beNotaCreditoDetalleCodigoItem> lDetalleCI,
            List<beNotaCreditoDetalleImpuestoAdicional> lDetalleIA, List<beNotaCreditoDetalleSubDescuentoRecargo> lDetalleSDR,
            List<beNotaCreditoDetalleSubCantidad> lDetalleSC, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            bool status = false;
            numero = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    conn.Open();
                    status = new daNotaCredito().Guardar(conn, eNotaCredito, out numero);
                    if (status)
                    {
                        if (lDescuentoRecargo != null)
                        {
                            foreach (var item in lDescuentoRecargo)
                            {
                                item.numero = numero;
                                item.serie_id = eNotaCredito.serie_id;
                                item.cat01_id = eNotaCredito.cat01_id;
                                item.emisor_id = eNotaCredito.emisor_id;
                                status = new daNotaCredito().GuardarDescuentoRecargo(conn, item);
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
                                item.serie_id = eNotaCredito.serie_id;
                                item.cat01_id = eNotaCredito.cat01_id;
                                item.emisor_id = eNotaCredito.emisor_id;
                                status = new daNotaCredito().GuardarImpuestoAdicional(conn, item);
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
                                item.serie_id = eNotaCredito.serie_id;
                                item.cat01_id = eNotaCredito.cat01_id;
                                item.emisor_id = eNotaCredito.emisor_id;
                                status = new daNotaCredito().GuardarPaginacion(conn, item);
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
                                item.serie_id = eNotaCredito.serie_id;
                                item.cat01_id = eNotaCredito.cat01_id;
                                item.emisor_id = eNotaCredito.emisor_id;
                                status = new daNotaCreditoDetalle().Guardar(conn, item);
                                if (status)
                                {
                                    if (lDetalleCI != null)
                                    {
                                        List<beNotaCreditoDetalleCodigoItem> lDetalleCITemp = lDetalleCI.Where(x => x.item == item.item).ToList();
                                        foreach (var itemCI in lDetalleCITemp)
                                        {
                                            itemCI.numero = numero;
                                            itemCI.serie_id = eNotaCredito.serie_id;
                                            itemCI.cat01_id = eNotaCredito.cat01_id;
                                            itemCI.emisor_id = eNotaCredito.emisor_id;
                                            status = new daNotaCreditoDetalle().GuardarCodigoItem(conn, itemCI);
                                        }
                                    }
                                }
                                if (status)
                                {
                                    if (lDetalleIA != null)
                                    {
                                        List<beNotaCreditoDetalleImpuestoAdicional> lDetalleIATemp = lDetalleIA.Where(x => x.item == item.item).ToList();
                                        foreach (var itemIA in lDetalleIATemp)
                                        {
                                            itemIA.numero = numero;
                                            itemIA.serie_id = eNotaCredito.serie_id;
                                            itemIA.cat01_id = eNotaCredito.cat01_id;
                                            itemIA.emisor_id = eNotaCredito.emisor_id;
                                            status = new daNotaCreditoDetalle().GuardarImpuestoAdicional(conn, itemIA);
                                        }
                                    }
                                }
                                if (status)
                                {
                                    if (lDetalleSDR != null)
                                    {
                                        List<beNotaCreditoDetalleSubDescuentoRecargo> lDetalleSDRTemp = lDetalleSDR.Where(x => x.item == item.item).ToList();
                                        foreach (var itemSDR in lDetalleSDRTemp)
                                        {
                                            itemSDR.numero = numero;
                                            itemSDR.serie_id = eNotaCredito.serie_id;
                                            itemSDR.cat01_id = eNotaCredito.cat01_id;
                                            itemSDR.emisor_id = eNotaCredito.emisor_id;
                                            status = new daNotaCreditoDetalle().GuardarSubDescuentoRecargo(conn, itemSDR);
                                        }
                                    }
                                }
                                if (status)
                                {
                                    if (lDetalleSC != null)
                                    {
                                        List<beNotaCreditoDetalleSubCantidad> lDetalleSCTemp = lDetalleSC.Where(x => x.item == item.item).ToList();
                                        foreach (var itemSC in lDetalleSCTemp)
                                        {
                                            itemSC.numero = numero;
                                            itemSC.serie_id = eNotaCredito.serie_id;
                                            itemSC.cat01_id = eNotaCredito.cat01_id;
                                            itemSC.emisor_id = eNotaCredito.emisor_id;
                                            status = new daNotaCreditoDetalle().GuardarSubCantidad(conn, itemSC);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (status)
                    {
                        new daStockDocumentoEmitidos().UpdateStockDocumentoEmitido(conn, eNotaCredito.emisor_id);
                        new brDocumentosEmitidos().ProcesoStockDocumentos(conn, eNotaCredito.cat01_id, eNotaCredito.emisor_id);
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
                                    item.IdEmisor = eNotaCredito.emisor_id;
                                    item.Serie = eNotaCredito.serie_id;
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
                _ = LogAsync("Guardar_NotaCredito", ex, this.GetType().ToString());
            }
            return status;
        }
        public bool Guardar_(beNotaCredito eNotaCredito, List<beNotaCreditoDescuentoRecargo> lDescuentoRecargo,
    List<beNotaCreditoImpuestoAdicional> lImpuestoAdicional, List<beNotaCreditoPaginacion> lPaginacion,
    List<beNotaCreditoDetalle> lDetalle, List<beNotaCreditoDetalleCodigoItem> lDetalleCI,
    List<beNotaCreditoDetalleImpuestoAdicional> lDetalleIA, List<beNotaCreditoDetalleSubDescuentoRecargo> lDetalleSDR,
    List<beNotaCreditoDetalleSubCantidad> lDetalleSC, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            numero = 0;

            try
            {
                using (TransactionScope scope = new TransactionScope(
                    TransactionScopeOption.Required,
                    new TransactionOptions
                    {
                        IsolationLevel = IsolationLevel.ReadCommitted,
                        Timeout = TimeSpan.FromMinutes(5)
                    }))
                {
                    // PRIMERA CONEXIÓN - Base de datos principal
                    using (conn)
                    {
                        conn.Open();

                        // Guardar nota de crédito principal
                        if (!new daNotaCredito().Guardar(conn, eNotaCredito, out numero))
                            return false;

                        // Guardar descuentos y recargos
                        if (lDescuentoRecargo != null)
                        {
                            foreach (var item in lDescuentoRecargo)
                            {
                                item.numero = numero;
                                item.serie_id = eNotaCredito.serie_id;
                                item.cat01_id = eNotaCredito.cat01_id;
                                item.emisor_id = eNotaCredito.emisor_id;

                                if (!new daNotaCredito().GuardarDescuentoRecargo(conn, item))
                                    return false;
                            }
                        }

                        // Guardar impuestos adicionales
                        if (lImpuestoAdicional != null)
                        {
                            foreach (var item in lImpuestoAdicional)
                            {
                                item.numero = numero;
                                item.serie_id = eNotaCredito.serie_id;
                                item.cat01_id = eNotaCredito.cat01_id;
                                item.emisor_id = eNotaCredito.emisor_id;

                                if (!new daNotaCredito().GuardarImpuestoAdicional(conn, item))
                                    return false;
                            }
                        }

                        // Guardar paginación
                        if (lPaginacion != null)
                        {
                            foreach (var item in lPaginacion)
                            {
                                item.numero = numero;
                                item.serie_id = eNotaCredito.serie_id;
                                item.cat01_id = eNotaCredito.cat01_id;
                                item.emisor_id = eNotaCredito.emisor_id;

                                if (!new daNotaCredito().GuardarPaginacion(conn, item))
                                    return false;
                            }
                        }

                        // Guardar detalles
                        if (lDetalle != null)
                        {
                            foreach (var item in lDetalle)
                            {
                                item.numero = numero;
                                item.serie_id = eNotaCredito.serie_id;
                                item.cat01_id = eNotaCredito.cat01_id;
                                item.emisor_id = eNotaCredito.emisor_id;

                                if (!new daNotaCreditoDetalle().Guardar(conn, item))
                                    return false;

                                // Guardar códigos de item del detalle
                                if (lDetalleCI != null)
                                {
                                    var lDetalleCITemp = lDetalleCI.Where(x => x.item == item.item).ToList();
                                    foreach (var itemCI in lDetalleCITemp)
                                    {
                                        itemCI.numero = numero;
                                        itemCI.serie_id = eNotaCredito.serie_id;
                                        itemCI.cat01_id = eNotaCredito.cat01_id;
                                        itemCI.emisor_id = eNotaCredito.emisor_id;

                                        if (!new daNotaCreditoDetalle().GuardarCodigoItem(conn, itemCI))
                                            return false;
                                    }
                                }

                                // Guardar impuestos adicionales del detalle
                                if (lDetalleIA != null)
                                {
                                    var lDetalleIATemp = lDetalleIA.Where(x => x.item == item.item).ToList();
                                    foreach (var itemIA in lDetalleIATemp)
                                    {
                                        itemIA.numero = numero;
                                        itemIA.serie_id = eNotaCredito.serie_id;
                                        itemIA.cat01_id = eNotaCredito.cat01_id;
                                        itemIA.emisor_id = eNotaCredito.emisor_id;

                                        if (!new daNotaCreditoDetalle().GuardarImpuestoAdicional(conn, itemIA))
                                            return false;
                                    }
                                }

                                // Guardar sub descuentos/recargos del detalle
                                if (lDetalleSDR != null)
                                {
                                    var lDetalleSDRTemp = lDetalleSDR.Where(x => x.item == item.item).ToList();
                                    foreach (var itemSDR in lDetalleSDRTemp)
                                    {
                                        itemSDR.numero = numero;
                                        itemSDR.serie_id = eNotaCredito.serie_id;
                                        itemSDR.cat01_id = eNotaCredito.cat01_id;
                                        itemSDR.emisor_id = eNotaCredito.emisor_id;

                                        if (!new daNotaCreditoDetalle().GuardarSubDescuentoRecargo(conn, itemSDR))
                                            return false;
                                    }
                                }

                                // Guardar sub cantidades del detalle
                                if (lDetalleSC != null)
                                {
                                    var lDetalleSCTemp = lDetalleSC.Where(x => x.item == item.item).ToList();
                                    foreach (var itemSC in lDetalleSCTemp)
                                    {
                                        itemSC.numero = numero;
                                        itemSC.serie_id = eNotaCredito.serie_id;
                                        itemSC.cat01_id = eNotaCredito.cat01_id;
                                        itemSC.emisor_id = eNotaCredito.emisor_id;

                                        if (!new daNotaCreditoDetalle().GuardarSubCantidad(conn, itemSC))
                                            return false;
                                    }
                                }
                            }
                        }

                        // Actualizar stock
                        new daStockDocumentoEmitidos().UpdateStockDocumentoEmitido(conn, eNotaCredito.emisor_id);
                        new brDocumentosEmitidos().ProcesoStockDocumentos(conn, eNotaCredito.cat01_id, eNotaCredito.emisor_id);
                    }

                    // SEGUNDA CONEXIÓN - Base de datos de configuración
                    // Esta conexión se enlista en la MISMA transacción distribuida
                    using (connConfig)
                    {
                        connConfig.Open();

                        // Guardar campos adicionales
                        if (lCampoAdicional != null)
                        {
                            foreach (var item in lCampoAdicional)
                            {
                                item.IdEmisor = eNotaCredito.emisor_id;
                                item.Serie = eNotaCredito.serie_id;
                                item.Numero = numero;

                                if (!new daEmisorCampoAdicionalRegistro().Guardar(connConfig, item))
                                    return false;
                            }
                        }
                    }

                    // Si llegamos hasta aquí, TODAS las operaciones fueron exitosas
                    scope.Complete();
                    return true;
                }
            }
            catch (Exception ex)
            {
                numero = 0;
                _ = LogAsync("Guardar_NotaCredito", ex, this.GetType().ToString());
                return false;
            }
        }
    }
}
