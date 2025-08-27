using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBAC.Models
{
    public class AppointmentsTemp
    {

        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public List<DateTime>? AppointmentDate { get; set; }
        public List<char>? Status { get; set; }
        public List<string>? Notes { get; set; }
        // เพิ่ม properties สำหรับ tracking ข้อมูลเหมือนตัวอย่างของคุณ
        public DateTime? CreationDttm { get; set; }
        public DateTime? LastUpdateDttm { get; set; }
    }
}