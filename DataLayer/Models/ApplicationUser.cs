using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DataLayer.Common.DataConstants;

namespace DataLayer.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [MaxLength(User.FirstNameMaxLength)]
        public string FirstName { get; set; } = null!;

        [Required]
        [MaxLength(User.LastNameMaxLength)]
        public string LastName { get; set; } = null!;

        public ICollection<Habit> Habits { get; set; } = new HashSet<Habit>();
        public ICollection<UserChallenge> UserChallenges { get; set; } = new HashSet<UserChallenge>();
    }
}
