namespace Assignment_17.Models
{
    public class User
    {
        public int Id { get; set; }                     // Auto-incrementing primary key
        public string? Username { get; set; }           // Login username (nullable)
        public string? Password { get; set; }           // Login password (nullable)
    }
}