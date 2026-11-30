using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using CleanTeeth.Application.Utilities;

namespace CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOffices;

public sealed class GetDentalOfficesQueryHandler
    : IRequestHandler<GetDentalOfficesQuery, IEnumerable<DentalOfficeDetailDto>>
{
    private readonly IDentalOfficeRepository _repository;

    public GetDentalOfficesQueryHandler(IDentalOfficeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<DentalOfficeDetailDto>> Handle(
        GetDentalOfficesQuery query)
    {
        var dentalOffices = await _repository.GetAllAsync();

        return dentalOffices.Select(dentalOffice => new DentalOfficeDetailDto
        {
            Id = dentalOffice.Id,
            Name = dentalOffice.Name
        });
    }
}
