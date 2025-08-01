using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Models
{
    public class Skill
    {
        public int SkillID { get; set; }

        //[Required, StringLength(50)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Category { get; set; } // e.g. Frontend, Backend, Soft Skill

        [Range(1, 5)]
        public int ProficiencyLevel { get; set; } // Scale of 1–5

        public int DisplayOrder { get; set; } // Helps order them visually
    }
}
