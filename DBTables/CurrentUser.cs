namespace TireWarehouse.DBTables
{
    public class CurrentUser
    {
        private static readonly CurrentUser _instance = new();

        public static CurrentUser Instance => _instance;

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string CompanyId { get; internal set; } = string.Empty;
        public string Email { get; internal set; } = string.Empty;

        private CurrentUser() { }
    }
}

