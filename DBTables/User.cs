using SQLite;

namespace TireWarehouse.DBTables
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;
        public string CompanyId { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public string? Company { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Login { get; set; }
        public string? Password { get; set; }

        public User(string _companyId, string name, string lastName, string company, string phone, string email, string login, string pasword)
        {
            Name = name;
            LastName = lastName;
            Company = company;
            Phone = phone;
            Email = email;
            Login = login;
            Password = pasword;
            CompanyId = _companyId;
            UserId = Guid.NewGuid().ToString();
        }
        public User()
        {

        }
    }
}

