using DataLayer.Models;
using DataLayer;
using ServicesLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModelsLayer.Challenge;
using Microsoft.EntityFrameworkCore;

namespace ServicesLayer.Services
{
    public class ChallengeService : IChallengeService
    {
        private readonly ApplicationDbContext context;

        public ChallengeService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<ChallengeAllViewModel>> GetAllAsync(string userId)
        {
            var rawChallenges = await context.Challenges
                .AsNoTracking()
                .OrderBy(c => c.DurationDays)
                .ThenBy(c => c.Title)
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.Description,
                    c.DurationDays,
                    ParticipantsCount = context.UsersChallenges.Count(uc => uc.ChallengeId == c.Id),
                    UserEntry = context.UsersChallenges
                        .Where(uc => uc.ChallengeId == c.Id && uc.UserId == userId)
                        .Select(uc => new { uc.JoinedOn, uc.IsCompleted })
                        .FirstOrDefault()
                })
                .ToListAsync();

            var today = DateTime.UtcNow.Date;

            return rawChallenges.Select(c =>
            {
                int completedDays = 0;

                if (c.UserEntry != null)
                {
                    if (c.UserEntry.IsCompleted)
                    {
                        completedDays = c.DurationDays;
                    }
                    else
                    {
                        int daysSinceJoined = (today - c.UserEntry.JoinedOn.Date).Days + 1;
                        completedDays = Math.Clamp(daysSinceJoined, 1, c.DurationDays);
                    }
                }

                return new ChallengeAllViewModel
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    DurationDays = c.DurationDays,
                    ParticipantsCount = c.ParticipantsCount,
                    IsJoined = c.UserEntry != null,
                    CompletedDays = completedDays
                };
            });
        }
        public async Task<bool> JoinAsync(int challengeId, string userId)
        {
            bool challengeExists = await context.Challenges
                .AnyAsync(c => c.Id == challengeId);

            if (!challengeExists)
            {
                return false;
            }

            bool alreadyJoined = await context.UsersChallenges
                .AnyAsync(uc => uc.ChallengeId == challengeId && uc.UserId == userId);

            if (alreadyJoined)
            {
                return false;
            }

            var userChallenge = new UserChallenge
            {
                ChallengeId = challengeId,
                UserId = userId,
                JoinedOn = DateTime.UtcNow,
                IsCompleted = false
            };

            await context.UsersChallenges.AddAsync(userChallenge);
            await context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> LeaveAsync(int challengeId, string userId)
        {
            var userChallenge = await context.UsersChallenges
                .FirstOrDefaultAsync(uc => uc.ChallengeId == challengeId && uc.UserId == userId);

            if (userChallenge == null)
            {
                return false;
            }

            context.UsersChallenges.Remove(userChallenge);
            await context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CompleteAsync(int challengeId, string userId)
        {
            var userChallenge = await context.UsersChallenges
            .Include(uc => uc.Challenge)
            .FirstOrDefaultAsync(uc => uc.ChallengeId == challengeId && uc.UserId == userId);

            if (userChallenge == null || userChallenge.IsCompleted)
            {
                return false;
            }

            int daysSinceJoined = (DateTime.UtcNow.Date - userChallenge.JoinedOn.Date).Days + 1;
            if (daysSinceJoined < userChallenge.Challenge.DurationDays)
            {
                return false;
            }

            userChallenge.IsCompleted = true;
            await context.SaveChangesAsync();

            return true;
        }
    }
}
