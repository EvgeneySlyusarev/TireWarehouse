namespace TireWarehouse.ConectServis.DBTables
{
    internal class Company
    {
        public string Id { get; set; } 
        public string CompanyName { get; set; }
        public string Location { get; set; }

        public Company(string id, string companyName, string location)
        {
            Id = id;
            CompanyName = companyName;
            Location = location;
        }
    }
}
