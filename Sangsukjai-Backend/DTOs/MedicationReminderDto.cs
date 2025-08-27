namespace API.DTOs
{
    public class MedicationReminderDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int? MedicationId { get; set; }
        public TimeSpan ReminderTime { get; set; }
        public string? RepeatDays { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // ข้อมูลเพิ่มเติมจากตารางเกี่ยวข้อง
        public string? MedicationName { get; set; }
        public string? UserName { get; set; }
    }
}