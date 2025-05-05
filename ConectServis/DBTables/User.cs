using SQLite;

namespace TireWarehouse.ConectServis.DBTables
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string CompanyId { get; set; }
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public string? Company { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Login { get; set; }
        public string? Password { get; set; }

        public User(string name, string lastName, string company, string phone, string email, string login, string pasword)
        {
            Name = name;
            LastName = lastName;
            Company = company;
            Phone = phone;
            Email = email;
            Login = login;
            Password = pasword;
        }
        public User()
        {
            
        }
    }
}

