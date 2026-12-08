using System.Text;

namespace BlazorApp_Flex_Fun.Components.GridFun;

public class GridItemData
{
    public required int Id { get; set; }
    public required string Content { get; set; }

    public Self JustifySelf { get; set; } = Self.Initial;

    public Self AlignSelf { get; set; } = Self.Initial;

    public string ToCss()
    {
        StringBuilder sb = new StringBuilder();
        {
            if(AlignSelf != Self.Initial)
            {
                sb.Append($"align-self: { FlexHelpers.EnumToCss(AlignSelf)};");
            }

            if(JustifySelf != Self.Initial)
            {
                sb.Append($"justify-self: {FlexHelpers.EnumToCss(JustifySelf)}");
            }
            return sb.ToString();
        }
    }
}
