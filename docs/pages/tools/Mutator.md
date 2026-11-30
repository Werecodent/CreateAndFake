# Mutator

## Overview

Tool to modify the state of objects or create variants. Useful for testing behavior under various states.

API Specification: <xref:Werecodent.CreateAndFake.MutatorTool.IMutator>

Options: <xref:Werecodent.CreateAndFake.MutatorTool.MutatorOptions>

> ### Important Types
> 
> * <xref:Werecodent.CreateAndFake.MutatorTool.Engine.IMutateHint> - Customizes <xref:Werecodent.CreateAndFake.MutatorTool.Mutator> behavior for a specific <xref:System.Type>.
> * <xref:Werecodent.CreateAndFake.MutatorTool.Engine.MutatePriority> - Values specifying running order for dynamically loaded hints. Use to set an appropriate <xref:Werecodent.CreateAndFake.Design.Tooling.IToolHint.EnginePriority?displayProperty=nameWithType>.

As a hint based tool, <xref:Werecodent.CreateAndFake.MutatorTool.Mutator> behavior is customizable via implementing an <xref:Werecodent.CreateAndFake.MutatorTool.Engine.IMutateHint> class. With the default configuration, all found hints in the test assembly are loaded into the tool.

## Why Use the Mutator?

The <xref:Werecodent.CreateAndFake.MutatorTool.Mutator> ensures randomized data is unequal by value to a starting instance (referred to as a variant). This is frequently the wanted behavior when randomizing multiple values or a new value for a member. The <xref:Werecodent.CreateAndFake.MutatorTool.Mutator> can also create an instance that shares no values with the starting instance (referred to as a unique). This can enable multi-tenant testing, ensuring applications are keeping sensitive data secure. Finally, the <xref:Werecodent.CreateAndFake.MutatorTool.Mutator> can simply randomly modify an instance's value, which can be helpful with automated testing.

> ### Example
>
> ```csharp
> [Theory, RandomData]
> public static void CollidesWith_FalseWithDifferentPosition(Sprite a, [Copy] Sprite b)
> {
>     b.Position = Tools.Mutator.Variant(a.Position);
> 
>     a.CollidesWith(b).Assert().Is(false);
> }
> ```
