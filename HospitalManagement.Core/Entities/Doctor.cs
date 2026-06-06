namespace HospitalManagement.Core.Entities
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Specialization { get; set; }

        // Foreign Keys
        public int HospitalId { get; set; }
        public Hospital Hospital { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }
    }
}