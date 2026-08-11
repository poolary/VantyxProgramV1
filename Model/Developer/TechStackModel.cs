using ECommerce.Enums;

namespace ECommerce.Model.Developer
{
    public class TechStackModel
    {
        public Guid Id { get; set; }
        public string TechnologyStack {  get; set; }
        public SkillLevel SkillLevel { get; set; }
        public DateTimeOffset FirstTimeUsing { get; set; } // quanto tempo usa
        public bool HasProjects { get; set; }
        public int ProjectCount { get; set; }
        public string? UrlProject { get; set; } // link do projeto ou imagem
    }
}
