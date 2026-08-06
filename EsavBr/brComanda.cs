using EsavBe;
using EsavDa;
using Microsoft.WindowsAzure.Storage.Table;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace EsavBr
{
    public class brComanda : brGenerico
    {
        public bool Guardar(beComanda Comanda, out string ticket)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("es-DO");

            bool status = false;
            var carpeta = $"{Comanda.emisor_id}/COMANDA/{DateTime.Today.Year}/{DateTime.Today.Month}/{DateTime.Today.Day}".ToUpper();
            ticket = Guid.NewGuid().ToString();
            var lPedido = Comanda.lProducto.ToList();
            Comanda.FechaRegistro = DateTime.Now;
            try
            {
                lPedido.ForEach(item =>
                {
                    item.productoId = Guid.NewGuid().ToString();
                });
                if (SubirBlob(carpeta.ToUpper(), $"{Comanda.emisor_id}-{Comanda.numeroMesa}-{ticket}.json", StreamFromString(JsonConvert.SerializeObject(Comanda))).IsCompleted) status = true;
                if (status) _ = EnviarCola($"web-comanda-guardar", $"{Comanda.FechaRegistro.ToString("yyyy-MM-dd")}|{Comanda.emisor_id}|{Comanda.numeroMesa}|{ticket}");               
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("Guardar_Comanda", ex, this.GetType().ToString());
            }          
            return status;
        }
        public bool Actualizar(beComanda Comanda, string ticket)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("es-DO");
            var carpeta = $"{Comanda.emisor_id}/COMANDA/{Comanda.FechaRegistro.Year}/{Comanda.FechaRegistro.Month}/{Comanda.FechaRegistro.Day}".ToUpper();
            bool status = false;
            try
            {
                if (SubirBlob(carpeta.ToUpper(), $"{Comanda.emisor_id}-{Comanda.numeroMesa}-{ticket}.json", StreamFromString(JsonConvert.SerializeObject(Comanda))).IsCompleted) status = true;
                _=EnviarCola($"web-comanda-actualizar", $"{Comanda.FechaRegistro.ToString("yyyy-MM-dd")}|{Comanda.emisor_id}|{Comanda.numeroMesa}|{ticket}");
            }
            catch (Exception ex)
            { 
                status = false;
                _ = LogAsync("Actualizar_Comanda", ex, this.GetType().ToString());
            }
            _ = LogSeguimiento("EnviarColaActualizar");/*LOG_SEGUIMIENTO*/
            return status;
        }
        public bool Eliminar(string fechaRegistro, string ticket, string emisorId)
        {
            bool status = false;
            DynamicTableEntity entidad = null;
            try
            {
                var entidades = ListarTabla($"PEDIDOS{emisorId}", new List<beFilterConditionTable> {
                    new beFilterConditionTable() {Columna="RNC",Value=emisorId,OComparation=QueryComparisons.Equal },
                    new beFilterConditionTable() {Columna="RowKey",Value=ticket,OComparation=QueryComparisons.Equal ,Operator=TableOperators.And}});
                if (entidades != null && entidades.Count() > 0) foreach (DynamicTableEntity _entidad in entidades) entidad = _entidad;
                DynamicTableEntity register = new DynamicTableEntity
                {
                    PartitionKey = fechaRegistro,
                    RowKey = Guid.NewGuid().ToString(),
                };
                register.Properties.Add("Correlativo", new EntityProperty(entidad.Properties["Correlativo"].Int64Value));
                register.Properties.Add("Descripcion", new EntityProperty(entidad.Properties["Descripcion"].StringValue));
                register.Properties.Add("RNC", new EntityProperty(entidad.Properties["RNC"].StringValue));
                register.Properties.Add("Usuario", new EntityProperty(entidad.Properties["RNC"].StringValue));
                register.Properties.Add("TicketComanda", new EntityProperty(entidad.Properties["Ticket"].StringValue));
                var GuardoTabla = InsertarOActualizarTabla(TablaEsavdoc($"PEDIDOSELIMINADOS"), register);
                if(GuardoTabla) status = EliminarRegistroTabla(TablaEsavdoc($"PEDIDOS{emisorId}"), fechaRegistro, ticket, "*");
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("Eliminar_Comanda", ex, this.GetType().ToString());
            }
            return status;
        }
        public bool DividirCuenta(beComanda Comanda, out string _ticket)
        {
            bool status = false;
            _ticket = String.Empty;
            try
            {
                Comanda.esDividirCuenta = true;
                status = Guardar(Comanda, out _ticket);
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("Dividir_Comanda", ex, this.GetType().ToString());
            }
            _ = LogSeguimiento("DividirCuenta");/*LOG_SEGUIMIENTO*/
            return status;
        }
    }
}
