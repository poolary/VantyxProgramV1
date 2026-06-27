using ECommerce.Model;
using Microsoft.AspNetCore.DataProtection;

namespace ECommerce.Model
{
    public class HostProduct : Product
    {
        public int MaxWebsite { get; private set; }
        public int MaxDatabase { get; private set; }
        public bool HasFreeDomain { get; private set; }
        public string ControlPanel { get; private set; }
        public int LimiteVisitantesPorMes { get; private set; }
        public int StorageGb { get; private set; }
        public bool HasSsl { get; private set; }
        public int MonthlyBandwidthGb { get; private set; }
        public string VersaoDoPhp { get; private set; }
        public HostProduct(string nome, string descricao, int maxWebsite, int maxDatabase, bool hasFreeDomain, string controlPanel, int limiteVisitantesPorMes, int storageGb, bool hasSsl, int montlyBandwidthGb, string phpVersion) : base(nome, descricao, "host")
        {
            MaxDatabase = maxDatabase;
            MaxWebsite = maxWebsite;
            HasFreeDomain = hasFreeDomain;
            ControlPanel = controlPanel;
            LimiteVisitantesPorMes = limiteVisitantesPorMes;
            StorageGb = storageGb;
            HasSsl = hasSsl;
            MonthlyBandwidthGb = montlyBandwidthGb;
            VersaoDoPhp = phpVersion;
        }
    }
}