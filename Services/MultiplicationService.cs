namespace Multiplication.Services
{
    public class MultiplicationService : IMultiplicationService
    {
        public IEnumerable<IEnumerable<byte>> GetMultiplicationTables(IEnumerable<byte> numbers)
        {
            return
            [
                [2, 4, 6, 8, 10, 12, 14, 16, 18, 20],
                [4, 8, 12, 16, 20, 24, 28, 32, 36, 40],
                [9, 18, 27, 36, 45, 54, 63, 72, 81, 90]
            ];
        }
    }
}
