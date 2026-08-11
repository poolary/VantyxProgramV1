using ECommerce.Enums;
using ECommerce.Model.Identity;
using ECommerce.Model.Communication;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Model.Developer
{
    public class DeveloperEntityModel
    {
    [Key]
        public Guid UserId { get; set; }
        public UserEntityModel? UserEntity { get; }
        public string Email { get; set; }
        public string DeveloperName { get; set; }
        public string GitHubUrl { get; set; }
        public string? LinkedinUrl { get; set; }
        public Seniority Seniority { get; set; }
        public DeveloperType Category { get; set; }
        public string Description { get; set; }
        public List<TechStackModel> TechStack { get; set; }
        public string Cpf { get; set; }
        public string? Cep { get; set; }
        public string? Cnpj { get; set; }
        public List<string> DevelopmentTools { get; set; }
        public List<LanguageModel> Languages { get; set; }
    }
}

