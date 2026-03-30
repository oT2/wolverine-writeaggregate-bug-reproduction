using Wolverine;
using Wolverine.Http;

namespace BugReproduction
{
    public class Endpoint
    {
        [EmptyResponse]
        [WolverinePost("test")]
        public static async Task DeleteAsync(string input, IMessageBus bus)
        {
            Console.WriteLine("Dummy input: " + input);
            var cmd = new DeleteCommand(Guid.NewGuid());
            await bus.InvokeAsync(cmd);
        }
    }
}
