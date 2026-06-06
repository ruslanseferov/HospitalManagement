using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;

namespace HospitalManagement.BLL.Services
{
    public class HospitalService : IHospitalService
    {
        private readonly IHospitalService _repository;
        public HospitalService(IHospitalService repository) => _repository = repository;

        public Task<IEnumerable<Hospital>> GetAllAsync() => _repository.GetAllAsync();
        public Task<Hospital> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task CreateAsync(Hospital hospital) => _repository.CreateAsync(hospital);
        public Task UpdateAsync(Hospital hospital) => _repository.UpdateAsync(hospital);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}