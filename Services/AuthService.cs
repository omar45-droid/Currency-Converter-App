namespace CurrencyConverterApp.Services
{
    public class AuthService
    {
        private const string ValidUsername = "Admin";
        private const string ValidPassword = "123";

        public bool Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            return username.Trim() == ValidUsername && password == ValidPassword;
        }
    }
}
