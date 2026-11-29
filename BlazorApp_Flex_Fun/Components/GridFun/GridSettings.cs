using System.Text;

namespace BlazorApp_Flex_Fun.Components.GridFun;

public class GridSettings
{
    public int GridWidth { get; set; } = 42;
    public int GridHeight { get; set; } = 42;

    public string ToCss()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("border: 2px solid #fbee00;");
        sb.Append($"width:{GridWidth}px; height:{GridHeight}px;");
        return sb.ToString();
    }
}
