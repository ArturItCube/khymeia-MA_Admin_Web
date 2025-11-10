using Microsoft.EntityFrameworkCore;
using Khymeia.Api.Data;

namespace Khymeia.Api;

public interface IDoctorPatientLinkRepository
{
    Task<bool> ExistsDoctorPatientLinkAsync(string doctorEntraObjectId, int patientUserId);
}

public sealed class DoctorPatientLinkRepository : IDoctorPatientLinkRepository
{
    private readonly KhymeiaDbContext _db;
    public DoctorPatientLinkRepository(KhymeiaDbContext db) => _db = db;

    public async Task<bool> ExistsDoctorPatientLinkAsync(string doctorEntraObjectId, int patientUserId)
    {
        var doctorId = await _db.Users
            .Where(u => u.EntraIdObjectId == doctorEntraObjectId && !u.IsDeleted)
            .Select(u => u.Id)
            .FirstOrDefaultAsync();

        if (doctorId == 0) return false;

        return await _db.DoctorPatientLinks
            .AnyAsync(l => l.DoctorId == doctorId && l.PatientId == patientUserId);
    }
}
