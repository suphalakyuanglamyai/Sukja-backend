namespace API.DTOs
{
    public class MedicationLog
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int? MedicationId { get; set; }
        public DateTime TakenAt { get; set; }
        public string? Note { get; set; }
        public DateTime? ScheduledTime { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; }

        // ข้อมูลเพิ่มเติมจากตารางเกี่ยวข้อง
        public string? MedicationName { get; set; }
        public string? UserName { get; set; }
    }
}