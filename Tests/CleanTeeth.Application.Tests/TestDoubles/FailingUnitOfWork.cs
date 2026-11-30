using CleanTeeth.Application.Contracts.Persistence;

namespace CleanTeeth.Application.Tests.TestDoubles;

/// <summary>
/// Son los objetos Stub y Spy: Stub permite indicar que siempre falla una prueba y
/// Spy anota si se pidió confirmar o revertir.
/// </summary>
public class FailingUnitOfWork : IUnitOfWork
{
    public bool CommitCalled { get; private set; }
    public bool RollbackCalled { get; private set; }

    public Task CommitAsync()
    {
        CommitCalled = true;
        return Task.FromException(new InvalidOperationException("La base de datos no responde"));
    }

    public Task RollbackAsync()
    {
        RollbackCalled = true;
        return Task.CompletedTask;
    }
}