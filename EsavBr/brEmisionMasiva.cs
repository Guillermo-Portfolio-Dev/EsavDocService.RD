using EsavBe;
using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBr
{
    public class brEmisionMasiva : brGenerico
    {
        public bool Guardar(string emisorId, List<beEmisionMasiva> lEmisionMasiva, string usuarioId)
        {
            bool seGUardo = false;
            
            try
            {
                if (lEmisionMasiva != null)
                {
                    lEmisionMasiva.ForEach(item =>
                    {
                        string id = Guid.NewGuid().ToString();
                        DynamicTableEntity register = new DynamicTableEntity
                        {
                            PartitionKey = emisorId,
                            RowKey = id
                        };
                        register.Properties.Add("User", new EntityProperty(usuarioId));
                        register.Properties.Add("DateR", new EntityProperty(DateTime.Now));
                        register.Properties.Add("Name", new EntityProperty(item.Nombre));
                        var GuardoTabla = InsertarOActualizarTabla(TablaEsavdoc("EmisionMasiva"), register);
                        if (GuardoTabla)
                        {
                            if(SubirBlob($"{emisorId}/EMISION-MASIVA/{id}", item.Nombre, StreamFromByte(item.Data)).IsCompleted) seGUardo = true;
                            var mensaje = $"{emisorId}|{usuarioId}|{id}|{item.Nombre}";
                            AddMessage(QueueEsavdoc("solicitudes-emision-masiva"), mensaje);
                        }
                    });

                }
            }
            catch (Exception ex)
            {

                seGUardo = false;
                _ = LogAsync("Guardar_EmisionMasiva", ex, this.GetType().ToString());
            }
            return seGUardo;
        }
    }
}
