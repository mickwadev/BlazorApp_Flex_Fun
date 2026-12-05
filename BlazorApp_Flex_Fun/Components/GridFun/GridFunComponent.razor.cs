using Microsoft.AspNetCore.Components;

namespace BlazorApp_Flex_Fun.Components.GridFun;

public partial class GridFunComponent
{
    /* żeby można było zwrócić html to musi zwracać RenderFragment.
     * Tu jest syntax z __builde*/
    // Syntax w pliku .razor jest inny niż tutaj w pliku .cs
    private RenderFragment GenerujKomorkiNotWorking() => __builder => 
    {
        for(int i=0;i<10;i++)
        {
 //           <Komorka/>
        }
    };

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