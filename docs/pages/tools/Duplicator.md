# Duplicator

## Overview

Tool to deep clone objects. Useful for tracking mutations by comparing against the created clones.

API Specification: <xref:Werecodent.CreateAndFake.DuplicatorTool.IDuplicator>

Options: <xref:Werecodent.CreateAndFake.DuplicatorTool.DuplicatorOptions>

> ### Important Types
> 
> * <xref:Werecodent.CreateAndFake.DuplicatorTool.Engine.ICopyHint> - Customizes <xref:Werecodent.CreateAndFake.DuplicatorTool.Duplicator> behavior for a specific <xref:System.Type>.
> * <xref:Werecodent.CreateAndFake.DuplicatorTool.Engine.CopyPriority> - Values specifying running order for dynamically loaded hints. Use to set an appropriate <xref:Werecodent.CreateAndFake.Design.Tooling.IToolHint.EnginePriority?displayProperty=nameWithType>.
> * <xref:Werecodent.CreateAndFake.Design.Comparisons.IDeepCloneable`1> - Specifies an instance can deep clone itself. <xref:System.Type> in the `Werecodent.CreateAndFake.Design` package that is suitable for code assemblies. Automatically compatible with the <xref:Werecodent.CreateAndFake.DuplicatorTool.Duplicator>.
> * <xref:Werecodent.CreateAndFake.DuplicatorTool.IDuplicatable`1> - Specifies an instance can deep clone itself with the help of the <xref:Werecodent.CreateAndFake.DuplicatorTool.Duplicator> (passed in as a parameter) for internal data. Automatically compatible with the <xref:Werecodent.CreateAndFake.DuplicatorTool.Duplicator>.

As a hint based tool, <xref:Werecodent.CreateAndFake.DuplicatorTool.Duplicator> behavior is customizable via implementing an <xref:Werecodent.CreateAndFake.DuplicatorTool.Engine.ICopyHint> class. With the default configuration, all found hints in the test assembly are loaded into the tool.

## Why Use the Duplicator?

The <xref:Werecodent.CreateAndFake.DuplicatorTool.Duplicator> effectively stores the current state of an instance. This provides a comparison point to check if the instance is mutated in the future, or enables repeating the same behavior regardless of mutations. This is extremely helpful in conjunction with randomized data, as randomized state can be difficult to recreate otherwise.

> ### Example
>
> ```csharp
> [Theory, RandomData]
> public static void CollidesWith_TrueWithSamePosition(Sprite a, Sprite b)
> {
>     b.Position = Tools.Duplicator.Copy(a.Position);
> 
>     a.CollidesWith(b).Assert().Is(true);
> }
> ```
