public class UserService : IUserService
{
    public string GetWelcomeMessage(string name)
    {
        return $"Bienvenido, {name}";
    }
}