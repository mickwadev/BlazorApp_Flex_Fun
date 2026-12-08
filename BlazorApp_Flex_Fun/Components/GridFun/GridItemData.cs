using System.Text;

namespace BlazorApp_Flex_Fun.Components.GridFun;

public class GridItemData
{
    public required int Id { get; set; }
    public required string Content { get; set; }

    public SelfAlignment JustifySelf { get; set; } = SelfAlignment.Initial;

    public SelfAlignment AlignSelf { get; set; } = SelfAlignment.Initial;

    public string ToCss()
    {
        StringBuilder sb = new StringBuilder();
        {
            if(AlignSelf != SelfAlignment.Initial)
            {
                sb.Append($"align-self: { FlexHelpers.EnumToCss(AlignSelf)};");
            }

            if(JustifySelf != SelfAlignment.Initial)
            {
                sb.Append($"justify-self: {FlexHelpers.EnumToCss(JustifySelf)}");
            }
            return sb.ToString();
        }
    }
}
