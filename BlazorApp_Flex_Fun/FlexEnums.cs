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
    Stretch=1,
    Center =2,
    FlexStart=3,
    FlexEnd=4
}

public enum FlexWrap
{
    Nowrap = 0,
    Wrap = 1,
    WrapReverse = 2
}

// Ja element układa się w danym rzędzie?
public enum AlignSelf
{
    Auto = 0,
    FlexStart = 1,
    FlexEnd=2,
    Stretch = 3,
    Center = 4,
    Baseline = 5
}

// justify-self and align-self have same values.
// this describes how item is located in its area.
// justify - main axis
// align - cross axis
public enum Self
{
    Initial = 1, // resets its value
    Auto = 2,
    Stretch = 3,
    Start = 4,
    Center = 5,
    End = 6,
    SelfStart = 7,
    SelfEnd = 8

    // there are more options with baseline ,initial revert and some more, but ignore for now.
}

public enum JustifyItems
{
    Stretch = 0,
    Start = 1,
    Center =2,
    End =3,
}