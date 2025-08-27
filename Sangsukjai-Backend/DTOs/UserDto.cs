namespace API.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastUpdateDttm { get; set; }

        // เพิ่ม properties ตามตาราง
        public decimal LevelCode { get; set; } // ตรงกับ level_code (numeric(18,0))

        // ไม่รวม PasswordHash เพื่อความปลอดภัย - ดีแล้ว
    }
}