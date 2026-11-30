using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Domain.Entities;

namespace CleanTeeth.Application.Tests.TestDoubles;

public class FailingDentalOfficeRepository : IDentalOfficeRepository
{
    public Task<DentalOffice?> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<DentalOffice>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<DentalOffice> AddAsync(DentalOffice entity)
    {
        throw new InvalidOperationException("La base de datos no responde");
    }

    public Task UpdateAsync(DentalOffice entity)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(DentalOffice entity)
    {
        throw new NotImplementedException();
    }
}
