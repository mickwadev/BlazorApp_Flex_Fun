namespace BlazorApp_Flex_Fun;

/*
  justify content
  align content

  justify items
  align items
  
  align self
  justify self
 */

public enum GridJustifyItems
{
    Normal = 0, // domyślna wartość, jak Stretch
    Stretch,
    Start,
//    SelfStart,
    Center,
    End,
//    SelfEnd,
}

// Jak układają się element w cross axis?
public enum GridAlignItems
{
    Normal = 0, // domyślna wartość, zachowuje się jak Stretch
    Stretch,
    Center,
    Start,
    End,
    Baseline,
    LastBaseline
}

public enum GridAlignSelf
{
    Auto = 0, // bierze wartość 'align-items rodzica'
    Normal, // ignoruje rodzica i bierze ustawienia przeglądarki
    Start,
    Center,
    End,
    Stretch,
    Baseline,
    LastBaseline
}

// Jak układają się wszystkie rzędy?
public enum GridAlignContent
{
    Normal = 0, // zachowa się jak stretch
    Center,
    Start,
    End,
    Stretch,
    SpaceBetween,
    SpaceEvenly,
    SpaceAround,
}

public enum GridJustifyContent
{
    Normal = 0,
    Center,
    Start,
    End,
    Stretch,
    SpaceBetween,
    SpaceEvenly,
    SpaceAround
}

public enum GridJustifySelf
{
    Auto = 0,
    Normal, // ignoruje ustawienia rodzica i bierze domyślne przeglądarki. Prawie nieprzydatne
    Start,
    Center,
    End,
    Stretch,
    //Left,Right // można olać w językach od lewej do prawej
}