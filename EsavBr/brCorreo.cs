using EsavBe;
using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EsavBr
{
    public class brCorreo : brGenerico
    {
        public bool ActualizarCorreoComprador(string idEmisor, int accion, List<beCorreo> _correo)
        {
            try
            {
                if (_correo == null || _correo.Count == 0)
                    return false;

                string tableName = $"RPCORREOS{idEmisor}";

                foreach (var correo in _correo)
                {
                    string rowKeyBuscado = correo.rncComprador;

                    var condiciones = new List<beFilterConditionTable>
                        {
                            new beFilterConditionTable
                            {
                                Columna = "RowKey",
                                OComparation = QueryComparisons.Equal,
                                Value = rowKeyBuscado
                            }
                        };

                    var resultado = ListarTabla(tableName, condiciones);

                    string partitionKey = "COMPRADOR";
                    string rowKey = correo.rncComprador;

                    switch (accion)
                    {
                        case 1: // Insertar
                            if (resultado != null && resultado.Count > 0)
                                continue;

                            var nuevaEntidad = new DynamicTableEntity(partitionKey, rowKey)
                            {
                                Properties = new Dictionary<string, EntityProperty>
                                    {
                                        { "NombreCliente", new EntityProperty(correo.razonSocialComprador ?? "") },
                                        { "RncCliente", new EntityProperty(correo.rncComprador ?? "") },
                                        { "CorreoCliente", new EntityProperty(correo.correoComprador ?? "") },
                                        { "CorreoCopiasCliente", new EntityProperty(correo.correoCopiaComprador ?? "") },
                                        { "TipoDoc", new EntityProperty(correo.tipoDoc ?? "") },
                                        { "FechaCreacion", new EntityProperty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")) }
                                    }
                            };

                            if (!InsertarOActualizarTabla(TablaEsavdoc(tableName), nuevaEntidad))
                                return false;

                            break;

                        case 2: // Actualizar
                            if (resultado == null || resultado.Count == 0)
                                continue;

                            var entidadExistente = resultado.First();
                            partitionKey = entidadExistente.PartitionKey;
                            rowKey = entidadExistente.RowKey;

                            var entidadActualizada = new DynamicTableEntity(partitionKey, rowKey)
                            {
                                ETag = "*",
                                Properties = new Dictionary<string, EntityProperty>
                                    {
                                        { "CorreoCliente", new EntityProperty(correo.correoComprador ?? "") },
                                        { "CorreoCopiasCliente", new EntityProperty(correo.correoCopiaComprador ?? "") },
                                        { "FechaActualizacion", new EntityProperty(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")) }
                                    }
                            };

                            if (!ActualizarEntidadTabla(tableName, entidadActualizada))
                                return false;

                            break;

                        case 3: // Eliminar
                            if (resultado == null || resultado.Count == 0)
                                continue;

                            entidadExistente = resultado.First();
                            partitionKey = entidadExistente.PartitionKey;
                            rowKey = entidadExistente.RowKey;

                            if (!EliminarRegistroTabla(TablaEsavdoc(tableName), partitionKey, rowKey, entidadExistente.ETag))
                                return false;

                            break;

                        default:
                            return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("ActualizarCorreoComprador", ex);
                return false;
            }
        }


    }
}
