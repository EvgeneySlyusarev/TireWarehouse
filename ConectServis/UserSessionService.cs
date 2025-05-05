namespace TireWarehouse.ConectServis
{
    public static class UserSessionService
    {
        private const string UserIdKey = "UserId";
        private const string CompanyIdKey = "CompanyId";

        public static void SaveUserSession(string userId, string companyId)
        {
            Preferences.Set(UserIdKey, userId);
            Preferences.Set(CompanyIdKey, companyId);
        }

        public static string GetUserId()
        {
            return Preferences.Get(UserIdKey, string.Empty);
        }

        public static string GetCompanyId()
        {
            return Preferences.Get(CompanyIdKey, string.Empty);
        }

        public static void ClearSession()
        {
            Preferences.Remove(UserIdKey);
            Preferences.Remove(CompanyIdKey);
        }

        public static bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(GetUserId()) && !string.IsNullOrEmpty(GetCompanyId());
        }
    }
}
