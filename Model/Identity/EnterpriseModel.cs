using ECommerce.Enums;
using System.Reflection.Metadata;
using ECommerce.Model.Payment;

public class EnterpriseModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string EnterpriseName { get; set; }
    public string Introduction { get; set; }
    public string Description { get; set; }
    public List<string> Requirements { get; set; }
    public byte? Rating { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public string? Cep {  get; set; }
    public DeveloperType DeveloperType { get; set; }
    public Seniority SeniorityRequired { get; set; }
    public Education EducationRequired { get; set; } 
    public List<SalaryDetailModel> Salary { get; set; }
}
