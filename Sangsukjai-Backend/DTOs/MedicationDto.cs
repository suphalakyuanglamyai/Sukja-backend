namespace API.DTOs
{
    public class MedicationDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string Name { get; set; }
        public string? Dosage { get; set; }
        public string? Instructions { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // ข้อมูลผู้ใช้ถ้าต้องการ
        public string? UserName { get; set; }
    }
}