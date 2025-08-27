namespace Sangsukjai_Backend.DTOs
{
    public class KinContactDto
    {
        public int KinContactId { get; set; }
        public int PatientId { get; set; } // Foreign Key
        public string FullName { get; set; }
        public string Relationship { get; set; } // ความสัมพันธ์กับผู้ป่วย
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public bool IsPrimary { get; set; } // เป็นผู้ติดต่อหลักหรือไม่
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
