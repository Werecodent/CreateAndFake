# Randomizer

## Overview

Tool to create objects populated with random values. Useful for generating data to test with.

API Specification: <xref:Werecodent.CreateAndFake.RandomizerTool.IRandomizer>

Options: <xref:Werecodent.CreateAndFake.RandomizerTool.RandomizerOptions>

> ### Important Types
>
> - <xref:Werecodent.CreateAndFake.RandomizerTool.Engine.ICreateHint> - Customizes <xref:Werecodent.CreateAndFake.RandomizerTool.Randomizer> behavior for a specific <xref:System.Type>.
> - <xref:Werecodent.CreateAndFake.RandomizerTool.Engine.CreatePriority> - Values specifying running order for dynamically loaded hints. Use to set an appropriate <xref:Werecodent.CreateAndFake.Design.Tooling.IToolHint.EnginePriority?displayProperty=nameWithType>.

As a hint based tool, <xref:Werecodent.CreateAndFake.RandomizerTool.Randomizer> behavior is customizable via implementing an <xref:Werecodent.CreateAndFake.RandomizerTool.Engine.ICreateHint> class. With the default configuration, all found hints in the test assembly are loaded into the tool.

## Why Use the Randomizer?

The <xref:Werecodent.CreateAndFake.RandomizerTool.Randomizer> can generate instances dynamically populated with random data.
Typically, many tests will verify behavior based upon specific values. Randomizing an instance then specifying the value to test is easy to do while keeping the scope of the test clearly defined and ensures none of the other values matter as expected. Bugs can then be caught over time when specific states cause unintended behavior. The <xref:Werecodent.CreateAndFake.RandomizerTool.Randomizer> also provides the same functionality at construction time via `Inject`, which creates an instance by injecting values into its constructor and falling back to randomization for any missing necessary data.

> ### Example
>
> ```csharp
> [Fact]
> public static void GetX_NullPositionThrows()
> {
>     Sprite npc = Tools.Randomizer.Create<Sprite>();
>     npc.Position = null;
>
>     Tools.Asserter.Throws<ArgumentNullException>(() => npc.GetX());
> }
> ```

> [!TIP]
> When provided with a <xref:Werecodent.CreateAndFake.Design.Randomization.SeededRandom> untouched by parallelism, results will be deterministic and repeatable with same starting seed. This can be used to consistently replicate issues or behavior.
