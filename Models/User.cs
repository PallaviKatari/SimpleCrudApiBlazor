namespace SimpleCrudApi.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; } // plain text for simplicity (not secure!)
    }
}
