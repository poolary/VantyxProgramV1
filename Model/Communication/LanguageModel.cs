using ECommerce.Enums;

namespace ECommerce.Model.Communication
{
    public class LanguageModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public LanguagesLevel Level { get; set; }
    }
}
