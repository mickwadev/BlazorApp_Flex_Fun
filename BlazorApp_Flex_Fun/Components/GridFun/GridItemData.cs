namespace BlazorApp_Flex_Fun.Components.GridFun;

public class GridItemData
{
    public required int Id { get; set; }
    public required string Content { get; set; }

    public Self JustifySelf { get; set; } = Self.Initial;

    public Self AlignSelf { get; set; } = Self.Initial;
}
