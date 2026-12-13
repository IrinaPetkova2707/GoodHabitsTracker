using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace DataLayer.Models
    {
        public class HabitLog
        {
            [Key]
            public int Id { get; set; }

            public DateTime CompletedOn { get; set; }

            [MaxLength(250)]
            public string? Note { get; set; }

            public int HabitId { get; set; }

            [ForeignKey(nameof(HabitId))]
            public Habit Habit { get; set; } = null!;
        }
    }
}
