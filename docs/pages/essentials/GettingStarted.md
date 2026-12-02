# Getting Started

## Overview

There are four primary ways of using the framework, all designed to be easy to use and remember:

### 1) Static Invocation

All tools may be used via the static call to `Tools.{x}`, which provides the configured <xref:Werecodent.CreateAndFake.ToolSet>.

> ```csharp
> [Fact]
> public static void Toolbox_StaticIntegration()
> {
>     DataSample original = Tools.Randomizer.Create<DataSample>();
>     DataSample variant = Tools.Mutator.Variant(original);
>     DataSample dupe = Tools.Duplicator.Copy(original);
> 
>     Tools.Asserter.Is(original, dupe);
>     Tools.Asserter.IsNot(original, variant);
> 
>     Fake<DataSample> faked = Tools.Faker.Stub<DataSample>();
>     faked.Setup(
>         d => d.HasNested(dupe),
>         Behavior.Returns(true, Times.Once));
> 
>     Tools.Asserter.Is(true, faked.Dummy.HasNested(original),
>         "Checking value equality for configured args.");
> }
> ```

### 2) Fluent Extensions

* `{x}.Tools()` - Provides tool functionality available for the instance.
* `{x}.Assert()` - Provides assertions available to the instance.
* `{x}.SetupReturn()` - Provides behavior configuration for fakes.

> ```csharp
> [Fact]
> public static void Toolbox_FluentIntegration()
> {
>     DataSample original = typeof(DataSample).Tools().Create();
>     DataSample variant = original.Tools().Variant();
>     DataSample dupe = original.Tools().Copy();
> 
>     dupe.Assert().Is(original);
>     variant.Assert().IsNot(original);
> 
>     DataHolderSample faked = typeof(DataHolderSample).Tools().Stub();
>     faked.HasNested(dupe).SetupReturn(true, Times.Once);
> 
>     faked.HasNested(original).Assert().Is(true, 
>         "Checking value equality for configured args.");
> }
> ```

### 3) Test Attributes

Tool behavior can be integrated into test generation via [Test Attributes](~/pages/essentials/TestAttributes.md), see its documentation page for more details.

> ```csharp
> [Theory, RandomData]
> public static void Toolbox_AttributeIntegration(
>     DataSample original, 
>     [Copy] DataSample dupe, 
>     DataSample variant, 
>     [Stub] DataHolderSample faked)
> {
>     dupe.Assert().Is(original);
>     variant.Assert().IsNot(original);
> 
>     faked.HasNested(dupe).SetupReturn(true, Times.Once);
> 
>     faked.HasNested(original).Assert().Is(true, 
>         "Checking value equality for configured args.");
> }
> ```

### 4) Automation

The framework can automatically test behavior via its automation classes. See the [AutoTester](~/pages/automation/AutoTester.md) and [AssemblyTester](~/pages/automation/AssemblyTester.md) documentation for details.

> [!TIP]
> It is highly recommended to always add an [AssemblyTester](~/pages/automation/AssemblyTester.md) instance in a test assembly.

## CreateAndFake.Design

The `Werecodent.CreateAndFake.Design` package may be used in code assemblies, providing helpful classes that are compatible with the framework. The tool documentation pages highlight any interfaces that when implemented, are automatically integrated with that tool.

### IRandom

The <xref:Werecodent.CreateAndFake.Design.Randomization.IRandom> classes provide primitive value randomization without reflection:

> ```csharp
> IRandom gen = new FastRandom();
> double value1 = gen.Next<double>();
> int value2 = gen.Next<int>(0, 5);
> ```

Provided are three default implementations:

* <xref:Werecodent.CreateAndFake.Design.Randomization.FastRandom> - Uses a base that is quick but not cryptographically secure.
* <xref:Werecodent.CreateAndFake.Design.Randomization.SecureRandom> - Uses a base that is cryptographically secure but slow.
* <xref:Werecodent.CreateAndFake.Design.Randomization.SeededRandom> - Generates deterministic values.

[Tools.Gen](<xref:Werecodent.CreateAndFake.ToolSet.Gen?displayProperty=nameWithType>) provides the core instance used by the framework.

### Smart Randomization

The <xref:Werecodent.CreateAndFake.Design.Randomization.DataRandom> is automatically incorporated into the framework and enhances randomization by using related values for common parameter/property/field names. Such as setting `Sunny` to `FirstName`, `Axolotl` to `_animal` or `4826 Leather Way` to `street`. 

### Determinism

Providing an initial seed in the [Configuration](~/pages/introduction/Configuration.md) and using the <xref:Werecodent.CreateAndFake.Design.Randomization.SeededRandom> enables one to get the same random numbers generated between runs, appearing random but giving consistent results:

> ```csharp
> [Fact]
> public static void Toolbox_SeedIsDeterministic()
> {
>     SeededRandom gen = new(5);
> 
>     gen.Next<int>().Assert().Is(-825260579);
>     gen.Next<int>().Assert().Is(1292641934);
>     gen.Next<int>().Assert().Is(140109521);
> 
>     gen.InitialSeed.Assert().Is(5);
>     gen.Seed.Assert().Is(1338796877);
> }
> ```
