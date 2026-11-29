# Valuer

## Overview

Tool to compare objects by value via reflection if needed. Useful for checking equality between objects without having to write default equality overrides manually.

API Specification: <xref:Werecodent.CreateAndFake.ValuerTool.IValuer>

Options: <xref:Werecodent.CreateAndFake.ValuerTool.ValuerOptions>

> ### Important Types
> 
> * <xref:Werecodent.CreateAndFake.ValuerTool.Engine.ICompareHint> - Customizes <xref:Werecodent.CreateAndFake.ValuerTool.Valuer> behavior for a specific <xref:System.Type>.
> * <xref:Werecodent.CreateAndFake.ValuerTool.Engine.ComparePriority> - Values specifying running order for dynamically loaded hints. Use to set an appropriate <xref:Werecodent.CreateAndFake.Design.Tooling.IToolHint.EnginePriority?displayProperty=nameWithType>.
> * <xref:Werecodent.CreateAndFake.Design.Comparisons.IValueEquatable> - Specifies an instance provides value equality itself. <xref:System.Type> in the `Werecodent.CreateAndFake.Design` package that is suitable for code assemblies. Automatically compatible with the <xref:Werecodent.CreateAndFake.ValuerTool.Valuer>.
> * <xref:Werecodent.CreateAndFake.Design.Comparisons.IAsyncValueEquatable> - Specifies an instance provides value equality itself in asynchronous contexts. <xref:System.Type> in the `Werecodent.CreateAndFake.Design` package that is suitable for code assemblies. Automatically compatible with the <xref:Werecodent.CreateAndFake.ValuerTool.Valuer>.
> * <xref:Werecodent.CreateAndFake.ValuerTool.IValuerEquatable> - Specifies an instance provides value equality itself with the help of the <xref:Werecodent.CreateAndFake.ValuerTool.Valuer> (passed in as a parameter) for internal data. Automatically compatible with the <xref:Werecodent.CreateAndFake.ValuerTool.Valuer>.
> * <xref:Werecodent.CreateAndFake.ValuerTool.Difference> - Vehicle the <xref:Werecodent.CreateAndFake.ValuerTool.Valuer> uses to express found differences between an expected vs actual states.
> * <xref:Werecodent.CreateAndFake.ValuerTool.IValuerComparable> - Specifies an instance can compare for <xref:Werecodent.CreateAndFake.ValuerTool.Difference>s itself with the help of the <xref:Werecodent.CreateAndFake.ValuerTool.Valuer> (passed in as a parameter) for internal data. Automatically compatible with the <xref:Werecodent.CreateAndFake.ValuerTool.Valuer>.
> * <xref:Werecodent.CreateAndFake.ValuerTool.IValuerAsyncComparable> - Specifies an instance can compare for <xref:Werecodent.CreateAndFake.ValuerTool.Difference>s itself in asynchronous contexts with the help of the <xref:Werecodent.CreateAndFake.ValuerTool.Valuer> (passed in as a parameter) for internal data. Automatically compatible with the <xref:Werecodent.CreateAndFake.ValuerTool.Valuer>.

As a hint based tool, <xref:Werecodent.CreateAndFake.ValuerTool.Valuer> behavior is customizable via implementing an <xref:Werecodent.CreateAndFake.ValuerTool.Engine.ICompareHint> class. With the default configuration, all found hints in the test assembly are loaded into the tool.

> [!TIP]
> It is recommended to use the [Asserter](~/pages/tools/Asserter.md) tool to test value equality, as it provides detailed failure messages to help debug. Only when the comparison result shouldn't end with a test failure should the <xref:Werecodent.CreateAndFake.ValuerTool.Valuer> be used to compare values.
