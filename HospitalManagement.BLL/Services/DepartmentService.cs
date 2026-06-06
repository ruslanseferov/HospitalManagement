using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;

namespace HospitalManagement.BLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentService _repository;
        public DepartmentService(IDepartmentService repository) => _repository = repository;

        public Task<IEnumerable<Department>> GetAllAsync() => _repository.GetAllAsync();
        public Task<Department> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task CreateAsync(Department department) => _repository.CreateAsync(department);
        public Task UpdateAsync(Department department) => _repository.UpdateAsync(department);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
