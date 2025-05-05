namespace TireWarehouse.DBTables
{
    internal class Company(string id, string companyName, string location)
    {
        public string Id { get; set; } = id;
        public string CompanyName { get; set; } = companyName;
        public string Location { get; set; } = location;
    }
}
