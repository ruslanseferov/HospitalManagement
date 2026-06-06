using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;
using HospitalManagement.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.DAL.Repositories
{
    public class HospitalRepository : IHospitalService
    {
        private readonly AppDbContext _context;
        public HospitalRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Hospital>> GetAllAsync() =>
            await _context.Hospitals.ToListAsync();

        public async Task<Hospital> GetByIdAsync(int id) =>
            await _context.Hospitals.FindAsync(id);

        public async Task CreateAsync(Hospital hospital)
        {
            _context.Hospitals.Add(hospital);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Hospital hospital)
        {
            _context.Hospitals.Update(hospital);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var hospital = await _context.Hospitals.FindAsync(id);
            if (hospital != null)
            {
                _context.Hospitals.Remove(hospital);
                await _context.SaveChangesAsync();
            }
        }
    }
}
