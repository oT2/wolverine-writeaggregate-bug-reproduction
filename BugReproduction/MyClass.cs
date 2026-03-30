using Wolverine.Persistence;

namespace BugReproduction
{
    public class MyClass
    {
        public Guid Id;
        public string Name = "";
        public bool IsDeleted = false;

        public void Apply(CreateEvent evnt)
        {
            Name = evnt.Name;
        }

        public void Apply(DeleteEvent evnt)
        {
            IsDeleted = true;
        }

    }
    public class CreateEvent(Guid id, string name)
    {
        public Guid Id { get; } = id;
        public string Name { get; } = name;
    }

    public class DeleteEvent(Guid id)
    {
        public Guid Id { get; } = id;
    }
}
