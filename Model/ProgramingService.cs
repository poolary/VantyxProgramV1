using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Model
{
    public enum Senioridade
    {
        Junior,
        Pleno,
        Senior,
        Especialista
    }

    public class ProgramingService : Product
    {
        public ProgramingService(
     string nome,
     string sobrenome,
     string developerName,
     decimal precoMinimo,
     bool hasNegotiablePrice,
     string description,
     string categoria,
     List<string> techStack,
     List<string> developmentTools,
     Senioridade senioridade,
     bool hasAvailability,
     List<string> languages,
     string location,
     int daysToSupportAfterDelivery)
     : base(nome, sobrenome, "programingService")
        {
            DeveloperName = developerName;
            PreçoMinimo = precoMinimo;
            HasNegotiablePrice = hasNegotiablePrice;
            Description = description;
            Categoria = categoria;
            TechStack = techStack ?? new();
            DevelopmentTools = developmentTools ?? new();
            Senioridade = senioridade;
            HasAvailability = hasAvailability;
            Languages = languages ?? new();
            Location = location;
            DaysToSupportAfterDelivery = daysToSupportAfterDelivery;

            DeveloperRating = 0;
            NotaDoServico = 0;
        }
        public string DeveloperName { get; set; }
        public Senioridade Senioridade { get; set; }
        public string Categoria { get; set; } // Front End, Back End, Cloud, Fullstack, DevOps...
        public string Description { get; set; }
        public List<string> TechStack { get; set; }
        public bool HasAvailability { get; set; }
        public decimal DeveloperRating { get; set; }
        public List<string> DevelopmentTools { get; set; }
        public bool HasNegotiablePrice { get; set; }
        public List<string> Languages { get; set; }
        public decimal NotaDoServico { get; set; }
        public decimal PreçoMinimo { get; set; }
        public string Location { get; set; } // localização para no caso de tentativa de contrato presencial
        public int DaysToSupportAfterDelivery { get; set; }//tipo uma garantia da entrega tlgd
    }
    public class Proposal
    {
        public Proposal() { }
        public UserEntity Client { get; init; }
        public long ClientId { get; init; }
        public long Id { get; init; }
        public decimal PreçoFinal { get; set; }
        public ProgramingService service { get; init; }
        public long ServiceId { get; init; }
    }
}
