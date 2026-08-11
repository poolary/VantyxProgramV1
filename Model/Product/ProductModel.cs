using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Model.Product;

public class ProductModel
{
    public Guid Id { get; init; } // Product Identifier

    public string Name { get; private set; }

    public string Description { get; private set; }

    public bool IsActive { get; set; }

    public string ProductType { get; private set; } // Cloud, Hosting, Programming

    public ProductModel(string name, string description, string productType)
    {
        Name = name;
        Description = description;
        ProductType = productType;
        IsActive = false;
    }
}