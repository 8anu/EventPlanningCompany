
using System.ComponentModel.DataAnnotations;

namespace EventPlanningCompany.Models
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }

        [Required]
        [StringLength(25)]
        public string Name { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(100)]
        public string Location { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; }

        [Required]
        public decimal Budget { get; set; }
    }
}
