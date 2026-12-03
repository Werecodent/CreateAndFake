using Werecodent.CreateAndFake.Design.Exceptions;
using Werecodent.CreateAndFake.Design.Properties;
using Werecodent.CreateAndFake.Design.Randomization;
using Werecodent.CreateAndFake.Design.Reiteration;

namespace Werecodent.CreateAndFake.Design.Tests.Randomization;

public sealed class FastRandomTests() : ValueRandomTestBase<FastRandom>(new())
{
    private static readonly double[] _BadDoubles =
    [
        double.NaN,
        double.NegativeInfinity,
        double.PositiveInfinity,
    ];

    private static readonly float[] _BadFloats =
    [
        float.NaN,
        float.NegativeInfinity,
        float.PositiveInfinity,
    ];

    private static readonly HashSet<char> _BadChars =
    [
        .. Enumerable.Range(0xD800, 0xDFFF - 0xD800).Select(x => (char)x),
    ];

    [Fact]
    internal static void Next_InvalidDoubleValuesPossible()
    {
        FastRandom random = new(10, false);

        new Limiter(DesignDefaults.IterationLimit).StallUntil(
            "Trying to create bad double.",
            () => _BadDoubles.Contains(random.Next<double>()),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    internal static void Next_InvalidFloatValuesPossible()
    {
        FastRandom random = new(10, false);

        Limiter.Myriad.StallUntil(
            "Trying to create bad float.",
            () => _BadFloats.Contains(random.Next<float>()),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    internal static void Next_InvalidCharValuesPossible()
    {
        FastRandom random = new(10, false);

        Limiter.Myriad.StallUntil(
            "Trying to create bad char.",
            () => _BadChars.Contains(random.Next<char>()),
            TestContext.Current.CancellationToken
        );

        Limiter.Score.Repeat(
            "Trying to avoid bad floats.",
            () => _BadChars.Contains(random.Next((char)0xD7FF, (char)0xD800)).Assert().Is(true),
            TestContext.Current.CancellationToken
        );
        Limiter.Score.Repeat(
            "Trying to avoid bad floats.",
            () => _BadChars.Contains(random.Next((char)0xDFFF, (char)0xE000)).Assert().Is(true),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    internal static void Next_OnlyValidValuesPreventsInvalidDoubles()
    {
        FastRandom random = new(10, true);

        Limiter.Myriad.Repeat(
            "Trying to avoid bad doubles.",
            () => _BadDoubles.Assert().ContainsNot(random.Next<double>()),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    internal static void Next_OnlyValidValuesPreventsInvalidFloats()
    {
        FastRandom random = new(10, true);

        Limiter.Myriad.Repeat(
            "Trying to avoid bad floats.",
            () => _BadFloats.Assert().ContainsNot(random.Next<float>()),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    internal static void Next_OnlyValidValuesPreventsInvalidChars()
    {
        FastRandom random = new(10, true);

        Limiter.Myriad.Repeat(
            "Trying to avoid bad floats.",
            () => _BadChars.Contains(random.Next<char>()).Assert().Is(false),
            TestContext.Current.CancellationToken
        );

        Limiter.Score.Repeat(
            "Trying to avoid bad floats.",
            () => _BadChars.Contains(random.Next((char)0xD7FF, (char)0xD800)).Assert().Is(false),
            TestContext.Current.CancellationToken
        );
        Limiter.Score.Repeat(
            "Trying to avoid bad floats.",
            () => _BadChars.Contains(random.Next((char)0xDFFF, (char)0xE000)).Assert().Is(false),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    internal static void Next_ForcedInvalidCharOkay()
    {
        FastRandom random = new(10, true);

        _BadChars.Contains(random.Next((char)0xD800, (char)0xDFFF)).Assert().Is(true);
    }

    [Fact]
    internal static void NextSequence_SizeCapped()
    {
        static IEnumerable<int> generate(int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return i;
            }
        }

        FastRandom gen = new(2);
        gen.NextSequence(generate(2)).Assert().HasCount(2);
        gen.Assert(x => x.NextSequence(generate(3)).Count()).Throws<IterationLimitException>();
    }
}
