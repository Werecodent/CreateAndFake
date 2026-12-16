using Werecodent.CreateAndFake.AsserterTool.Categories;
using Werecodent.CreateAndFake.Design;

namespace Werecodent.CreateAndFake.AsserterTool;

/// <inheritdoc cref="IAsserter"/>
public partial class Asserter : IAsserterString
{
    /// <inheritdoc/>
    public virtual void Contains(int count, string content, string? text, string? details = null)
    {
        Contains(count, content, text, Unconfigured, details);
    }

    /// <inheritdoc/>
    public virtual void Contains(
        int count,
        string content,
        string? text,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        AsserterOptions localOptions = ApplyConfiguration(optionConfiguration);

        int found = 0;
        int position = 0;

        for (int i = 0; text != null && position < text.Length; i++)
        {
            ArgumentGuard.ThrowUponIterationLimit(i, localOptions.Design.IterationLimit);

            position = text.IndexOf(content, position, localOptions.ComparisonModeForStringAsserts);

            if (position == -1)
            {
                break;
            }

            found++;
            position++;
        }

        if (count != found)
        {
            throw new AssertException(
                $"Expected '{count}' instances of '{content}', but was '{found}'.",
                details,
                localOptions.Gen.InitialSeed,
                text
            );
        }
    }

    /// <inheritdoc/>
    public virtual void Contains(string content, string? text, string? details = null)
    {
        Contains(content, text, Unconfigured, details);
    }

    /// <inheritdoc/>
    public virtual void Contains(
        string content,
        string? text,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        AsserterOptions localOptions = ApplyConfiguration(optionConfiguration);
        if (
            text == null
            || text.IndexOf(content, localOptions.ComparisonModeForStringAsserts) == -1
        )
        {
            throw new AssertException(
                $"Text was missing '{content}'.",
                details,
                localOptions.Gen.InitialSeed,
                text
            );
        }
    }

    /// <inheritdoc/>
    public virtual void ContainsNot(string content, string? text, string? details = null)
    {
        ContainsNot(content, text, Unconfigured, details);
    }

    /// <inheritdoc/>
    public virtual void ContainsNot(
        string content,
        string? text,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        Contains(0, content, text, optionConfiguration, details);
    }

    /// <inheritdoc/>
    public void StartsWith(char content, string? text, string? details = null)
    {
        StartsWith(content, text, Unconfigured, details);
    }

    /// <inheritdoc/>
    public void StartsWith(
        char content,
        string? text,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        StartsWith(content.ToString(), text, optionConfiguration, details);
    }

    /// <inheritdoc/>
    public virtual void StartsWith(string content, string? text, string? details = null)
    {
        StartsWith(content, text, Unconfigured, details);
    }

    /// <inheritdoc/>
    public virtual void StartsWith(
        string content,
        string? text,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        AsserterOptions localOptions = ApplyConfiguration(optionConfiguration);
        if (text?.StartsWith(content, localOptions.ComparisonModeForStringAsserts) != true)
        {
            throw new AssertException(
                $"Text did not start with '{content}'.",
                details,
                localOptions.Gen.InitialSeed,
                text
            );
        }
    }

    /// <inheritdoc/>
    public void StartsNotWith(char content, string? text, string? details = null)
    {
        StartsNotWith(content, text, Unconfigured, details);
    }

    /// <inheritdoc/>
    public void StartsNotWith(
        char content,
        string? text,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        StartsNotWith(content.ToString(), text, optionConfiguration, details);
    }

    /// <inheritdoc/>
    public virtual void StartsNotWith(string content, string? text, string? details = null)
    {
        StartsNotWith(content, text, Unconfigured, details);
    }

    /// <inheritdoc/>
    public virtual void StartsNotWith(
        string content,
        string? text,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        AsserterOptions localOptions = ApplyConfiguration(optionConfiguration);
        if (text?.StartsWith(content, localOptions.ComparisonModeForStringAsserts) == true)
        {
            throw new AssertException(
                $"Text started with '{content}'.",
                details,
                localOptions.Gen.InitialSeed,
                text
            );
        }
    }

    /// <inheritdoc/>
    public void EndsWith(char content, string? text, string? details = null)
    {
        EndsWith(content, text, Unconfigured, details);
    }

    /// <inheritdoc/>
    public void EndsWith(
        char content,
        string? text,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        EndsWith(content.ToString(), text, optionConfiguration, details);
    }

    /// <inheritdoc/>
    public virtual void EndsWith(string content, string? text, string? details = null)
    {
        EndsWith(content, text, Unconfigured, details);
    }

    /// <inheritdoc/>
    public virtual void EndsWith(
        string content,
        string? text,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        AsserterOptions localOptions = ApplyConfiguration(optionConfiguration);
        if (text?.EndsWith(content, localOptions.ComparisonModeForStringAsserts) != true)
        {
            throw new AssertException(
                $"Text did not end with '{content}'.",
                details,
                localOptions.Gen.InitialSeed,
                text
            );
        }
    }

    /// <inheritdoc/>
    public void EndsNotWith(char content, string? text, string? details = null)
    {
        EndsNotWith(content, text, Unconfigured, details);
    }

    /// <inheritdoc/>
    public void EndsNotWith(
        char content,
        string? text,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        EndsNotWith(content.ToString(), text, optionConfiguration, details);
    }

    /// <inheritdoc/>
    public virtual void EndsNotWith(string content, string? text, string? details = null)
    {
        EndsNotWith(content, text, Unconfigured, details);
    }

    /// <inheritdoc/>
    public virtual void EndsNotWith(
        string content,
        string? text,
        AsserterMod? optionConfiguration,
        string? details = null
    )
    {
        AsserterOptions localOptions = ApplyConfiguration(optionConfiguration);
        if (text?.EndsWith(content, localOptions.ComparisonModeForStringAsserts) == true)
        {
            throw new AssertException(
                $"Text ended with '{content}'.",
                details,
                localOptions.Gen.InitialSeed,
                text
            );
        }
    }
}
