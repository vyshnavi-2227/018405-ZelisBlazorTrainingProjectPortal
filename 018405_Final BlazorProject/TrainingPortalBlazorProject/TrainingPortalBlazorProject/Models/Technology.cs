using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainingPortalBlazorProject.Models
{
    public class Technology
    {
        public int TechnologyId { get; set; }
        public string TechName { get; set; }
        public string TechLevel { get; set; }

        public int Duration { get; set; }




    }
}
