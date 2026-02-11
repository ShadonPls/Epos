namespace Epos.Models
{
    public class Role
    {
        private Role() { }

        public int Id { get; private set; }
        public string Name { get; private set; } = null!;

        private readonly List<User> users = new();
        public IReadOnlyCollection<User> Users => users.AsReadOnly();

        public Role(string name)
        {
            Name = name;
        }
    }

}
