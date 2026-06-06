namespace HospitalManagement.Core.Entities
{
    public class Hospital
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public ICollection<Department> Departments { get; set; }
        public ICollection<Doctor> Doctors { get; set; }
    }
}
