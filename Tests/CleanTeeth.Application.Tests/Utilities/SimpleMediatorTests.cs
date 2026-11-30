using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using CleanTeeth.Application.Tests.TestDoubles;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace CleanTeeth.Application.Tests.Utilities;

[TestClass]
public sealed class SimpleMediatorTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    public async Task Send_ValidCommand_ReturnsIdOfStoredDentalOffice()
    {
        // Arrange
        var session = new InMemorySession();
        using var provider = BuildServiceProvider(session);
        using var scope = provider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var command = new CreateDentalOfficeCommand
        {
            Name = "Consultorio Norte"
        };

        TestContext.WriteLine("Iniciando prueba del Command válido.");

        // Act
        var id = await mediator.Send(command);

        TestContext.WriteLine($"Id del consultorio creado: {id}");

        // Assert
        var repository =
            scope.ServiceProvider.GetRequiredService<IDentalOfficeRepository>();
        var stored = await repository.GetByIdAsync(id);

        Assert.IsNotNull(stored);
        TestContext.WriteLine("Resultado: el consultorio fue guardado correctamente.");
    }

    [TestMethod]
    public async Task Send_EmptyName_ThrowsCustomValidationException()
    {
        // Arrange
        var session = new InMemorySession();
        using var provider = BuildServiceProvider(session);
        using var scope = provider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var command = new CreateDentalOfficeCommand
        {
            Name = ""
        };

        TestContext.WriteLine("Iniciando prueba con el nombre vacío.");

        // Act & Assert
        var exception = await Assert.ThrowsExactlyAsync<CustomValidationException>(
            () => mediator.Send(command));

        TestContext.WriteLine($"Excepción capturada: {exception.GetType().Name}");
        TestContext.WriteLine($"Mensaje: {exception.Message}");
        TestContext.WriteLine("Resultado: la validación rechazó el Command.");
    }

    [TestMethod]
    public async Task Send_UnregisteredRequest_ThrowsMediatorException()
    {
        // Arrange
        var session = new InMemorySession();
        using var provider = BuildServiceProvider(session);
        using var scope = provider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var request = new UnregisteredRequest();

        TestContext.WriteLine("Iniciando prueba con una solicitud sin Handler registrado.");

        // Act & Assert
        var exception = await Assert.ThrowsExactlyAsync<MediatorException>(
            () => mediator.Send(request));

        TestContext.WriteLine($"Excepción capturada: {exception.GetType().Name}");
        TestContext.WriteLine($"Mensaje: {exception.Message}");
        TestContext.WriteLine("Resultado: el Mediator informó que no encontró un Handler.");
    }

    [TestMethod]
    public async Task Send_ExistingIdQuery_ReturnsDetailDto()
    {
        var session = new InMemorySession();
        var dentalOffice = new DentalOffice("Consultorio Norte");
        session.Store.Add(dentalOffice);
        using var provider = BuildServiceProvider(session);
        using var scope = provider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var query = new GetDentalOfficeDetailQuery { Id = dentalOffice.Id };

        var dto = await mediator.Send(query);

        Assert.AreEqual(dentalOffice.Id, dto.Id);
    }

    private static ServiceProvider BuildServiceProvider(InMemorySession session)
    {
        var services = new ServiceCollection();

        services.AddApplicationServices();
        services.AddSingleton(session);
        services.AddScoped<IDentalOfficeRepository, InMemoryDentalOfficeRepository>();
        services.AddScoped<IUnitOfWork, InMemoryUnitOfWork>();

        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
    }

    private sealed class UnregisteredRequest : IRequest<int>
    {
    }
}
