namespace BugReproduction
{
    public class MyClass
    {
        public Guid Id;

    }

    public class DeleteEvent(Guid id)
    {
        public Guid Id { get; } = id;
    }
}
