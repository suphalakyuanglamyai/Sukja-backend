namespace API.DTOs
{
    public class EmergencyReportDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public DateTime ReportedAt { get; set; }
        public double? LocationLat { get; set; }
        public double? LocationLng { get; set; }
        public string? Description { get; set; }
        public DateTime? CreationDttm { get; set; }
        public DateTime? LastUpdateDttm { get; set; }

        // ข้อมูลผู้ใช้ถ้าต้องการ
        public string? UserName { get; set; }
    }
}