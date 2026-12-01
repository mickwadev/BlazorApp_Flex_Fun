namespace BlazorApp_Flex_Fun.Components.GridFun;

public partial class GridGenerator
{
    List<string> warzywka = new List<string>()    
    {
        "🥦", "🥑", "🍆", "🥔", "🥕", "🌽", "🍄", "🥒", "🥬", "🥦", "🧄", "🧅", "🥜", "🌰","🌲","🌳","🌴","🌵","🌾","🌿","🍀"
    };
    private List<GridItemData> GetGridItems()
    { 
        List<GridItemData> gridItems = new List<GridItemData>();
        for (int i = 0; i < warzywka.Count; i++) 
        {
            gridItems.Add(new GridItemData() { Content = warzywka[i], Id = i });
        }
        return gridItems;
    }   
}