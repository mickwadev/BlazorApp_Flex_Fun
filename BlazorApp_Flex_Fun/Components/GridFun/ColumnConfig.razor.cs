using BlazorApp_Flex_Fun.Components.GridFun;

namespace BlazorApp_Flex_Fun.Components;

public partial class ColumnConfig
{
    public string DisplayUnit(GridUnit unit) => unit == GridUnit.Procent? "%" : unit.ToString().ToLower();
}
