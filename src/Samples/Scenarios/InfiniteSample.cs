using Werecodent.CreateAndFake.Design.Content;
using Werecodent.CreateAndFake.Design.Types;

namespace Werecodent.CreateAndFake.Samples.Scenarios;

[ValidSample, ExcludeFromCreateAndFake]
public sealed class InfiniteSample
{
    public int Id { get; set; }

    public InfiniteSample? Hole { get; set; }

    public override string ToString()
    {
        return GenericConverter.ExpandName(GetType());
    }
}
