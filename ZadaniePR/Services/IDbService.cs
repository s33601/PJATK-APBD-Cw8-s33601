using ZadaniePR.DTOs;

namespace ZadaniePR.Services;

public interface IDbService
{
    Task<List<PatientDTO>> GetPatientsAsync(string? search);
    Task AssignBedAsync(string id, AddBedAssignmentRequestDTO request);
}