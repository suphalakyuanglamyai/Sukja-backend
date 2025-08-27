namespace API.DTOs
{
    public class DoctorDto
    {
        public int DoctorId { get; set; }
        public string? Name { get; set; }
        public string? Specialty { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime? CreationDttm { get; set; }
        public DateTime? LastUpdateDttm { get; set; }
    }
}