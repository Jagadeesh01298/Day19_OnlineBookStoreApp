namespace OnlineBookStoreApp.Services
{
    public interface IAuthService
    {
        bool IsLoggedIn();

        string? GetUsername();

        string? GetRole();

        bool IsAdmin();
    }
}
