namespace API.DTOs
{
    public class AppointmentTempDto
    {
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public List<DateTime>? AppointmentDate { get; set; }
        public List<char>? Status { get; set; }
        public List<string>? Notes { get; set; }
        public DateTime? CreationDttm { get; set; }
        public DateTime? LastUpdateDttm { get; set; }
    }
}