using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Common;

namespace DataLayer.Models
{
    public class Habit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(DataConstants.Habit.TitleMaxLength)]
        public string Title { get; set; } = null!;

        [MaxLength(DataConstants.Habit.DescriptionMaxLength)]
        public string? Description { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; } = null!;

        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; } = null!;

        public ICollection<HabitLog> Logs { get; set; } = new HashSet<HabitLog>();
    }
}
