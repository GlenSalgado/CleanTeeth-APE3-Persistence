using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Application.Tests.TestDoubles;
using CleanTeeth.Domain.Exceptions;

namespace CleanTeeth.Application.Tests.Features.DentalOffices.Commands.CreateDentalOffice;

[TestClass]
public sealed class CreateDentalOfficeCommandHandlerTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    public async Task Handle_ValidName_StoresDentalOffice()
    {
        // Arrange
        var session = new InMemorySession();
        var repository = new InMemoryDentalOfficeRepository(session);
        var unitOfWork = new InMemoryUnitOfWork(session);
        var handler = new CreateDentalOfficeCommandHandler(repository, unitOfWork);
        var command = new CreateDentalOfficeCommand { Name = "Consultorio Norte" };

        TestContext.WriteLine("Iniciando la prueba de cracion correcta de un DentalOffice");
        // Act
        var id = await handler.Handle(command);

        TestContext.WriteLine($"Consultorio creado con el ID: {id}");

        // Assert
        var stored = await repository.GetByIdAsync(id);
        Assert.IsNotNull(stored);

        TestContext.WriteLine($"Resultado: El consultorio fue almacenar correctamente");
    }

    [TestMethod]
    public async Task Handle_EmptyName_ThrowsBusinessRuleException()
    {
        // Arrange
        var session = new InMemorySession();
        var repository = new InMemoryDentalOfficeRepository(session);
        var unitOfWork = new InMemoryUnitOfWork(session);
        var handler = new CreateDentalOfficeCommandHandler(repository, unitOfWork);
        var command = new CreateDentalOfficeCommand { Name = "" };

        TestContext.WriteLine("Iniciando la prueba con un nombre vacio para el consultorio");
        // Act & Assert
        var exception = 
            await Assert.ThrowsExactlyAsync<BusinessRuleException>(() => handler.Handle(command));

        TestContext.WriteLine($"Exception capturada:{exception.GetType().Name} ");
        TestContext.WriteLine($"Mensaje: {exception.Message} ");

        Assert.IsEmpty(session.New);
        TestContext.WriteLine("RESULTADO: No se crea el otro registro por el nombre vacio");
    }

    [TestMethod]
    public async Task Handle_CommitFails_RollsBackAndRethrows()
    {
        // Arrange
        var session = new InMemorySession();
        var repository = new InMemoryDentalOfficeRepository(session);
        var unitOfWork = new FailingUnitOfWork();
        var handler = new CreateDentalOfficeCommandHandler(repository, unitOfWork);
        var command = new CreateDentalOfficeCommand { Name = "Consultorio Norte" };

        TestContext.WriteLine("Iniciando la prueba de fallo  durante un commit");

        // Act & Assert
        var exception = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => handler.Handle(command));

        TestContext.WriteLine($"Exception generada: {exception.GetType().Name}");
        TestContext.WriteLine($"Mensaje: {exception.Message}");

        Assert.IsTrue(unitOfWork.RollbackCalled);

        TestContext.WriteLine("RESULTADO: SE GENERO AL EXCEPTION Y SE SOLICITO UN ROLLBACK");
    }

    [TestMethod]
    public async Task Handle_RepositoryFails_RollsBackAndRethrows()
    {
        // Arrange
        var repository = new FailingDentalOfficeRepository();
        var unitOfWork = new FailingUnitOfWork();
        var handler = new CreateDentalOfficeCommandHandler(repository, unitOfWork);
        var command = new CreateDentalOfficeCommand { Name = "Consultorio Norte" };

        TestContext.WriteLine("Iniciando la prueba de fallo durante la inserción en el repositorio");

        // Act & Assert
        var exception = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => handler.Handle(command));

        TestContext.WriteLine($"Exception generada: {exception.GetType().Name}");
        TestContext.WriteLine($"Mensaje: {exception.Message}");

        Assert.IsTrue(unitOfWork.RollbackCalled);

        TestContext.WriteLine("RESULTADO: SE GENERO LA EXCEPCIÓN Y SE SOLICITO UN ROLLBACK");
    }
}
