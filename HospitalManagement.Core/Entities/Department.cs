namespace HospitalManagement.Core.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Foreign Key
        public int HospitalId { get; set; }
        public Hospital Hospital { get; set; }

        public ICollection<Doctor> Doctors { get; set; }
    }
}
