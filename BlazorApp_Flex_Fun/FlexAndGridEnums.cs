namespace BlazorApp_Flex_Fun;

// Jaki jest main axis i cross axis?
public enum FlexDirection
{
    Row = 1,
    Column = 2,
    RowReverse = 3,
    ColumnReverse = 4
}


// Jak układają się elementy w main axis w orbębie jednego rzędu?
public enum JustifyContent
{ 
    Center = 1,
    SpaceBetween =2,
    SpaceAround =3,
    FlexStart = 4,
    FlexEnd = 5
}

// Jak układają się wszystkie rzędy?
public enum AlignContent
{
    Center = 1,
    SpaceBetween = 2,
    SpaceAround = 3,
    FlexStart = 4,
    FlexEnd = 5,
    Stretch = 6
}

// Jak układają się element w cross axis?
public enum AlignItems
{ 
    Stretch = 1,
    Center = 2,
    FlexStart = 3,
    FlexEnd = 4
}

public enum FlexWrap
{
    Nowrap = 0,
    Wrap = 1,
    WrapReverse = 2
}

// Jak element układa się w danym rzędzie w cross axis?
// Takie same wartości w Grid oraz Flex

// this describes how item is located in its area.
// justify-self ← main axis
// align-selt ← cross axis
public enum SelfAlignment
{
    // Left i Right ← ale to można olać.
    Auto = 0,       // domyślna wartość, element bierze wartość rodzica z align-items. Auto oznacza spójrz na rodzica, i zrób to co on.
    Normal=1,       // ignoruje ustawienie rodzica, bierze jakieś ustawienie z przegląraki
    Initial = 2,
    Center = 3,
    Stretch = 4,

    // start i self-start działają identyczie póki nie zmieni się kierunku języka
    // start i flex-start działają inaczej w zależności od flex-wrap: wrap-reverse
    Start = 5,      // kierunek pisania i czytania rodzica (direction)
    FlexStart = 6,  // kierunek osi kontenera (flex-direction)
   // SelfStart = 7,  // kierunek pisania i czytania samego siebie
    
    // to samo co ze startem ale odwrotnie
    End = 8,
    FlexEnd = 9,
 //   SelfEnd = 10,

    // z tym baseline żeby to działało to np piwerszy musi mieć baseline i jakiś środkowy i tylko te z baseline biorą w tym udział >.<
    Baseline = 11, // do linii bazowej pierwszego elementu
    FirstBaseline = 12, // to samo co baseline
    LastBaseline = 13 // wyrównanie do ostatniej linii tekstu
    // there are more options with baseline ,initial revert and some more, but ignore for now.
}

 

public enum JustifyItems
{
    Normal = 0,
    Stretch = 1,
    Start = 2,
    FlexStart =3,
    SelfStart = 4,
    Center =5,
    End =6,
    FlexEnd=7, 
    SelfEnd=8,
}