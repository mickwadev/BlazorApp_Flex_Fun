using System.Text;

namespace BlazorApp_Flex_Fun.Components.GridFun;

public class GridSettings
{
    public int GridWidth { get; set; } = 250;
    public int GridHeight { get; set; } = 250;

    public List<ColumnData> Columns = new()
    {
        new ColumnData(){Value=20, Unit=GridUnit.Px},
        new ColumnData(){Value=20, Unit=GridUnit.Px},
        new ColumnData(){Value=1, Unit=GridUnit.Fr},
        new ColumnData(){Value=1, Unit=GridUnit.Fr}
    };

    public string ToCss()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("border: 2px solid #fbee00;");
        sb.Append("display: grid;");
        sb.Append($"width:{GridWidth}px; height:{GridHeight}px;");
        sb.Append($"grid-template-columns: {GetGridTemplateColumns()};");
        return sb.ToString();
    }

    private string GetGridTemplateColumns() => string.Join(" ", Columns.Select(c => $"{c.Value}{CssHelpers.DisplayUnit(c.Unit)}" ));
}

public class ColumnData
{
    public int Value { get; set; } = 20;
    public GridUnit Unit { get; set; } = GridUnit.Px;

    public string DisplayUnit => Unit == GridUnit.Procent ? "%" : Unit.ToString().ToLower();
}
public enum GridUnit
{
    Px = 1,
    Fr = 2,
    Em = 3,
    Rem = 4,
    Procent = 5,
    Vh = 6,
    Auto = 7
}

public enum ColumnOperation
{
    Add = 1,
    Remove = 2
}
