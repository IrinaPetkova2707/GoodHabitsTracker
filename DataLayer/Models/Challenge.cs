using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Models
{
    public class Challenge
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = null!;

        public int DurationDays { get; set; }

        public DateTime StartDate { get; set; }

        public bool IsDeleted { get; set; }

        public ICollection<UserChallenge> Participants { get; set; } = new HashSet<UserChallenge>();
    }
}
