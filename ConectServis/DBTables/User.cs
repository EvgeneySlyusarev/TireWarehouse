using SQLite;

namespace TireWarehouse.SvcDB
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? LastName { get; set; }
        public string? Login { get; set; }
        public string? Password { get; set; }

        public User(string name, string lastName, string login, string pasword)
        {
            Name = name;
            LastName = lastName;
            Login = login;
            Password = pasword;
        }
        public User()
        {
            
        }
    }
}

