using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using CleanTeeth.Application.Utilities;

namespace CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOffices;

public sealed class GetDentalOfficesQuery
    : IRequest<IEnumerable<DentalOfficeDetailDto>>
{
}
