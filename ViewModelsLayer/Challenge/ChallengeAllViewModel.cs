using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModelsLayer.Challenge
{
    public class ChallengeAllViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int DurationDays { get; set; }

        public int ParticipantsCount { get; set; }

        public bool IsJoined { get; set; }

        public int CompletedDays { get; set; }
    }
}
