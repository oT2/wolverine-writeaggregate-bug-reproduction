using JasperFx.Events;
using Wolverine;
using Wolverine.Marten;

namespace BugReproduction
{
    public class Handler
    {
        public static async Task BeforeAsync()
        {
            Console.WriteLine("Some Before tasks");
        }

        public static void Validate(MyClass entity)
        {
            Console.WriteLine("Some validation checks");
        }

        public static OutgoingMessages Handle(DeleteCommand command)
        {
            var outgoingMessages = new OutgoingMessages();
            var delayTime = DateTimeOffset.UtcNow.AddSeconds(3);
            outgoingMessages.Schedule(
                new ScheduledMessage($"Some data for {delayTime} {delayTime.Millisecond}"),
                delayTime
            );
            return outgoingMessages;
        }
    }
}
