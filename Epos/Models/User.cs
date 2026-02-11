namespace Epos.Models
{
    public class User
    {
        private User() { }

        public int Id { get; private set; }
        public string Login { get; private set; } = null!;
        public string PasswordHash { get; private set; } = null!;
        public int RoleId { get; private set; }
        public Role Role { get; private set; } = null!;

        public Teacher? Teacher { get; private set; }
        public Student? Student { get; private set; }

        public User(string login, string passwordHash, Role role)
        {
            Login = login;
            PasswordHash = passwordHash;
            Role = role;
            RoleId = role.Id;
        }

        public void ChangePassword(string newHash)
        {
            PasswordHash = newHash;
        }
    }

}
