using DataLayer;
using DataLayer.Models;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using ServicesLayer.Services;

namespace GoodHabitsTracker.Tests
{
    [TestFixture]
    public class ChallengeServiceTests
    {
        private ApplicationDbContext context = null!;
        private ChallengeService challengeService = null!;
        private const string UserId = "user-1";
        private const string OtherUserId = "user-2";

        [SetUp]
        public async Task Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            context = new ApplicationDbContext(options);

            await context.Challenges.AddRangeAsync(
                new Challenge
                {
                    Id = 1,
                    Title = "30 Days Reading",
                    Description = "Read 20 pages daily",
                    DurationDays = 30
                },
                new Challenge
                {
                    Id = 2,
                    Title = "7 Days Walk",
                    Description = "Walk 30 minutes daily",
                    DurationDays = 7
                }
            );
            await context.SaveChangesAsync();

            challengeService = new ChallengeService(context);
        }

        [TearDown]
        public void TearDown()
        {
            context.Dispose();
        }

        [Test]
        public async Task GetAllAsync_ShouldOrderByDurationThenTitle_AndCalculateProgress()
        {
            await context.UsersChallenges.AddRangeAsync(
                new UserChallenge
                {
                    ChallengeId = 2,
                    UserId = UserId,
                    JoinedOn = DateTime.UtcNow.AddDays(-2),
                    IsCompleted = false
                },
                new UserChallenge
                {
                    ChallengeId = 2,
                    UserId = OtherUserId,
                    JoinedOn = DateTime.UtcNow,
                    IsCompleted = false
                },
                new UserChallenge
                {
                    ChallengeId = 1,
                    UserId = UserId,
                    JoinedOn = DateTime.UtcNow,
                    IsCompleted = true
                }
            );
            await context.SaveChangesAsync();

            var result = (await challengeService.GetAllAsync(UserId)).ToList();

            Assert.That(result.Count, Is.EqualTo(2));

            Assert.That(result[0].Id, Is.EqualTo(2));
            Assert.That(result[0].ParticipantsCount, Is.EqualTo(2));
            Assert.That(result[0].IsJoined, Is.True);
            Assert.That(result[0].CompletedDays, Is.EqualTo(3));

            Assert.That(result[1].Id, Is.EqualTo(1));
            Assert.That(result[1].ParticipantsCount, Is.EqualTo(1));
            Assert.That(result[1].IsJoined, Is.True);
            Assert.That(result[1].CompletedDays, Is.EqualTo(30));
        }

        [Test]
        public async Task JoinAsync_ShouldAddUserChallenge_WhenValid()
        {
            bool result = await challengeService.JoinAsync(1, UserId);

            Assert.That(result, Is.True);
            var entry = await context.UsersChallenges.FirstOrDefaultAsync(uc => uc.ChallengeId == 1 && uc.UserId == UserId);
            Assert.That(entry, Is.Not.Null);
            Assert.That(entry!.IsCompleted, Is.False);
        }

        [Test]
        public async Task JoinAsync_ShouldReturnFalse_WhenChallengeDoesNotExist()
        {
            bool result = await challengeService.JoinAsync(999, UserId);

            Assert.That(result, Is.False);
            Assert.That(await context.UsersChallenges.CountAsync(), Is.EqualTo(0));
        }

        [Test]
        public async Task JoinAsync_ShouldReturnFalse_WhenAlreadyJoined()
        {
            await challengeService.JoinAsync(1, UserId);

            bool secondAttempt = await challengeService.JoinAsync(1, UserId);

            Assert.That(secondAttempt, Is.False);
            Assert.That(await context.UsersChallenges.CountAsync(), Is.EqualTo(1));
        }

        [Test]
        public async Task LeaveAsync_ShouldRemoveUserChallenge_WhenJoined()
        {
            await challengeService.JoinAsync(1, UserId);

            bool result = await challengeService.LeaveAsync(1, UserId);

            Assert.That(result, Is.True);
            Assert.That(await context.UsersChallenges.CountAsync(), Is.EqualTo(0));
        }

        [Test]
        public async Task LeaveAsync_ShouldReturnFalse_WhenNotJoined()
        {
            bool result = await challengeService.LeaveAsync(1, UserId);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task CompleteAsync_ShouldMarkChallengeAsCompleted_WhenDurationElapsed()
        {
            await context.UsersChallenges.AddAsync(new UserChallenge
            {
                ChallengeId = 2, // 7-day challenge
                UserId = UserId,
                JoinedOn = DateTime.UtcNow.AddDays(-7),
                IsCompleted = false
            });
            await context.SaveChangesAsync();

            bool result = await challengeService.CompleteAsync(2, UserId);

            Assert.That(result, Is.True);
            var entry = await context.UsersChallenges.FirstAsync(uc => uc.ChallengeId == 2 && uc.UserId == UserId);
            Assert.That(entry.IsCompleted, Is.True);
        }

        [Test]
        public async Task CompleteAsync_ShouldReturnFalse_WhenDurationNotElapsed()
        {
            await challengeService.JoinAsync(2, UserId);

            bool result = await challengeService.CompleteAsync(2, UserId);

            Assert.That(result, Is.False);
        }
    }
}