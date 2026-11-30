# Runner

## Overview

Tool for generating method data and running them. Tool for generating method data and running them.

API Specification: <xref:Werecodent.CreateAndFake.RunnerTool.IRunner>

Options: <xref:Werecodent.CreateAndFake.RunnerTool.RunnerOptions>

> ### Important Types
> 
> * <xref:Werecodent.CreateAndFake.RunnerTool.MethodCallWrapper> - Bundles a method with parameter data to be used calling that method.
> * <xref:Werecodent.CreateAndFake.RunnerTool.RunResult> - Wrapped results from the <xref:Werecodent.CreateAndFake.RunnerTool.Runner> calling a method.
> * <xref:Werecodent.CreateAndFake.RunnerTool.RunResults> - Wrapped results from the <xref:Werecodent.CreateAndFake.RunnerTool.Runner> calling a series of methods.
> * <xref:Werecodent.CreateAndFake.RunnerTool.Attributes.ParameterHintAttribute> - Base test attribute that enables customizable test attributes. Can be implemented and used like any other test attribute in the framework.
> * <xref:Werecodent.CreateAndFake.RunnerTool.Attributes.BaseCapAttribute> - Test attribute implementation to be inherited by test frameworks.
> * <xref:Werecodent.CreateAndFake.RunnerTool.Attributes.BaseCopyAttribute> - Test attribute implementation to be inherited by test frameworks.
> * <xref:Werecodent.CreateAndFake.RunnerTool.Attributes.BaseFakeAttribute> - Test attribute implementation to be inherited by test frameworks.
> * <xref:Werecodent.CreateAndFake.RunnerTool.Attributes.BaseInjectAttribute> - Test attribute implementation to be inherited by test frameworks.
> * <xref:Werecodent.CreateAndFake.RunnerTool.Attributes.BaseSizeAttribute> - Test attribute implementation to be inherited by test frameworks.
> * <xref:Werecodent.CreateAndFake.RunnerTool.Attributes.BaseStubAttribute> - Test attribute implementation to be inherited by test frameworks.
> * <xref:Werecodent.CreateAndFake.RunnerTool.Attributes.BaseUniqueAttribute> - Test attribute implementation to be inherited by test frameworks.

> [!NOTE]
> Test attributes have a dedicated documentation page here: [Test Attributes](~/pages/essentials/TestAttributes.md)

## Why Use the Runner?

The <xref:Werecodent.CreateAndFake.RunnerTool.Runner> is crucial in building automated tests, being able to generate the data for methods and running them.
