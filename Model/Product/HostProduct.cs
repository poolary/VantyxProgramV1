using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Model.Product.Product;

public class HostProduct : ProductModel
{
    [Key]
    public Guid HostId {  get; set; }
    public int MaxWebsite { get; private set; }
    public int MaxDatabase { get; private set; }
    public bool HasFreeDomain { get; private set; }
    public string ControlPanel { get; private set; }
    public int LimiteVisitantesPorMes { get; private set; }
    public int StorageGb { get; private set; }
    public bool HasSsl { get; private set; }
    public int MonthlyBandwidthGb { get; private set; }
    public string PhpVersion { get; private set; }
    public decimal MonthlyPrice { get; private set; }
    public decimal YearlyPrice { get; private set; }

    public HostProduct(string nome, string descricao, int maxWebsite, int maxDatabase, bool hasFreeDomain, string controlPanel, 
        int limiteVisitantesPorMes, int storageGb, bool hasSsl, int montlyBandwidthGb, 
        string phpVersion, decimal monthlyPrice, decimal yearlyPrice) : base(nome, descricao, "host")
    {
        MaxDatabase = maxDatabase;
        MaxWebsite = maxWebsite;
        HasFreeDomain = hasFreeDomain;
        ControlPanel = controlPanel;
        LimiteVisitantesPorMes = limiteVisitantesPorMes;
        StorageGb = storageGb;
        HasSsl = hasSsl;
        MonthlyBandwidthGb = montlyBandwidthGb;
        PhpVersion = phpVersion;
        MonthlyPrice = monthlyPrice;
        YearlyPrice = yearlyPrice;
    }
}
