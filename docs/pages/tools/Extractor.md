# Extractor

## Overview

Tool to flatten the contents of objects. Useful for determining what data is shared among objects.

API Specification: <xref:Werecodent.CreateAndFake.ExtractorTool.IExtractor>

Options: <xref:Werecodent.CreateAndFake.ExtractorTool.ExtractorOptions>

> ### Important Types
> 
> * <xref:Werecodent.CreateAndFake.ExtractorTool.Engine.IExtractHint> - Customizes <xref:Werecodent.CreateAndFake.ExtractorTool.Extractor> behavior for a specific <xref:System.Type>.
> * <xref:Werecodent.CreateAndFake.ExtractorTool.Engine.ExtractPriority> - Values specifying running order for dynamically loaded hints. Use to set an appropriate <xref:Werecodent.CreateAndFake.Design.Tooling.IToolHint.EnginePriority?displayProperty=nameWithType>.
> * <xref:Werecodent.CreateAndFake.Design.Comparisons.IExtractable> - Specifies an instance can extract its own contents. <xref:System.Type> in the `Werecodent.CreateAndFake.Design` package that is suitable for code assemblies. Automatically compatible with the <xref:Werecodent.CreateAndFake.ExtractorTool.Extractor>.
> * <xref:Werecodent.CreateAndFake.ExtractorTool.IContentMap> - Extracted content of an object.
> * <xref:Werecodent.CreateAndFake.ExtractorTool.IAsyncContentMap> - Extracted content of an object with asynchronous context support.

As a hint based tool, <xref:Werecodent.CreateAndFake.ExtractorTool.Extractor> behavior is customizable via implementing an <xref:Werecodent.CreateAndFake.ExtractorTool.Engine.IExtractHint> class. With the default configuration, all found hints in the test assembly are loaded into the tool.

> [!TIP]
> It is recommended to use the [Asserter](~/pages/tools/Asserter.md) tool to test for uniqueness, as it provides detailed failure messages to help debug. Only when the flattened data is intended for another purpose besides comparisons should the <xref:Werecodent.CreateAndFake.ExtractorTool.Extractor> be used to get that data.
