using Marten;
using Wolverine;

namespace BugReproduction
{
    public class ScheduledMessageHandler(ILogger<ScheduledMessageHandler> logger)
    {
        private readonly ILogger<ScheduledMessageHandler> _logger = logger;

        public async Task<OutgoingMessages> HandleAsync(
            ScheduledMessage message,
            IDocumentSession session
        )
        {
            var time = DateTimeOffset.UtcNow;
            var earlyMs = message.DueAt - time;
            if (earlyMs.TotalMilliseconds > 0)
            {
                Console.WriteLine($"THIS ONE WAS {earlyMs.TotalMilliseconds} MS EARLY");
            }
            Console.WriteLine(
                $"Time: {time} {time.Millisecond}, schedule: {message.DueAt} {message.DueAt.Millisecond}"
            );
            return [];
        }
    }
}
