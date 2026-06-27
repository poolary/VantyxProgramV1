using ECommerce.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Dto
{
    public class ProgramingServiceDto
    {
        public string DeveloperName { get; set; }
        public Senioridade Senioridade { get; set; }
        public string Categoria { get; set; } // Front End, Back End, Cloud, Fullstack, DevOps...
        public string Description { get; set; }
        public List<string> TechStack { get; set; }
        public bool HasAvailability { get; set; }
        public List<string> DevelopmentTools { get; set; }
        public bool HasNegotiablePrice { get; set; }
        public List<string> Languages { get; set; }
        public decimal NotaDoServico { get; set; }
        public decimal PreçoMinimo { get; set; }
        public string Location { get; set; } // localização para no caso de tentativa de contrato presencial
        public int DaysToSupportAfterDelivery { get; set; }//tipo uma garantia da entrega tlgd
    }

    public class ProposalDto
    {
        public long ClientId { get; set; }
        public long Id { get; set; }
        public decimal PreçoFinal { get; set; }
        public long ServiceId { get; set; }
    }
}