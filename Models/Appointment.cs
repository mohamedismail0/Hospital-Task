namespace DoctorManagementSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }  // اليوم + الساعة
        public Doctor Doctor { get; set; }
    }


}
