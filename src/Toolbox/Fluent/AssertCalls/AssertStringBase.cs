using Werecodent.CreateAndFake.AsserterTool;
using Werecodent.CreateAndFake.AsserterTool.Categories;
using Werecodent.CreateAndFake.Fluent.Chaining;

namespace Werecodent.CreateAndFake.Fluent.AssertCalls;

#pragma warning disable CA1307, CA1310 // Not available for all .NET versions.

/// <summary>Handles common <see cref="string"/> assertion calls.</summary>
/// <param name="text"><inheritdoc cref="Text" path="/summary"/></param>
/// <inheritdoc cref="AssertEnumerableBase{T}"/>
public abstract class AssertStringBase<T>(IAsserter asserter, string? text)
    : AssertEnumerableBase<T>(asserter, text)
    where T : AssertStringBase<T>
{
    /// <summary>Text to run assertion checks with.</summary>
    protected string? Text { get; } = text;

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.Contains(int,string,string,string)"/>
    public virtual AssertChainer<T> Contains(int count, string content, string? details = null)
    {
        Asserter.Contains(count, content, Text, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.Contains(int,string,string,AsserterMod,string)"/>
    public virtual AssertChainer<T> Contains(
        int count,
        string content,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        Asserter.Contains(count, content, Text, optionConfiguration, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.Contains(string,string,string)"/>
    public virtual AssertChainer<T> Contains(string content, string? details = null)
    {
        Asserter.Contains(content, Text, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.Contains(string,string,AsserterMod,string)"/>
    public virtual AssertChainer<T> Contains(
        string content,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        Asserter.Contains(content, Text, optionConfiguration, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.ContainsNot(string,string,string)"/>
    public virtual AssertChainer<T> ContainsNot(string content, string? details = null)
    {
        Asserter.ContainsNot(content, Text, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.ContainsNot(string,string,AsserterMod,string)"/>
    public virtual AssertChainer<T> ContainsNot(
        string content,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        Asserter.ContainsNot(content, Text, optionConfiguration, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.StartsWith(char,string,string)"/>
    public virtual AssertChainer<T> StartsWith(char content, string? details = null)
    {
        Asserter.StartsWith(content, Text, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.StartsWith(char,string,AsserterMod,string)"/>
    public virtual AssertChainer<T> StartsWith(
        char content,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        Asserter.StartsWith(content, Text, optionConfiguration, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.StartsWith(string,string,string)"/>
    public virtual AssertChainer<T> StartsWith(string content, string? details = null)
    {
        Asserter.StartsWith(content, Text, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.StartsWith(string,string,AsserterMod,string)"/>
    public virtual AssertChainer<T> StartsWith(
        string content,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        Asserter.StartsWith(content, Text, optionConfiguration, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.StartsNotWith(char,string,string)"/>
    public virtual AssertChainer<T> StartsNotWith(char content, string? details = null)
    {
        Asserter.StartsNotWith(content, Text, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.StartsNotWith(char,string,AsserterMod,string)"/>
    public virtual AssertChainer<T> StartsNotWith(
        char content,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        Asserter.StartsNotWith(content, Text, optionConfiguration, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.StartsNotWith(string,string,string)"/>
    public virtual AssertChainer<T> StartsNotWith(string content, string? details = null)
    {
        Asserter.StartsNotWith(content, Text, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.StartsNotWith(string,string,AsserterMod,string)"/>
    public virtual AssertChainer<T> StartsNotWith(
        string content,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        Asserter.StartsNotWith(content, Text, optionConfiguration, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.EndsWith(char,string,string)"/>
    public virtual AssertChainer<T> EndsWith(char content, string? details = null)
    {
        Asserter.EndsWith(content, Text, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.EndsWith(char,string,AsserterMod,string)"/>
    public virtual AssertChainer<T> EndsWith(
        char content,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        Asserter.EndsWith(content, Text, optionConfiguration, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.EndsWith(string,string,string)"/>
    public virtual AssertChainer<T> EndsWith(string content, string? details = null)
    {
        Asserter.EndsWith(content, Text, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.EndsWith(string,string,AsserterMod,string)"/>
    public virtual AssertChainer<T> EndsWith(
        string content,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        Asserter.EndsWith(content, Text, optionConfiguration, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.EndsNotWith(char,string,string)"/>
    public virtual AssertChainer<T> EndsNotWith(char content, string? details = null)
    {
        Asserter.EndsNotWith(content, Text, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.EndsNotWith(char,string,AsserterMod,string)"/>
    public virtual AssertChainer<T> EndsNotWith(
        char content,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        Asserter.EndsNotWith(content, Text, optionConfiguration, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.EndsNotWith(string,string,string)"/>
    public virtual AssertChainer<T> EndsNotWith(string content, string? details = null)
    {
        Asserter.EndsNotWith(content, Text, details);
        return ToChainer();
    }

    /// <returns><inheritdoc cref="AssertObjectBase{T}.ToChainer" path="/returns"/></returns>
    /// <inheritdoc cref="IAsserterString.EndsNotWith(string,string,AsserterMod,string)"/>
    public virtual AssertChainer<T> EndsNotWith(
        string content,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        Asserter.EndsNotWith(content, Text, optionConfiguration, details);
        return ToChainer();
    }
}

#pragma warning restore
