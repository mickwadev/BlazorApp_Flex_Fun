namespace BlazorApp_Flex_Fun;

public static class Hints
{
    public static List<string> GetHints(string h) =>  HintsDict.ContainsKey(h)? HintsDict[h] : new() {  };

    private static Dictionary<string,List<string>> HintsDict = new() {
        ["flex-justify-content"] = new() {
            "Controls how elements behave in each single row",
            "To see a difrence, there must be free space. So size of elements must be smaller than container size, and sum of flex-grow of children < 1 (in row)",
            "What is the difference between start and flex-start? There is difference when changing direction. flex-start trzyma się początku main axis a start zawszse lewej strony" },

        ["flex-align-items"] = new() {
            "Controls how elements behave in each <strong>single row </strong> in cross axis",
            "If each element in row has same size, it won't have influence",
            "Bahaves in different way if there is 'wrap' or 'no-wrap'.",
            "When 'no-wrap' is selected, it changes allignment in cross axis for whole container, for example stretch will fill whole container",
            "When 'wrap' is selected, it changes allignment for each individual flex line/row, for example stretch will fill line to highest element in line/row",
            "Under the hood, align-items is just align-self for each item",
            "Difference between start a flex-start is only when wrap-reverse is set."
        },

        ["flex-align-content"] = new()
        { 
            "When 'no-wrap' is selected it does nothing",
            "When 'wrap' is selected, controls how all rows are alligned in cross axis",
            "stretch - rozdzieli wolne miejsce proporcjonalnie po każdym rzędzie. Te rzędy mogą się różnić wysokością. "
        },

        ["flex-wrap"] = new()
        { 
         "If set to 'nowrap', 'align-content' has no effect, because there is only 1 line which takes whole size of container",
         "If set to 'wrap' and there is single line anyway, 'align-content' works"
        }

    };
    
}
