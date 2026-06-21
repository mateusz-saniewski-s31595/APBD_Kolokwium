using APBD_Kolokwium.Data;
using APBD_Kolokwium.DTOs;
using APBD_Kolokwium.Exceptions;
using Microsoft.EntityFrameworkCore;


namespace APBD_Kolokwium.Services;

public class DbService : IDbService
{
    private readonly AppDbContext _dbContext;

    public DbService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<VisitDto> GetById(int id)
    {
        var visit = await _dbContext.Visits
            .Include(v => v.Client)
            .Include(v => v.Mechanic)
            .Include(v => v.VisitServices)
            .FirstOrDefaultAsync(v => v.visit_id == id);
                
            
        
        if (visit == null)
        {
            throw new NotFoundException($"Visit with ID {id} not found.");
        }
        
        return new VisitDto
        {
            date = visit.date,
            Client = new ClientDto
            {
                first_name = visit.Client.first_name,
                last_name = visit.Client.last_name,
                date_of_birth = visit.Client.date_of_birth
            },
            Mechanic = new MechanicDto
            {
                mechanic_id = visit.Mechanic.mechanic_id,
                licence_number = visit.Mechanic.licence_number
            },
            VisitServices = visit.VisitServices.Select(vs => new VisitServiceDto
            {
                service_fee = vs.service_fee
            }).ToList()
        };
    }
}