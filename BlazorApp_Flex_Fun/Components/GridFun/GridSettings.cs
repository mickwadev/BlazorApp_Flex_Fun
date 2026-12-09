using System.Globalization;
using System.Text;

namespace BlazorApp_Flex_Fun.Components.GridFun;

public class GridSettings
{
    public bool UseFixedWidth { get; set; } = true;
    public int GridWidth { get; set; } = 250;

    public bool UseFixedHeight { get; set; } = true;
    public int GridHeight { get; set; } = 250;

    public DimensionType GridAutoFlow { get; set; } = DimensionType.Row;

    public GridJustifyContent JustifyContent { get; set; }
    public GridAlignContent AlignContent { get; set; }
    public GridAlignItems AlignItems { get; set; }
    public GridJustifyItems JustifyItems { get; set; }

    public int ColumnGap { get; set; } = 0;
    public int RowGap { get; set; } = 0;

    public List<GridData> Columns = new()
    {
        new GridData(){Value=42, Unit=GridUnit.Px},
        new GridData(){Value=42, Unit=GridUnit.Px},
        new GridData(){Value=1, Unit=GridUnit.Fr},
        new GridData(){Value=1, Unit=GridUnit.Fr}
    };

    public List<GridData> Rows = new()
    {
        new GridData(){Value = 42, Unit = GridUnit.Px},
        new GridData(){Value = 42, Unit = GridUnit.Px}
    }; 

    public string ToCss()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("border: 2px solid #fbee00;");
        sb.Append("display: grid;");
        if (UseFixedWidth)
        {
            sb.Append($"width:{GridWidth}px;");
        }
        if(UseFixedHeight)
        {
            sb.Append($"height:{GridHeight}px;");
        }
        if(Columns.Count > 0)
        {
            sb.Append($"grid-template-columns: {GetGridTemplateColumns()};");
        }
        if(Rows.Count > 0)
        { 
            sb.Append($"grid-template-rows: {GetGridTemplateRows()};");
        }
        sb.Append($"grid-auto-flow:{FlexHelpers.EnumToCss(GridAutoFlow)};");
        sb.Append($"justify-content: {FlexHelpers.EnumToCss(JustifyContent)};");
        sb.Append($"align-content: {FlexHelpers.EnumToCss(AlignContent)};");
        sb.Append($"justify-items: {FlexHelpers.EnumToCss(JustifyItems)};");
        sb.Append($"align-items: {FlexHelpers.EnumToCss(AlignItems)};");
        if(RowGap > 0 || ColumnGap >0 )  sb.Append(GetGaps());
        return sb.ToString();
    }

    private string GetGridTemplateColumns() => string.Join(" ", Columns.Select(GetCssUnit));
    private string GetGridTemplateRows() => string.Join(" ", Rows.Select(GetCssUnit));

    private string GetCssUnit(GridData d)
    {
        if (d.Unit == GridUnit.Auto) return "auto";
        return $"{d.ToCssValue}{CssHelpers.DisplayUnit(d.Unit)}";
    }

    private string GetGaps() => (RowGap, ColumnGap) switch
    {
        // Jeśli obie są ustawione, to można skrócić do tej postaci:
        ( > 0 , >0) => $"gap: {RowGap}px {ColumnGap}px;",
        ( >0, 0) => $"row-gap: {RowGap}px;",
        (0, >0) => $"column-gap: {ColumnGap}px;",
        _ => "coś nie tak 🤔"
    };
     
}

public class GridData
{
    public double Value { get; set; } = 42;
    public GridUnit Unit { get; set; } = GridUnit.Px;

    public string DisplayUnit => Unit == GridUnit.Procent ? "%" : Unit.ToString().ToLower();

    public string ToCssValue => Value.ToString( GetFormat, CultureInfo.InvariantCulture);

    public double ToScrollStep => Unit switch 
    { 
        GridUnit.Fr  => 0.1, 
        GridUnit.Px => 10,
        GridUnit.Procent =>1,
        _ => 0
    };

    private string GetFormat => Unit switch
    {
        GridUnit.Fr => "0.0",
        GridUnit.Px => "0",
        GridUnit.Procent => "0",
        _ => "0.000"
    };
}

// grid-template-rows i grid-template-columns mają takie same jednostki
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

public enum DimensionType
{
    Column = 1,
    Row = 2
}
