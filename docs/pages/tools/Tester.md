# Tester

## Overview

Automates common tests.

API Specification: <xref:Werecodent.CreateAndFake.TesterTool.ITester>

Options: <xref:Werecodent.CreateAndFake.TesterTool.TesterOptions>

> ### Important Types
> 
> * <xref:Werecodent.CreateAndFake.TesterTool.BaseAssemblyTester> - Automation implementation to be inherited by test frameworks.
> * <xref:Werecodent.CreateAndFake.TesterTool.BaseAutoTester`1> - Automation implementation to be inherited by test frameworks.
> * <xref:Werecodent.CreateAndFake.TesterTool.BaseAutoTester> - Automation implementation to be inherited by test frameworks.

> [!NOTE]
> Automated testing has a dedicated documentation pages here: [AssemblyTester](~/pages/automation/AssemblyTester.md) & [AutoTester](~/pages/automation/AutoTester.md)

## Why Use the Tester?

Usually the <xref:Werecodent.CreateAndFake.TesterTool.Tester> is used via its associated automated testers, but methods can be called manually as well. Additionally, there are a few methods not used in the automated testers that can be used:

> ### Extra Automation Behavior 
>
> * `PassthroughWithNoExceptionsAsync` - Verifies no exceptions are thrown on any method when using injection and random data. Verify useful for automatically testing classes with methods that simply call another layer in layered architectures.
> * `VerifySupportsCancellationAsync` - Ensures methods that produce yielded <xref:System.Collections.Generic.IAsyncEnumerable`1> results cancel execution and throw upon their <xref:System.Threading.CancellationToken> canceled at various points.
> * `VerifyXmlSerialization` - Serialization and deserialization test for XML.
> * `VerifyJsonSerialization` - Serialization and deserialization test for JSON.

> [!WARNING]
> Many <xref:Werecodent.CreateAndFake.TesterTool.Tester> methods are not trivial and can be relatively slow.
