using System;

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

        public DateTime? JoinedOn { get; set; }

        public DateTime? EndDate { get; set; }

        public int CompletedDays { get; set; }
    }
}
