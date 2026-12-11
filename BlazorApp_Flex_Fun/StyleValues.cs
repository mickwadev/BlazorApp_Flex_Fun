namespace BlazorApp_Flex_Fun;

public class StyleValues
{
    public FlexAlignSelf AlignSelf { get; set; }
    public double FontSize { get; set; } = 1; // em
    public bool UseFixedWidth { get; set; } = false;
    public int Width { get; set; } = 100;// Random.Shared.Next(30,100);

    public bool UseFixedHeight { get; set; } = false;
    public int? Height { get; set; } = 100;// Random.Shared.Next(30, 100);

    public double FlexGrow { get; set; } = 0;
    public double FlexShrink { get; set; } = 1;
    
    // Jeśli false, to flex-basis:auto;
    public bool UseFixedFlexBasis { get; set; }
    public int FlexBasis { get; set; } = 100;

    public int? Order { get; set; } = null;
}
