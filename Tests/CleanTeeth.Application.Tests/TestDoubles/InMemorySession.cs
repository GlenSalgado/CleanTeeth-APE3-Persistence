using CleanTeeth.Domain.Entities;

namespace CleanTeeth.Application.Tests.TestDoubles
{
    /// <summary>
    /// Permite simular los datos necesarios en memoria
    /// </summary>
    public class InMemorySession
    {
        public List<DentalOffice> Store { get; } = new(); // lo confirmado
        public List<DentalOffice> New { get; } = new(); // nuevos
        public List<DentalOffice> Dirty { get; } = new(); // modificados
        public List<DentalOffice> Removed { get; } = new(); // eliminados
    }
}