namespace API.DTOs
{
    public class NotificationDto
    {
        public int NotificationId { get; set; }
        public long[] PatientIds { get; set; }
        public string[] Messages { get; set; }
        public DateTime NotifyTime { get; set; }
        public char[] Statuses { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}