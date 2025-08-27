namespace API.DTOs
{
    public class LogDto
    {
        public int LogId { get; set; }
        public long PatientId { get; set; }
        public char[] LogType { get; set; }
        public DateTime LogTime { get; set; }
        public string[]? Detail { get; set; }
        public DateTime CreationDttm { get; set; }
        public DateTime? LastUpdateDttm { get; set; }
    }
}