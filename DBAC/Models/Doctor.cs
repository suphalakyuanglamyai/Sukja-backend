using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBAC.Models
{
    public class Doctor
    {

        public int DoctorId { get; set; }
        public string? Name { get; set; }
        public string? Specialty { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }

        // ตามตัวอย่างของคุณที่ต้องการ tracking fields
        public DateTime? CreationDttm { get; set; }
        public DateTime? LastUpdateDttm { get; set; }
    }
}