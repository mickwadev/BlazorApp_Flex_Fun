using System.Text;

namespace BlazorApp_Flex_Fun.Components.GridFun;

public class GridItemData
{
    public required int Id { get; set; }
    public required string Content { get; set; }

    public SelfAlignment JustifySelf { get; set; } = SelfAlignment.Auto;

    public SelfAlignment AlignSelf { get; set; } = SelfAlignment.Auto;

    public int FontSize { get; set; } = 16;

    public string ToCss()
    {
        StringBuilder sb = new StringBuilder();
        {
            if(AlignSelf != SelfAlignment.Auto)
            {
                sb.Append($"align-self: { FlexHelpers.EnumToCss(AlignSelf)};");
            }

            if(JustifySelf != SelfAlignment.Auto)
            {
                sb.Append($"justify-self: {FlexHelpers.EnumToCss(JustifySelf)};");
            }

            sb.Append($"font-size: {FontSize}px");
            return sb.ToString();
        }
    }
}
