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
    public class brConduce: brGenerico
    {
        public bool Guardar(beConduce eConduce, List<beConduceDescuentoRecargo> lDescuentoRecargo, List<beConduceImpuestoAdicional> lImpuestoAdicional, List<beConduceDetalle> lDetalle,
            List<beConduceDetalleCodigoItem> lDetalleCI, List<beConduceDetalleImpuestoAdicional> lDetalleIA, List<beConduceDetalleSubCantidad> lbDetalleSC, List<beConduceDetalleSubDescuentoRecargo>
            lDetalleSDR, List<ConduceConductor> lConduceConductor, List<ConduceVehiculo> lConduceVehiculo,
            List<ConduceDocumentoRelacionado> lConduceDocumentoRelacionado, List<beEmisorCampoAdicionalRegistro> lCampoAdicional, out int numero)
        {
            bool status = false;
            numero = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    conn.Open();
                    status = new daConduce().Guardar(conn, eConduce, out numero);
                    if (status)
                    {
                        if (lDescuentoRecargo != null)
                        {
                            foreach (var item in lDescuentoRecargo)
                            {
                                item.numero = numero;
                                item.serie_id = eConduce.serie_id;
                                item.cat01_id = eConduce.cat01_id;
                                item.emisor_id = eConduce.emisor_id;
                                status = new daConduce().SaveDescuentoRecargo(conn, item);
                            }
                        }
                    }
                    if (status)
                    {
                        if (lConduceDocumentoRelacionado != null && lConduceDocumentoRelacionado.Count > 0)
                        {
                            foreach (ConduceDocumentoRelacionado item in lConduceDocumentoRelacionado)
                            {
                                item.serie = eConduce.serie_id;
                                item.numero = numero;
                                item.rucEmisor = eConduce.emisor_id;
                                status = new daConduceDocumentoRelacionado().Guardar(conn, item);
                                if (!status) scope.Dispose();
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
                                item.serie_id = eConduce.serie_id;
                                item.cat01_id = eConduce.cat01_id;
                                item.emisor_id = eConduce.emisor_id;
                                status = new daConduce().GuardarImpuestoAdicional(conn, item);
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
                                item.serie_id = eConduce.serie_id;
                                item.cat01_id = eConduce.cat01_id;
                                item.emisor_id = eConduce.emisor_id;
                                status = new daConduceDetalle().Guardar(conn, item);
                                if (status)
                                {
                                    if (lDetalleCI != null)
                                    {
                                        List<beConduceDetalleCodigoItem> lDetalleCITemp = lDetalleCI.Where(x => x.item == item.item).ToList();
                                        foreach (var itemCI in lDetalleCITemp)
                                        {
                                            itemCI.numero = numero;
                                            itemCI.serie_id = eConduce.serie_id;
                                            itemCI.cat01_id = eConduce.cat01_id;
                                            itemCI.emisor_id = eConduce.emisor_id;
                                            status = new daConduceDetalle().SaveCodigoItem(conn, itemCI);
                                        }
                                    }
                                }
                                if (status)
                                {
                                    if (lDetalleIA != null)
                                    {
                                        List<beConduceDetalleImpuestoAdicional> lDetalleIATemp = lDetalleIA.Where(x => x.item == item.item).ToList();
                                        foreach (var itemIA in lDetalleIATemp)
                                        {
                                            itemIA.numero = numero;
                                            itemIA.serie_id = eConduce.serie_id;
                                            itemIA.cat01_id = eConduce.cat01_id;
                                            itemIA.emisor_id = eConduce.emisor_id;
                                            status = new daConduceDetalle().GuardarImpuestoAdicional(conn, itemIA);
                                        }
                                    }
                                }
                                if (status)
                                {
                                    if (lbDetalleSC != null)
                                    {
                                        List<beConduceDetalleSubCantidad> lDetalleSCTemp = lbDetalleSC.Where(x => x.item == item.item).ToList();
                                        foreach (var itemSC in lDetalleSCTemp)
                                        {
                                            itemSC.numero = numero;
                                            itemSC.serie_id = eConduce.serie_id;
                                            itemSC.cat01_id = eConduce.cat01_id;
                                            itemSC.emisor_id = eConduce.emisor_id;
                                            status = new daConduceDetalle().SaveSubCantidad(conn, itemSC);
                                        }
                                    }
                                }
                                if (status)
                                {
                                    if (lDetalleSDR != null)
                                    {
                                        List<beConduceDetalleSubDescuentoRecargo> lDetalleSDRTemp = lDetalleSDR.Where(x => x.item == item.item).ToList();
                                        foreach (var itemSDR in lDetalleSDRTemp)
                                        {
                                            itemSDR.numero = numero;
                                            itemSDR.serie_id = eConduce.serie_id;
                                            itemSDR.cat01_id = eConduce.cat01_id;
                                            itemSDR.emisor_id = eConduce.emisor_id;
                                            status = new daConduceDetalle().SaveSubDescuentoRecargo(conn, itemSDR);
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (status)
                    {
                        if (lConduceConductor!=null && lConduceConductor.Count>0)
                        {
                            foreach (ConduceConductor item in lConduceConductor)
                            {
                                item.numero = numero;
                                item.serie = eConduce.serie_id;
                                item.rucEmisor = eConduce.emisor_id;
                                status = new daConduceConductor().Guardar(conn, item);
                                if (!status) scope.Dispose();
                            }
                        }
                    }
                    if (status)
                    {
                        if (lConduceVehiculo != null && lConduceVehiculo.Count > 0)
                        {
                            foreach (ConduceVehiculo item in lConduceVehiculo)
                            {
                                item.numero = numero;
                                item.serie = eConduce.serie_id;
                                item.rucEmisor = eConduce.emisor_id;
                                status = new daConduceVehiculo().Guardar(conn, item);
                                if (!status) scope.Dispose();
                            }
                        }
                    }
                    if (status)
                    {
                        new daStockDocumentoEmitidos().UpdateStockDocumentoEmitido(conn, eConduce.emisor_id);
                        new brDocumentosEmitidos().ProcesoStockDocumentos(conn, eConduce.cat01_id, eConduce.emisor_id);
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
                                    item.IdEmisor = eConduce.emisor_id;
                                    item.Serie = eConduce.serie_id;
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
                _ = LogAsync("GuardarConduce", ex, this.GetType().ToString());
            }
            return status;
        }
    }
}
