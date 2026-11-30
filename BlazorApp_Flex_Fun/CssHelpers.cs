using BlazorApp_Flex_Fun.Components.GridFun;

namespace BlazorApp_Flex_Fun;

public static class CssHelpers
{
    public static string DisplayUnit(GridUnit unit) => unit == GridUnit.Procent ? "%" : unit.ToString().ToLower();
}
