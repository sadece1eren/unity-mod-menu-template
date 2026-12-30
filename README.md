# Simple Unity Mod Menu

A small, clean mod menu template for Unity games. Three C# files, no extra libraries: add your own buttons, toggles and tabs, and build.

![Mod menu with two tabs, three buttons and three toggles on a dark blue window][preview]

*Preview drawn from the sizes and colors in the code. Small details can look different in game.*

## Features

- **Tabs:** split your features across as many pages as you need
- **Buttons and toggles:** run code once per click, or every frame while a toggle is on
- **Hotkeys:** show, hide or fully unload the menu
- **Draggable window:** stays inside the screen, and long tabs scroll
- **Free cursor:** unlocks while the menu is open, then goes back to how the game had it
- **Survives scene changes:** load it once per session
- **Own theme:** all colors in one file, and the game's own UI is left alone

## Requirements

- A Unity game that uses the **Mono** scripting backend. IL2CPP games need a different setup.
- Unity's **legacy input** enabled in the game
- Basic C# and Unity scripting knowledge

## Files

| File | What it does |
|---|---|
| `Loader.cs` | Creates and removes the menu |
| `Mod.cs` | Your features, tabs, settings and hotkeys |
| `MenuTheme.cs` | Colors and styles |

## Quick start

**1. Add the files.** Put all three in a C# class library project.

**2. Reference the Unity DLLs.** You find them in the game's `<Game>_Data/Managed` folder:

- `UnityEngine.CoreModule.dll`
- `UnityEngine.IMGUIModule.dll`
- `UnityEngine.InputLegacyModule.dll`
- `UnityEngine.TextRenderingModule.dll`

**3. Rename the namespace.** Replace `YourMenuName` with your own name in all three files.

**4. Build and load it.** From your own mod code, call:

```csharp
YourMenuName.Loader.Init();
```

If you use an injector, enter the same thing as separate values:

| Namespace | Class | Method |
|---|---|---|
| `YourMenuName` | `Loader` | `Init` |

The menu opens as soon as it loads.

## Controls

| Key | Action |
|---|---|
| <kbd>Page Up</kbd> | Show or hide the menu |
| <kbd>End</kbd> | Unload the menu completely |
| Left mouse drag | Move the window |

## Adding features

Everything in this section goes in `Mod.cs`.

### Button: runs once per click

Add it inside `DrawTab1()` or `DrawTab2()`:

```csharp
if (Button("Say hello"))
{
    Debug.Log("Hello!");
}
```

To place buttons side by side, put them between `GUILayout.BeginHorizontal();` and `GUILayout.EndHorizontal();`. Three fit in one row.

### Toggle: runs every frame while on

**1.** Add a variable under `Your toggles`:

```csharp
private bool myFeature;
```

**2.** Draw it inside a tab:

```csharp
myFeature = GUILayout.Toggle(myFeature, " My Feature");
```

**3.** Add the logic inside `RunLoops()`:

```csharp
if (myFeature)
{
    // runs every frame while the toggle is on
}
```

### Tab

**1.** Add a name to `TabNames`:

```csharp
private static readonly string[] TabNames = { "Menu 1", "Menu 2", "Menu 3" };
```

**2.** Create its method:

```csharp
private void DrawTab3()
{
    GUILayout.Label("Menu 3", theme.Header);
}
```

**3.** Add a case to the `switch` in `DrawWindow()`:

```csharp
case 2: DrawTab3(); break;
```

Cases count from 0, so the third tab is `case 2`.

## Example: speed boost

`PlayerController` and `speed` are placeholders. Use the class and field names from your game.

```csharp
// 1. With your other toggles
private bool speedBoost;
private PlayerController player;

// 2. Inside DrawTab1()
speedBoost = GUILayout.Toggle(speedBoost, " Speed Boost");

// 3. Inside RunLoops()
if (speedBoost)
{
    if (player == null)
        player = FindObjectOfType<PlayerController>(); // slow, so keep the result

    if (player != null)
        player.speed = 20f;
}
```

Turning the toggle off stops the code but doesn't undo it. If the game doesn't reset the value itself, save the original speed and set it back.

## Customization

| To change | Edit | File |
|---|---|---|
| Title | `Title` | `Mod.cs` |
| Hotkeys | `ToggleKey`, `UnloadKey` | `Mod.cs` |
| Window size | the `480f, 430f` in `windowRect` | `Mod.cs` |
| Button size | `Width` and `Height` in `Button()` | `Mod.cs` |
| Colors | the four values at the top | `MenuTheme.cs` |

Colors are red, green, blue and opacity, each from 0 to 255:

```csharp
private static readonly Color WindowColor = new Color32(0, 51, 102, 245);
```

## Troubleshooting

**The menu doesn't appear**
- Check that `Loader.Init()` is really called, and that the namespace is the same in all three files and in your injector.
- Press <kbd>Page Up</kbd> in case it's hidden.
- Look for errors in the game's `Player.log`.

**The hotkeys or clicks do nothing**
- The game may only use Unity's new Input System. This template needs legacy input.

**A feature doesn't work**
- Check that its code is in `RunLoops()` and uses the same variable as the toggle.
- Add a `Debug.Log()` inside the `if` to see whether it runs.

**The window can't be dragged, or buttons don't react**
- `GUI.DragWindow()` must be the last line in `DrawWindow()`.

## License

Free to use and modify, with no restrictions.

[preview]: data:image/png;base64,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
