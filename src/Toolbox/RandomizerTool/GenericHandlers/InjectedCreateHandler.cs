using System.Reflection;
using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.Design.Exceptions;
using Werecodent.CreateAndFake.FakerTool;
using Werecodent.CreateAndFake.RandomizerTool.Engine;

namespace Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

/// <summary>Handles creation of <see cref="Injected{T}"/> instances.</summary>
internal sealed class InjectedCreateHandler : ICreateGenericHandler
{
    /// <inheritdoc/>
    public Type? SupportedType => typeof(Injected<>);

    /// <inheritdoc/>
    public object? CreateSupported(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(type, randomizer);

        Type target = type.GetGenericArguments().Single();

        ConstructorInfo? maker = FindConstructor(target, randomizer, BindingFlags.Public)
            ?? FindConstructor(target, randomizer, BindingFlags.NonPublic);

        if (maker != null)
        {
            ParameterInfo[] info = maker.GetParameters();
            object?[] args = new object[info.Length];
            for (int i = 0; i < args.Length; i++)
            {
                args[i] = randomizer.Options.Faker.Supports(info[i].ParameterType)
                    ? randomizer.Create(typeof(Fake<>).MakeGenericType(info[i].ParameterType))
                    : randomizer.Create(info[i].ParameterType);
            }

            return type.GetConstructor([target, typeof(IEnumerable<Fake>)])!
                .Invoke([
                    maker.Invoke([.. args.Select(v => (v is Fake fake) ? fake.Dummy : v)]),
                    args.OfType<Fake>(),
                ]);
        }
        else
        {
            throw new ToolException($"No constructors found on type '{target}'.");
        }
    }

    /// <summary>Finds the constructor with the most class references then by fewest parameters.</summary>
    /// <param name="target"><see cref="Type"/> to find a constructor for.</param>
    /// <param name="randomizer">Handles randomizing child values.</param>
    /// <param name="scope">Scope of constructors to find.</param>
    /// <returns>Constructor if found, <see langword="null"/> otherwise.</returns>
    private static ConstructorInfo? FindConstructor(
        Type target,
        IRandomizerChainer randomizer,
        BindingFlags scope
    )
    {
        return target
            .GetConstructors(BindingFlags.Instance | scope)
            .GroupBy(c =>
                c.GetParameters().Count(p => randomizer.Options.Faker.Supports(p.ParameterType))
            )
            .OrderByDescending(g => g.Key)
            .FirstOrDefault()
            ?.OrderBy(c => c.GetParameters().Length)
            .FirstOrDefault();
    }
}
