using JasperFx.Events;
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

        public static IEvent Handle(DeleteCommand command, [WriteAggregate(Required = true, OnMissing = Wolverine.Persistence.OnMissing.ThrowException)] MyClass entity)
        {
            return Event.For(new DeleteEvent(entity.Id));
        }
    }
}
