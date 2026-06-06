using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;

namespace HospitalManagement.BLL.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorService _repository;
        public DoctorService(IDoctorService repository) => _repository = repository;

        public Task<IEnumerable<Doctor>> GetAllAsync() => _repository.GetAllAsync();
        public Task<Doctor> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task CreateAsync(Doctor doctor) => _repository.CreateAsync(doctor);
        public Task UpdateAsync(Doctor doctor) => _repository.UpdateAsync(doctor);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}