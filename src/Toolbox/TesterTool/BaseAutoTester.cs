using Werecodent.CreateAndFake.AsserterTool;
using Werecodent.CreateAndFake.Design.Comparisons;
using Werecodent.CreateAndFake.Design.Content;
using Werecodent.CreateAndFake.Design.Exceptions;
using Werecodent.CreateAndFake.Design.Types;
using Werecodent.CreateAndFake.ValuerTool;

namespace Werecodent.CreateAndFake.TesterTool;

#pragma warning disable CA1707, VSTHRD200 // Match test format.

/// <summary>Automatically configures and runs common tests.</summary>
/// <param name="testType"><see cref="Type"/> under test.</param>
public abstract class BaseAutoTester(Type testType)
{
    /// <summary>Modifications of the <see cref="ITester"/>'s options to apply for the tests.</summary>
    protected virtual TesterMod? OptionConfiguration { get; } = null;

    /// <summary>Determines the behavior for <see cref="Tester_ValueEqualityOverrideCheck"/>.</summary>
    /// <remarks>
    ///     <list type="bullet">
    ///         <item><see langword="true"/> = <see cref="ITester.VerifyValueEqualityAsync"/></item>
    ///         <item><see langword="false"/> = <see cref="ITester.VerifyEqualsMatchesHashCodesAsync"/></item>
    ///     </list>
    /// </remarks>
    /// <value><see langword="true"/></value>
    protected virtual bool EqualsOverrideUsesFullValueEquality { get; } = true;

    /// <summary>Reflection tools used to run the tests.</summary>
    /// <value><c>Tools.Source</c></value>
    protected virtual IToolSet AutoTools => Tools.Source;

    /// <inheritdoc cref="TypeDescriber"/>
    protected TypeDescriber TestTypeDescriber { get; } = TypeDescriber.For(testType);

    /// <summary>Verifies nulls are guarded on the type.</summary>
    /// <remarks>Uses: <see cref="ITester.PreventsNullRefExceptionAsync"/></remarks>
    /// <returns>A <see cref="Task"/> that represents the asynchronous operation.</returns>
    public abstract Task Tester_GuardsNulls();

    /// <param name="canceler">Aborts execution if triggered.</param>
    /// <inheritdoc cref="Tester_GuardsNulls"/>
    protected virtual async Task GuardsNullsImplementation(CancellationToken canceler)
    {
        try
        {
            await AutoTools
                .Tester.PreventsNullRefExceptionAsync(testType, canceler, OptionConfiguration)
                .ConfigureAwait(false);
        }
        catch (Exception e)
        {
            throw new AutoTesterFailureException(GetType(), e);
        }
    }

    /// <summary>Verifies mutations are prevented on the type.</summary>
    /// <remarks>Uses: <see cref="ITester.PreventsNullRefExceptionAsync"/></remarks>
    /// <returns>A <see cref="Task"/> that represents the asynchronous operation.</returns>
    public abstract Task Tester_NoParameterMutation();

    /// <param name="canceler">Aborts execution if triggered.</param>
    /// <inheritdoc cref="Tester_NoParameterMutation"/>
    protected virtual async Task NoParameterMutationImplementation(CancellationToken canceler)
    {
        try
        {
            await AutoTools
                .Tester.PreventsParameterMutationAsync(testType, canceler, OptionConfiguration)
                .ConfigureAwait(false);
        }
        catch (Exception e)
        {
            throw new AutoTesterFailureException(GetType(), e);
        }
    }

    /// <summary>Verifies proper value equality rules.</summary>
    /// <remarks>Control via: <see cref="EqualsOverrideUsesFullValueEquality"/></remarks>
    public abstract Task Tester_ValueEqualityOverrideCheck();

    /// <inheritdoc cref="Tester_ValueEqualityOverrideCheck"/>
    protected virtual async Task ValueEqualityOverrideCheckImplementation(
        CancellationToken canceler
    )
    {
        if (
            !testType.IsEnum
            && (
                testType.GetMethod(nameof(Equals), [typeof(object)])!.DeclaringType
                    != typeof(object)
                || TestTypeDescriber.Inherits<IAsyncValueEquatable>()
                || TestTypeDescriber.Inherits<IValueEquatable>()
                || TestTypeDescriber.Inherits<IValuerAsyncComparable>()
                || TestTypeDescriber.Inherits<IValuerEquatable>()
            )
        )
        {
            try
            {
                if (EqualsOverrideUsesFullValueEquality)
                {
                    await AutoTools
                        .Tester.VerifyValueEqualityAsync(testType, canceler, OptionConfiguration)
                        .ConfigureAwait(false);
                }
                else
                {
                    await AutoTools
                        .Tester.VerifyEqualsMatchesHashCodesAsync(
                            testType,
                            canceler,
                            OptionConfiguration
                        )
                        .ConfigureAwait(false);
                }
            }
            catch (Exception e)
            {
                throw new AutoTesterFailureException(GetType(), e);
            }
        }
    }

    /// <summary>Validates the type is fully compatible with the framework as configured.</summary>
    /// <remarks>
    ///     Includes randomization, mutation, duplication, equality and faking.
    ///     Uses: <see cref="ITester.VerifyToolSetSupportAsync(Type,CancellationToken,TesterMod)"/>
    /// </remarks>
    /// <returns>A <see cref="Task"/> that represents the asynchronous operation.</returns>
    public abstract Task Tester_ToolSupport();

    /// <param name="canceler">Aborts execution if triggered.</param>
    /// <inheritdoc cref="Tester_ToolSupport"/>
    protected virtual async Task ToolSupportImplementation(CancellationToken canceler)
    {
        if (!TestTypeDescriber.IsStatic())
        {
            try
            {
                await AutoTools
                    .Tester.VerifyToolSetSupportAsync(testType, canceler, OptionConfiguration)
                    .ConfigureAwait(false);
            }
            catch (Exception e)
            {
                throw new AutoTesterFailureException(GetType(), e);
            }
        }
    }

    /// <summary>
    ///     Allows manual inspection of <see cref="object.ToString"/> when
    ///     <see cref="AsserterOptions.TriggerFailureForDebugAsserts"/> is set.
    /// </summary>
    /// <remarks>Uses: <see cref="IAsserter.Debug(string?)"/></remarks>
    public abstract Task Tester_Debug_ToString();

    /// <inheritdoc cref="Tester_Debug_ToString"/>
    protected virtual async Task DebugToStringImplementation()
    {
        if (!TestTypeDescriber.IsStatic())
        {
            TesterOptions localOptions = OptionConfiguration?.Invoke(AutoTools.Tester.Options)
                ?? AutoTools.Tester.Options;

            object? instance = null;
            try
            {
                if (localOptions.InjectionValues.Length > 0)
                {
                    instance = AutoTools.Randomizer.Inject(testType, localOptions.InjectionValues);
                }
                else
                {
                    instance = AutoTools.Randomizer.Create(testType);
                }
                AutoTools.Asserter.Debug(instance.ToString());
            }
            catch (Exception e)
            {
                throw new AutoTesterFailureException(GetType(), e);
            }
            finally
            {
                await Disposer.CleanupAsync(instance).ConfigureAwait(false);
            }
        }
    }
}

#pragma warning restore
