using ECommerce.Enums;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Model.Product.Product;
public class CloudProduct : ProductModel
{
    public CloudProduct(
        string name,
        string description,
        string cpuCores,
        int ramGb,
        int networkMbps,
        int maxInstances,
        bool hasGpu,
        int storageGb,
        decimal monthlyPrice,
        decimal yearlyPrice,
        string barCode,
        Regions region)
        : base(name, description, "Cloud")
    {
        CpuCores = cpuCores;
        RamGb = ramGb;
        NetworkMbps = networkMbps;
        MaxInstances = maxInstances;
        HasGpu = hasGpu;
        StorageGb = storageGb;
        MonthlyPrice = monthlyPrice;
        YearlyPrice = yearlyPrice;
        BarCode = barCode;
        Region = region;
    }
    [Key]
    public Guid CloudId { get; set; }

    public string CpuCores { get; private set; }
    public int RamGb { get; private set; }
    public int NetworkMbps { get; private set; }
    public int MaxInstances { get; private set; }
    public bool HasGpu { get; private set; }
    public int StorageGb { get; private set; }
    public decimal MonthlyPrice { get; private set; }
    public decimal YearlyPrice { get; private set; }
    public string BarCode { get; private set; }
    public Regions Region { get; private set; }

    public decimal DiscountedMonthlyPrice { get; private set; }
    public decimal DiscountedYearlyPrice { get; private set; }

    public DateTime BackupDate { get; private set; }
}