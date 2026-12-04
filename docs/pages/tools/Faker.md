# Faker

## Overview

Tool to simulate behavior via stubs/mocks. Useful for testing in isolation from dependencies.

API Specification: <xref:Werecodent.CreateAndFake.FakerTool.IFaker>

Options: <xref:Werecodent.CreateAndFake.FakerTool.FakerOptions>

> ### Important Types
> 
> * <xref:Werecodent.CreateAndFake.FakerTool.Engine.IFakeHint> - Customizes <xref:Werecodent.CreateAndFake.FakerTool.Faker> behavior for a specific <xref:System.Type>.
> * <xref:Werecodent.CreateAndFake.FakerTool.Engine.FakePriority> - Values specifying running order for dynamically loaded hints. Use to set an appropriate <xref:Werecodent.CreateAndFake.Design.Tooling.IToolHint.EnginePriority?displayProperty=nameWithType>.
> * <xref:Werecodent.CreateAndFake.FakerTool.Proxy.IFaked> - Interface for all fakes produced by the tool.
> * <xref:Werecodent.CreateAndFake.FakerTool.Proxy.FakeMetaProvider> - Proxy and manager for the fake behavior.
> * <xref:Werecodent.CreateAndFake.FakerTool.Fake`1> - Wrapper for <xref:Werecodent.CreateAndFake.FakerTool.Proxy.IFaked> instances providing binding behavior via delegates.
> * <xref:Werecodent.CreateAndFake.FakerTool.Fake> - Wrapper for <xref:Werecodent.CreateAndFake.FakerTool.Proxy.IFaked> instances providing binding behavior via names.
> * <xref:Werecodent.CreateAndFake.FakerTool.Injected`1> - An instance dynamically constructed with fakes and provides access to each of those fakes.

As a hint based tool, <xref:Werecodent.CreateAndFake.FakerTool.Faker> behavior is customizable via implementing an <xref:Werecodent.CreateAndFake.FakerTool.Engine.IFakeHint> class. With the default configuration, all found hints in the test assembly are loaded into the tool.

> [!NOTE]
> Faking has a dedicated documentation page here: [Fakes & Stubs & Mocks](~/pages/essentials/FakesStubsMocks.md)
