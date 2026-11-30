namespace BlazorApp_Flex_Fun.Components.GridFun;

public partial class ColumnConfig
{
    public string DisplayUnit(GridUnit unit) => unit == GridUnit.Procent? "%" : unit.ToString().ToLower();
}
