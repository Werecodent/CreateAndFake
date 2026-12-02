using System.Reflection;
using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.Design.Randomization;
using Werecodent.CreateAndFake.FakerTool;
using Werecodent.CreateAndFake.FakerTool.Proxy;
using Werecodent.CreateAndFake.Faking;
using Werecodent.CreateAndFake.RandomizerTool.Engine;

namespace Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

/// <summary>Handles creation of <see cref="Fake{T}"/> instances.</summary>
internal sealed class FakeCreateHandler : ICreateGenericHandler
{
    /// <inheritdoc/>
    public Type? SupportedType => typeof(Fake<>);

    /// <inheritdoc/>
    public object? CreateSupported(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(type, randomizer);

        Type target = type.GetGenericArguments().Single();

        Lock resultLock = new();
        Dictionary<Tuple<MethodInfo, CallData>, Behavior> resultCache =
        [
            with(randomizer.Options.Valuer.WithOptions(opt => opt with { SkipAsyncValues = true })),
        ];
        DataRandom smartData = randomizer.Options.Gen.NextData();

        Fake mock = randomizer.Options.Faker.Stub(target, [], opt =>
            opt with
            {
                FakeDefaultGenerator = (method, callData) =>
                {
                    ArgumentGuard.ThrowIfNull(method);

                    if (method.ReturnType == typeof(void))
                    {
                        return Behavior.None();
                    }

                    Tuple<MethodInfo, CallData> key = Tuple.Create(method, callData);
                    lock (resultLock)
                    {
                        if (!resultCache.TryGetValue(key, out Behavior? behavior))
                        {
                            if (method.ReturnType.IsInheritedBy<string>())
                            {
                                behavior = Behavior.Returns(
                                    smartData.Find(method.Name) ?? randomizer.Create<string>()
                                );
                            }
                            else
                            {
                                behavior = Behavior.Returns(randomizer.Create(method.ReturnType));
                            }
                            resultCache.Add(key, behavior);
                        }
                        return behavior;
                    }
                },
            }
        );

        return (Fake)type.GetConstructor([typeof(Fake)])!.Invoke([mock]);
    }
}
