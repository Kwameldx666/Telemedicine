namespace Telemedicine.Domain.Models
{
    public class UserProfile
    {
        public string FullName { get; set; }
        public string Birthday { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Username { get; set; }
        public string Base64Photo { get; set; }
        public string Status { get; set; }
    }
}
