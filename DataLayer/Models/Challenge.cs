using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Common;

namespace DataLayer.Models
{
    public class Challenge
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(DataConstants.Challenge.TitleMaxLength)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(DataConstants.Challenge.DescriptionMaxLength)]
        public string Description { get; set; } = null!;

        public int DurationDays { get; set; }

        public DateTime StartDate { get; set; }

        public bool IsDeleted { get; set; }

        public ICollection<UserChallenge> Participants { get; set; } = new HashSet<UserChallenge>();
    }
}
