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

        public static void Validate()
        {
            Console.WriteLine("Some validation checks");
        }

        public static (IStartStream, OutgoingMessages) Handle(DeleteCommand _)
        {
            var evnt = new CreateEvent(Guid.NewGuid(), "TEST");
            var stream = MartenOps.StartStream<MyClass>(evnt.Id, evnt);
            var outgoingMessages = new OutgoingMessages();
            var delayTime = DateTimeOffset.UtcNow.AddSeconds(3);
            var delay2 = delayTime.AddSeconds(2);
            outgoingMessages.Schedule(new ScheduledMessage($"Some data", delayTime), delayTime);
            outgoingMessages.Schedule(new ScheduledMessage($"Some data2", delay2), delay2);
            return (stream, outgoingMessages);
        }
    }
}
