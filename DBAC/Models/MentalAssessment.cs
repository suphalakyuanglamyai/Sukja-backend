namespace API.DTOs
{
    public class MentalAssessment
    {
        public int AssessmentId { get; set; }
        public int[] PatientIds { get; set; }
        public DateTime[] AssessmentDates { get; set; }
        public long[] Scores { get; set; }
        public string[]? Results { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}