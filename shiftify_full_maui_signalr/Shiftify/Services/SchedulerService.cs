using Shiftify.Data;
using Shiftify.Models;
using Microsoft.EntityFrameworkCore;

namespace Shiftify.Services
{
    public class SchedulerService
    {
        private readonly AppDbContext _db;
        public SchedulerService(AppDbContext db) { _db = db; }

        // Simple heuristic scheduler: assign open shifts to least-loaded eligible employees
        public async Task<int> RunSchedulerAsync()
        {
            var shifts = await _db.Shifts.Where(s => s.AssignedUserId == null).ToListAsync();
            var users = await _db.Users.ToListAsync();
            // compute assigned counts
            var counts = users.ToDictionary(u => u.Id, u => _db.Shifts.Count(s => s.AssignedUserId == u.Id));
            int assigned = 0;
            foreach(var shift in shifts)
            {
                var candidate = users.OrderBy(u => counts[u.Id]).FirstOrDefault();
                if (candidate != null)
                {
                    shift.AssignedUserId = candidate.Id;
                    shift.Status = "assigned";
                    counts[candidate.Id]++;
                    assigned++;
                }
            }
            await _db.SaveChangesAsync();
            return assigned;
        }
    }
}
