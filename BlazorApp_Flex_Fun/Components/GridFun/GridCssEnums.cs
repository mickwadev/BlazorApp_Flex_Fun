namespace BlazorApp_Flex_Fun.Components.GridFun;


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
