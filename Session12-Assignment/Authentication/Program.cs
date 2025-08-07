namespace Authentication
{
    public interface IAuthenticationService
    {
        bool AuthenticateUser(string username, string password);
        bool AuthorizeUser(string username, string role);
    }

    public class BasicAuthenticationService : IAuthenticationService
    {
        private Dictionary<string, (string Password, string Role)> users = new Dictionary<string, (string, string)>
    {
        { "admin", ("1234", "Admin") },
        { "user", ("abcd", "User") }
    };

        public bool AuthenticateUser(string username, string password)
        {
            return users.ContainsKey(username) && users[username].Password == password;
        }

        public bool AuthorizeUser(string username, string role)
        {
            return users.ContainsKey(username) && users[username].Role == role;
        }
    }

    public class Program
    {
        public static void Main()
        {
            IAuthenticationService authService = new BasicAuthenticationService();

            Console.WriteLine("Authenticating 'admin' with password '1234':");
            bool isAuthenticated = authService.AuthenticateUser("admin", "1234");
            Console.WriteLine($"Authenticated: {isAuthenticated}");

            Console.WriteLine("Authorizing 'admin' as 'Admin':");
            bool isAuthorized = authService.AuthorizeUser("admin", "Admin");
            Console.WriteLine($"Authorized: {isAuthorized}");
        }
    }
}
