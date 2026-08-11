using ECommerce.Dto.Summary;
using ECommerce.Enums;
using ECommerce.Model.Payment;

namespace ECommerce.Dto.Request
{
    public class EnterpriseRequestDto
    {
        public string EnterpriseName { get; set; }
        public Guid OwnerId { get; set; }
        public Guid WorkersId { get; set; }
        public UserSummaryDto Workers { get; init; }
        public string Introduction { get; set; }
        public string Description { get; set; }
        public List<string> Requirements { get; set; }
        public DeveloperType DeveloperTypeWanted { get; set; }
        public Seniority SeniorityRequired { get; set; }
        public Education EducationRequired { get; set; }
        public List<SalaryDetailModel> Salary { get; set; }
        public Guid WorkerId { get; set; }
        public Guid EnterpriseId { get; set; }
        public EnterpriseModel enterprise { get; set; }
    }
}
