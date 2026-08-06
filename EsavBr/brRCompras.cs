using EsavBe;
using EsavDa;
using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace EsavBr
{
    public class brRCompras : brGenerico
    {
        public async Task<bool> ExisteComprobante(string RncCliente, string RncProveedor, string Serie, string Numero)
        {
            bool status = false;

            try
            {
                using (var connection = CrearConexion())
                {
                    await connection.OpenAsync();
                    status = await new daRCompras().ExisteDuplicado(connection, RncCliente, RncProveedor, Serie, Numero);
                }

                return status;
            }
            catch (Exception ex)
            {
                await LogAsync("ExisteComprobante", ex);
                return status;
            }
        }
        public async Task<beRespuesta> Save(beRCompras eComprobante, List<beRComprasDetalle> lDetalle)
        {
            var status = new beRespuesta
            {
                Estado = false,
                Mensaje = ""
            };

            try
            {
                using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                using (var connection = CrearConexion())
                {
                    await connection.OpenAsync();

                    // Validar duplicado
                    bool duplicado = await new daRCompras().ExisteDuplicado(
                        connection,
                        eComprobante.rncComprador,
                        eComprobante.rncProveedor,
                        eComprobante.serie,
                        eComprobante.numero.ToString()
                    );

                    if (duplicado)
                    {
                        return new beRespuesta
                        {
                            Estado = false,
                            Mensaje = "El documento ya existe"
                        };
                    }

                    // Guardar cabecera
                    status.Estado = await new daRCompras().Guardar(connection, eComprobante);

                    if (!status.Estado)
                    {
                        status.Mensaje = "No se pudo guardar la cabecera de la compra";
                        return status;
                    }

                    // Guardar detalle
                    if (lDetalle != null)
                    {
                        foreach (var item in lDetalle)
                        {
                            item.numero = eComprobante.numero;
                            item.serie_id = eComprobante.serie;
                            item.emisor_id = eComprobante.rncProveedor;
                            item.cat01_id = eComprobante.cat01_id;

                            bool guardadoDetalle = await new daRComprasDetalle().Save(connection, item);

                            if (!guardadoDetalle)
                            {
                                status.Estado = false;
                                status.Mensaje = "Error al guardar el detalle de la compra";
                                return status;
                            }
                        }
                    }

                    scope.Complete();

                    status.Estado = true;
                    status.Mensaje = "Compra guardada correctamente";
                }
            }
            catch (Exception ex)
            {
                status.Estado = false;
                status.Mensaje = "Error interno al guardar la compra";

                await LogAsync("Save - brRCompras", ex, this.GetType().ToString());
            }

            return status;
        }


        public async Task<bool> ExisteCliente(string idcliente)
        {
            bool status = false;
            try
            {
                status = await new daEmisor().ConsultarClienteExistente(connConfig, idcliente);
                return status;
            }
            catch (Exception ex)
            {
                await LogAsync("ExisteCliente", ex);
                return status;
            }
        }
        public async Task<bool> ExisteProveedorAsync(string rncComprador, string rncProveedor)
        {
            var table = TablaEsavdoc($"PROVEEDORES{rncComprador}");

            string filterPartition = TableQuery.GenerateFilterCondition(
                "PartitionKey",
                QueryComparisons.Equal,
                "PROVEEDORES"
            );
            string filterRow = TableQuery.GenerateFilterCondition(
                "RowKey",
                QueryComparisons.Equal,
                rncProveedor
            );

            string filter = TableQuery.CombineFilters(
                filterPartition,
                TableOperators.And,
                filterRow
            );

            var query = new TableQuery<DynamicTableEntity>().Where(filter);

            var result = await table.ExecuteQuerySegmentedAsync(query, null);

            return result.Results.Any();
        }
    }
}
