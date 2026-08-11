using ECommerce.Enums;

namespace ECommerce.Model.Payment
{
    public class SalaryDetailModel
    {
        public Guid Id { get; set; }
        public Guid WorkerId { get; set; }

        public Guid? EnterpriseId { get; set; }

        public DeveloperType DeveloperType { get; set; }
        public Seniority Seniority { get; set; }
        public Education Education { get; set; }
        public decimal Salary { get; set; }
    }
}
