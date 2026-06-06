using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;
using HospitalManagement.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.DAL.Repositories
{
    public class DepartmentRepository : IDepartmentService
    {
        private readonly AppDbContext _context;
        public DepartmentRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Department>> GetAllAsync() =>
            await _context.Departments.Include(d => d.Hospital).ToListAsync();

        public async Task<Department> GetByIdAsync(int id) =>
            await _context.Departments.Include(d => d.Hospital)
                .FirstOrDefaultAsync(d => d.Id == id);

        public async Task CreateAsync(Department department)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Department department)
        {
            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department != null)
            {
                _context.Departments.Remove(department);
                await _context.SaveChangesAsync();
            }
        }
    }
}
