# Custom TabView Control

## Overview

The **CustomTabView** is a custom tab control built entirely with MAUI framework controls (without using Syncfusion's SfTabView). It provides a similar functionality to SfTabView but is implemented using only standard MAUI components.

### Key Features

- **CollectionView-based Tab Headers**: Tab headers are rendered using `CollectionView` for efficient rendering
- **Simple Selection Model**: Single selection mode for tab items
- **Customizable Appearance**: Properties for colors, heights, and styling
- **Data Binding**: Full support for MVVM pattern with `ObservableCollection`
- **Horizontal Scrolling**: Tab headers support horizontal scrolling when there are many tabs
- **Visual Indicator**: Selected tab is highlighted with an underline indicator

## Architecture

### Components

1. **CustomTabView.xaml** - XAML layout defining the UI structure
2. **CustomTabView.xaml.cs** - Code-behind with bindable properties and logic
3. **CustomTabItem.cs** - Model class representing a tab item
4. **IsSelectedBackgroundConverter.cs** - Converter for tab background color
5. **IsSelectedTextColorConverter.cs** - Converter for tab text color

### Layout Structure

```
CustomTabView (ContentView)
├── Grid (Main container with 2 rows)
│   ├── Row 0: Tab Bar
│   │   └── CollectionView (Tab Headers)
│   │       └── DataTemplate for each tab
│   │           ├── Frame (Tab header container)
│   │           └── BoxView (Selection indicator)
│   └── Row 1: Content Area
│       └── ContentView (ContentPresenter)
```

## Properties

### Bindable Properties

#### `Items` - ObservableCollection<CustomTabItem>
Gets or sets the collection of tab items to display.

```csharp
public ObservableCollection<CustomTabItem> Items { get; set; }
```

#### `SelectedIndex` - int
Gets or sets the index of the currently selected tab (0-based).

```csharp
public int SelectedIndex { get; set; }
```

Default: `0`

#### `TabBarBackground` - Color
Gets or sets the background color of the tab bar.

```csharp
public Color TabBarBackground { get; set; }
```

Default: `Colors.White`

#### `SelectedIndicatorColor` - Color
Gets or sets the color of the selection indicator (underline) for the selected tab.

```csharp
public Color SelectedIndicatorColor { get; set; }
```

Default: `Colors.Blue`

#### `TabBarHeight` - double
Gets or sets the height of the tab bar in device-independent units.

```csharp
public double TabBarHeight { get; set; }
```

Default: `56.0`

## Usage

### XAML

```xaml
<controls:CustomTabView 
    x:Name="CustomTabViewControl"
    SelectedIndex="0"
    TabBarBackground="White"
    SelectedIndicatorColor="#2196F3"
    TabBarHeight="56">
</controls:CustomTabView>
```

### C# Code-Behind

```csharp
using System.Collections.ObjectModel;
using Sample.Controls;

// Create tab items
var tabItems = new ObservableCollection<CustomTabItem>
{
    new CustomTabItem
    {
        Header = "Tab 1",
        Content = new Label { Text = "Tab 1 Content" }
    },
    new CustomTabItem
    {
        Header = "Tab 2",
        Content = new Label { Text = "Tab 2 Content" }
    }
};

// Set to CustomTabView
CustomTabViewControl.Items = tabItems;

// Change selected tab
CustomTabViewControl.SelectedIndex = 1;
```

## CustomTabItem Class

```csharp
public class CustomTabItem : INotifyPropertyChanged
{
    public string Header { get; set; }          // Tab header text
    public View Content { get; set; }           // Tab content view
    public bool IsSelected { get; set; }        // Selection state
}
```

## Event Handling

### Selection Changed

To detect when a tab is selected, monitor the `SelectedIndex` property:

```csharp
CustomTabViewControl.SelectedIndexChanged += (s, e) => 
{
    // Handle tab selection
};
```

Or bind to the property:

```xaml
<controls:CustomTabView SelectedIndex="{Binding SelectedTabIndex}"/>
```

## Styling

### Tab Header Colors

Modify the converters to customize colors:

**IsSelectedBackgroundConverter.cs:**
```csharp
// Unselected: Light gray background
// Selected: White background
```

**IsSelectedTextColorConverter.cs:**
```csharp
// Unselected: Gray text
// Selected: Blue text
```

### Tab Bar Appearance

```csharp
// Set custom colors
tabView.TabBarBackground = Color.FromArgb("#F5F5F5");
tabView.SelectedIndicatorColor = Colors.Red;
tabView.TabBarHeight = 48;
```

## Comparison with SfTabView

| Feature | CustomTabView | SfTabView |
|---------|---------------|----------|
| **Framework** | MAUI Framework Only | Syncfusion Controls |
| **Tab Headers** | CollectionView-based | Custom Renderer |
| **Performance** | Native MAUI performance | Optimized Syncfusion engine |
| **Customization** | Limited but simple | Extensive |
| **Learning Curve** | Easy, standard MAUI | Requires Syncfusion knowledge |
| **License** | Free (MIT) | Commercial |
| **Issue Isolation** | Easy to debug | Requires Syncfusion support |

## Use Cases

This custom TabView is ideal for:

1. **Testing Framework Issues** - Isolate issues to MAUI framework vs. Syncfusion controls
2. **Simple Applications** - Apps that don't need advanced tab features
3. **Learning** - Understanding how tab controls work in MAUI
4. **Prototyping** - Quick prototyping without external dependencies
5. **Bug Reproduction** - Reproducing issues with framework controls only

## Troubleshooting

### Tab Headers Not Displaying

Ensure `Items` collection is properly populated:

```csharp
if (CustomTabViewControl.Items.Count == 0)
    LoadTabItems();
```

### Content Not Changing

Check that `SelectedIndex` is being set correctly:

```csharp
CustomTabViewControl.SelectedIndex = newIndex;
Debug.WriteLine($"Selected: {CustomTabViewControl.SelectedIndex}");
```

### Horizontal Scrolling Not Working

CollectionView horizontal scrolling should work automatically. Ensure the tab bar has sufficient space.

## Performance Considerations

- **CollectionView** is optimized for large collections with virtual scrolling
- Lazy-load tab content for better performance with many tabs
- Use data templates efficiently to avoid unnecessary view creation

## Future Enhancements

Potential improvements:

- [ ] Icon support for tabs
- [ ] Badge support
- [ ] Swipe gesture for tab switching
- [ ] Tab animation effects
- [ ] Vertical tab layout option
- [ ] Tab reordering/drag-drop
- [ ] Keyboard navigation

## License

This custom control is provided as-is for testing and development purposes.
