namespace TaskManagementAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; } // (later we will hash this)
        public string Role { get; set; } // Admin / User
    }
}
