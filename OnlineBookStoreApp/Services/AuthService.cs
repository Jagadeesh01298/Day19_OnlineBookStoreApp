namespace OnlineBookStoreApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool IsLoggedIn()
        {
            string? username = _httpContextAccessor.HttpContext?.Session.GetString("Username");

            return !string.IsNullOrEmpty(username);
        }

        public string? GetUsername()
        {
            return _httpContextAccessor.HttpContext?.Session.GetString("Username");
        }

        public string? GetRole()
        {
            return _httpContextAccessor.HttpContext?.Session.GetString("Role");
        }

        public bool IsAdmin()
        {
            return GetRole() == "Admin";
        }
    }
}
