namespace CompetitionApp
{
    public enum UserRole
    {
        Admin,
        Manager,
        Guest,
        None
    }

    public static class AuthService
    {
        private static readonly Dictionary<string, (string Password, UserRole Role)> _users =
            new(StringComparer.OrdinalIgnoreCase)
            {
                { "admin",   ("admin",   UserRole.Admin)   },
                { "manager", ("manager", UserRole.Manager) }
            };

        public static UserRole CurrentRole { get; private set; } = UserRole.None;
        public static string CurrentUser { get; private set; } = string.Empty;

        public static bool Login(string username, string password)
        {
            if (_users.TryGetValue(username, out var entry) &&
                entry.Password == password)
            {
                CurrentRole = entry.Role;
                CurrentUser = username;
                return true;
            }
            return false;
        }

        public static void LoginAsGuest()
        {
            CurrentRole = UserRole.Guest;
            CurrentUser = "Гость";
        }

        public static void Logout()
        {
            CurrentRole = UserRole.None;
            CurrentUser = string.Empty;
        }

        public static string RoleDisplayName => CurrentRole switch
        {
            UserRole.Admin   => "Администратор",
            UserRole.Manager => "Менеджер",
            UserRole.Guest   => "Гость",
            _                => "Не авторизован"
        };
    }
}
