using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ECommerce.Enums;
using ECommerce.Model.Identity;
using ECommerce.Model.Product;

namespace ECommerce.Model.Developer;
public class DeveloperOfferingModel : ProductModel
{
    public DeveloperOfferingModel( )
        : base("ProgrammingService", "A programming service", "programmingService") {}

    [Key]
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public UserEntityModel UserEntity { get; }
    public DeveloperType Category { get; set; }
    public string Description { get; set; }
    public bool? HasAvailability { get; set; }
    public bool? HasNegotiablePrice { get; set; }
    public decimal? MinimumAmount { get; set; }
}
