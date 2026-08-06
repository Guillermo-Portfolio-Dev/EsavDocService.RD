using EsavBe;
using EsavDa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;

namespace EsavBr
{
    public class brDocumentoCobranza : brGenerico
    {
        public bool Guardar(beDocumentoCobranza eDocumentoCobranza, List<beDocumentoCobranzaImpuestoAdicional> lImpuestoAdicional, List<beDocumentoCobranzaDetalle> lDetalle,
            List<beDocumentoCobranzaDetalleImpuestoAdicional> lDetalleIA, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            bool status = false;
            numero = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    conn.Open();
                    status = new daDocumentoCobranza().Guardar(conn, eDocumentoCobranza, out numero);
                    if (status)
                    {
                        if (lImpuestoAdicional != null)
                        {
                            foreach (var item in lImpuestoAdicional)
                            {
                                item.numero = numero;
                                item.serie_id = eDocumentoCobranza.serie_id;
                                item.cat01_id = eDocumentoCobranza.cat01_id;
                                item.emisor_id = eDocumentoCobranza.emisor_id;
                                status = new daDocumentoCobranza().GuardarImpuestoAdicional(conn, item);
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
                                item.serie_id = eDocumentoCobranza.serie_id;
                                item.cat01_id = eDocumentoCobranza.cat01_id;
                                item.emisor_id = eDocumentoCobranza.emisor_id;
                                status = new daDocumentoCobranzaDetalle().Guardar(conn, item);
                                if (status)
                                {
                                    if (lDetalleIA != null)
                                    {
                                        List<beDocumentoCobranzaDetalleImpuestoAdicional> lDetalleIATemp = lDetalleIA.Where(x => x.item == item.item).ToList();
                                        foreach (var itemIA in lDetalleIATemp)
                                        {
                                            itemIA.numero = numero;
                                            itemIA.serie_id = eDocumentoCobranza.serie_id;
                                            itemIA.cat01_id = eDocumentoCobranza.cat01_id;
                                            itemIA.emisor_id = eDocumentoCobranza.emisor_id;
                                            status = new daDocumentoCobranzaDetalle().GuardarImpuestoAdicional(conn, itemIA);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (status)
                    {
                        new daStockDocumentoEmitidos().UpdateStockDocumentoEmitido(conn, eDocumentoCobranza.emisor_id);
                        new brDocumentosEmitidos().ProcesoStockDocumentos(conn, eDocumentoCobranza.cat01_id, eDocumentoCobranza.emisor_id);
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
                                    item.IdEmisor = eDocumentoCobranza.emisor_id;
                                    item.Serie = eDocumentoCobranza.serie_id;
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
                _ = LogAsync("GuardarDocumentoCobranza", ex, this.GetType().ToString());
            }
            return status;
        }
    }
}
