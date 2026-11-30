using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOffices;
using CleanTeeth.Application.Utilities;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CleanTeeth.Application;

public static class RegisterApplicationServices
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IMediator, SimpleMediator>();

        services.AddScoped<
            IRequestHandler<CreateDentalOfficeCommand, Guid>,
            CreateDentalOfficeCommandHandler>();

        services.AddScoped<
            IRequestHandler<GetDentalOfficeDetailQuery, DentalOfficeDetailDto>,
            GetDentalOfficeDetailQueryHandler>();

        services.AddScoped<
            IRequestHandler<GetDentalOfficesQuery, IEnumerable<DentalOfficeDetailDto>>,
            GetDentalOfficesQueryHandler>();

        services.AddScoped<
            IValidator<CreateDentalOfficeCommand>,
            CreateDentalOfficeCommandValidator>();

        return services;
    }
}
