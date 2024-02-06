namespace TireWarehouse.ConectServis
{
    public class CurrentUser
    {
        private static readonly CurrentUser _instance = new CurrentUser();

        public static CurrentUser Instance => _instance;

        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public string? Login { get; set; }
        public string? Password { get; set; }

        private CurrentUser() { }
    }
}

