using Microsoft.EntityFrameworkCore;
using ZadaniePR.DTOs;
using ZadaniePR.Entities;
using ZadaniePR.Exceptions;
using ZadaniePR.Infrastructure;

namespace ZadaniePR.Services;

public class DbService : IDbService
{
    private readonly DatabaseContext _context;

    public DbService(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<List<PatientDTO>> GetPatientsAsync(string? search)
    {
        var zapytanie = _context.Patients
            .Include(p => p.Admissions)
                .ThenInclude(a => a.Ward)
            .Include(p => p.BedAssignments)
                .ThenInclude(ba => ba.Bed)
                    .ThenInclude(b => b.BedType)
            .Include(p => p.BedAssignments)
                .ThenInclude(ba => ba.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(r => r.Ward)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            zapytanie = zapytanie.Where(p => 
                EF.Functions.Like(p.FirstName, $"%{search}%") || 
                EF.Functions.Like(p.LastName, $"%{search}%"));
        }

        var pacjenciZbazy = await zapytanie.ToListAsync();

        var odpowiedz = pacjenciZbazy.Select(p => new PatientDTO
        {
            Pesel = p.Pesel,
            FirstName = p.FirstName,
            LastName = p.LastName,
            Age = p.Age,
            Sex = p.Sex ? "Male" : "Female",
            Admissions = p.Admissions.Select(a => new AdmissionDTO
            {
                Id = a.Id,
                AdmissionDate = a.AdmissionDate,
                DischargeDate = a.DischargeDate,
                Ward = new WardDTO
                {
                    Id = a.Ward.Id,
                    Name = a.Ward.Name,
                    Description = a.Ward.Description
                }
            }).ToList(),
            BedAssignments = p.BedAssignments.Select(ba => new BedAssignmentDTO
            {
                Id = ba.Id,
                From = ba.From,
                To = ba.To,
                Bed = new BedDTO
                {
                    Id = ba.Bed.Id,
                    BedType = new BedTypeDTO
                    {
                        Id = ba.Bed.BedType.Id,
                        Name = ba.Bed.BedType.Name,
                        Description = ba.Bed.BedType.Description
                    },
                    Room = new RoomDTO
                    {
                        Id = ba.Bed.Room.Id,
                        HasTv = ba.Bed.Room.HasTv,
                        Ward = new WardDTO
                        {
                            Id = ba.Bed.Room.Ward.Id,
                            Name = ba.Bed.Room.Ward.Name,
                            Description = ba.Bed.Room.Ward.Description
                        }
                    }
                }
            }).ToList()
        }).ToList();

        return odpowiedz;
    }

    public async Task AssignBedAsync(string id, AddBedAssignmentRequestDTO request)
    {
        var czyPacjentIstnieje = await _context.Patients.AnyAsync(p => p.Pesel == id);
        if (!czyPacjentIstnieje)
        {
            throw new BrakZasobuException($"Pacjent o numerze PESEL {id} nie został znaleziony w bazie.");
        }

        var ramyOd = request.From;
        var ramyDo = request.To ?? DateTime.MaxValue;

        // Szukamy wolnego łóżeczka, które spełnia warunki i nie nakłada się z terminami
        var wolneLozko = await _context.Beds
            .Include(b => b.Room)
                .ThenInclude(r => r.Ward)
            .Include(b => b.BedType)
            .Include(b => b.BedAssignments)
            .Where(b => b.BedType.Name == request.BedType && b.Room.Ward.Name == request.Ward)
            .FirstOrDefaultAsync(b => !b.BedAssignments.Any(ba => 
                ba.From < ramyDo && (ba.To ?? DateTime.MaxValue) > ramyOd));

        if (wolneLozko == null)
        {
            throw new BrakZasobuException($"Nie znaleziono żadnego wolnego łóżka typu '{request.BedType}' na oddziale '{request.Ward}' w wybranym terminie.");
        }

        var nowePrzypisanie = new BedAssignment
        {
            PatientPesel = id,
            BedId = wolneLozko.Id,
            From = request.From,
            To = request.To
        };

        await _context.BedAssignments.AddAsync(nowePrzypisanie);
        await _context.SaveChangesAsync();
    }
}