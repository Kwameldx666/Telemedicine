namespace Telemedicine.Domain.Models
{
    public class NotificationRequest
    {
        public int ConsId { get; set; }
        public string Name { get; set; }
        public string Disease { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }
        public int DocId { get; set; }
        public bool IsConfirmed { get; set; }
    }
}
