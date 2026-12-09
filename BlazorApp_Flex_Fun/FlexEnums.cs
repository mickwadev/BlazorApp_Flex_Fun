namespace BlazorApp_Flex_Fun;

/*
  justify content
  align content
  align items
  self align
  flex direction
  flex wrap
 */


// Jaki jest main axis i cross axis?
public enum FlexDirection
{
    Row = 0,
    Column,
    RowReverse,
    ColumnReverse
}

public enum FlexWrap
{
    Nowrap = 0,
    Wrap = 1,
    WrapReverse = 2
}


// Jak układają się elementy w main axis w orbębie jednego rzędu?
// W sensie, co ma się dziać kiedy zostanie jakieś wolne miejsce? Jeśli nie ma wolnego miejsca to nic nie robi.
public enum FlexJustifyContent
{ 
    Normal = 0,  // działa jak flex-start
    Center,
    SpaceBetween,
    SpaceAround,
    SpaceEvenly,
    Start,        // To się zawsze trzyma lewej strony
    FlexStart,    // W zależności czy jest reverse
    End,        // To się zawsze trzyma prawej strony
    FlexEnd     // W zależności czy jest reverse
}



// Jak układają się wszystkie rzędy Flex?
public enum FlexAlignContent
{
    Normal = 0, // zachowa się jak stretch
    Center,
    SpaceBetween,
    SpaceAround,
    SpaceEvenly,
    Start,
    FlexStart, // różnicę widać dopiero jak jest wrap-reverse
    End,
    FlexEnd, // różnicę widać dopiero jak jest wrap-reverse
    Stretch 
}


// Jak układają się element w cross axis?
public enum FlexAlignItems
{ 
    Normal = 0, // jak stretch
    Stretch,
    Center,
    Start,
    FlexStart,
    End,
    FlexEnd,
    Baseline,
    LastBaseline
}



// Jak element układa się w danym rzędzie w cross axis?

// this describes how item is located in its area.
// justify-self ← main axis
// align-selt ← cross axis
public enum FlexAlignSelf
{
    Auto = 0,       // domyślna wartość, element bierze wartość rodzica z align-items. Auto oznacza spójrz na rodzica, i zrób to co on.
    Normal,       // ignoruje ustawienie rodzica, bierze jakieś ustawienie z przegląraki
    Center,
    Stretch,

    // start i self-start działają identyczie póki nie zmieni się kierunku języka
    // start i flex-start działają inaczej w zależności od flex-wrap: wrap-reverse
    Start,      // kierunek pisania i czytania rodzica (direction)
    FlexStart,  // kierunek osi kontenera (flex-direction)
   // SelfStart = 7,  // kierunek pisania i czytania samego siebie
    
    // to samo co ze startem ale odwrotnie
    End,
    FlexEnd,
 //   SelfEnd,

    // z tym baseline żeby to działało to np piwerszy musi mieć baseline i jakiś środkowy i tylko te z baseline biorą w tym udział >.<
    Baseline, // do linii bazowej pierwszego elementu
    //FirstBaseline, // to samo co baseline
    LastBaseline // wyrównanie do ostatniej linii tekstu
    // there are more options with baseline ,initial revert and some more, but ignore for now.
}