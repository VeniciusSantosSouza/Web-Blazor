namespace Tickets.Web.Services
{
    public class CurrentUserState
    {
        public string? UserName { get; private set; }
        public string? Role { get; private set; }

        public void SetUser(string? userName, string? role)
        {
            UserName = userName;
            Role = role;
        }

        public void Clear()
        {
            UserName = null;
            Role = null;
        }
    }
}
