using Unilink.Roulette.Domain.Enums;

namespace Unilink.Roulette.Domain.Models
{
    public sealed class RouletteResult
    {
        public int Number { get; }
        public ColorType? Color { get; }
        public ParityType? Parity { get; }

        public RouletteResult(int number, ColorType? color, ParityType? parity)
        {
            Number = number;
            Color = color;
            Parity = parity;
        }
    }
}
