using System.Runtime.Serialization;

namespace EsavBe
{
    [DataContract]
    public sealed class beCierreTurnoCaja
    {
        public beCierreTurnoCaja(
            decimal montoInicioDOP, decimal montoInicioUSD,
            decimal montoFinDOP, decimal montoFinUSD,
            string mensajeBalance, decimal montoInicioEUR,
            decimal montoFinEUR,
            MetodoPago dolaresInicial, MetodoPago pesosInicial,MetodoPago eurosInicial,
            MetodoPago dolaresActualizado, MetodoPago pesosActualizado,MetodoPago eurosActualizado)
        {
            MontoInicioDOP = montoInicioDOP;
            MontoInicioUSD = montoInicioUSD;
            MontoFinDOP = montoFinDOP;
            MontoFinUSD = montoFinUSD;
            MensajeBalance = mensajeBalance;
            MontoInicioEUR = montoInicioEUR;
            MontoFinEUR = montoFinEUR;
            DolaresInicial = dolaresInicial;
            PesosInicial = pesosInicial;
            EurosInicial = eurosInicial;
            DolaresActualizado = dolaresActualizado;
            PesosActualizado = pesosActualizado;
            EurosActualizado = eurosActualizado;
        }

        [DataMember]
        public decimal MontoInicioDOP { get; private set; }
        [DataMember]
        public decimal MontoInicioUSD { get; private set; }
        [DataMember]
        public decimal MontoInicioEUR { get; private set; }
        [DataMember]
        public decimal MontoFinDOP { get; private set; }
        [DataMember]
        public decimal MontoFinUSD { get; private set; }
        [DataMember]
        public decimal MontoFinEUR { get; private set; }
        [DataMember]
        public string MensajeBalance { get; set; }
        [DataMember]
        public MetodoPago DolaresInicial { get; private set; }
        [DataMember]
        public MetodoPago DolaresActualizado { get; private set; }
        [DataMember]
        public MetodoPago PesosInicial { get; private set; }
        [DataMember]
        public MetodoPago PesosActualizado { get; private set; }
        [DataMember]
        public MetodoPago EurosInicial { get; private set; }
        [DataMember]
        public MetodoPago EurosActualizado { get; private set; }

        public decimal CalcularBalanceDOP() => MontoFinDOP - MontoInicioDOP;
        public decimal CalcularBalanceUSD() => MontoFinUSD - MontoInicioUSD;
        public decimal CalcularBalanceEUR() => MontoFinEUR - MontoInicioEUR;
    }
}
