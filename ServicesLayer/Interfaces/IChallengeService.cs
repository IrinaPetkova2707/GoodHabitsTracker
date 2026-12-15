using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModelsLayer.Challenge;

namespace ServicesLayer.Interfaces
{
    public interface IChallengeService
    {
        Task<IEnumerable<ChallengeAllViewModel>> GetAllAsync(string userId);

        Task<bool> JoinAsync(int challengeId, string userId);

        Task<bool> LeaveAsync(int challengeId, string userId);

        Task<bool> CompleteAsync(int challengeId, string userId);
    }
}
