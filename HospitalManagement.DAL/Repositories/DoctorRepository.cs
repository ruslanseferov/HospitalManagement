using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;
using HospitalManagement.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.DAL.Repositories
{
    public class DoctorRepository : IDoctorService
    {
        private readonly AppDbContext _context;
        public DoctorRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Doctor>> GetAllAsync() =>
            await _context.Doctors
                .Include(d => d.Hospital)
                .Include(d => d.Department)
                .ToListAsync();

        public async Task<Doctor> GetByIdAsync(int id) =>
            await _context.Doctors
                .Include(d => d.Hospital)
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.Id == id);

        public async Task CreateAsync(Doctor doctor)
        {
            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Doctor doctor)
        {
            _context.Doctors.Update(doctor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                await _context.SaveChangesAsync();
            }
        }
    }
}
