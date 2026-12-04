namespace Werecodent.CreateAndFake.Design.Randomization.Handlers;

/// <inheritdoc/>
internal sealed class CharValueHandler : ValueHandler<char>
{
    /// <summary>Value just before surrogate pair values.</summary>
    private readonly char _lowerBoundaryMax = (char)0xD7FF;

    /// <summary>Value just after surrogate pair values.</summary>
    private readonly char _upperBoundaryMin = (char)0xE000;

    /// <inheritdoc/>
    protected override char Create(IRandom gen)
    {
        int i = 0;
        char value;
        do
        {
            ArgumentGuard.ThrowUponIterationLimit(i++);
            value = BitConverter.ToChar(gen.NextBytes(2), 0);
        } while (gen.OnlyValidValues && value > _lowerBoundaryMax && value < _upperBoundaryMin);
        return value;
    }

    /// <inheritdoc/>
    protected override char Create(IRandom gen, char min, char max)
    {
        bool onlyValid =
            gen.OnlyValidValues && (min <= _lowerBoundaryMax || max >= _upperBoundaryMin);

        int i = 0;
        char value;
        do
        {
            ArgumentGuard.ThrowUponIterationLimit(i++);

            char result = (char)Math.Floor(gen.NextPercent() * (1.0 + max - min) + min);

            // Algorithm can rarely produce an overflow in .NET 4.8.
            value = result.CompareTo(min) > 0 ? result : min;
        } while (onlyValid && value > _lowerBoundaryMax && value < _upperBoundaryMin);

        return value;
    }
}
