namespace Multiplication.Services
{
    public interface IMultiplicationService
    {
        IEnumerable<IEnumerable<byte>> GetMultiplicationTables(IEnumerable<byte> numbers);
    }
}
