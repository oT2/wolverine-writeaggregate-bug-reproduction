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
            Console.WriteLine($"Time: {time} {time.Millisecond}, schedule: {message.Data}");
            return [];
        }
    }
}
