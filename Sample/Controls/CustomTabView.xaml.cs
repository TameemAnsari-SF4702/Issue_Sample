using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace Sample.Controls
{
    /// <summary>
    /// A custom TabView control built entirely with MAUI framework controls.
    /// Uses CollectionView for the tab headers and displays content based on selection.
    /// </summary>
    public partial class CustomTabView : ContentView
    {
        /// <summary>
        /// Bindable property for the tabs items collection.
        /// </summary>
        public static readonly BindableProperty ItemsProperty =
            BindableProperty.Create(
                nameof(Items),
                typeof(ObservableCollection<CustomTabItem>),
                typeof(CustomTabView),
                defaultValueCreator: _ => new ObservableCollection<CustomTabItem>(),
                propertyChanged: OnItemsPropertyChanged);

        /// <summary>
        /// Bindable property for the selected tab index.
        /// </summary>
        public static readonly BindableProperty SelectedIndexProperty =
            BindableProperty.Create(
                nameof(SelectedIndex),
                typeof(int),
                typeof(CustomTabView),
                defaultValue: 0,
                propertyChanged: OnSelectedIndexPropertyChanged,
                coerceValue: CoerceSelectedIndex);

        /// <summary>
        /// Bindable property for the tab bar background color.
        /// </summary>
        public static readonly BindableProperty TabBarBackgroundProperty =
            BindableProperty.Create(
                nameof(TabBarBackground),
                typeof(Color),
                typeof(CustomTabView),
                defaultValue: Colors.White);

        /// <summary>
        /// Bindable property for the selected tab underline color.
        /// </summary>
        public static readonly BindableProperty SelectedIndicatorColorProperty =
            BindableProperty.Create(
                nameof(SelectedIndicatorColor),
                typeof(Color),
                typeof(CustomTabView),
                defaultValue: Colors.Blue);

        /// <summary>
        /// Bindable property for the tab header height.
        /// </summary>
        public static readonly BindableProperty TabBarHeightProperty =
            BindableProperty.Create(
                nameof(TabBarHeight),
                typeof(double),
                typeof(CustomTabView),
                defaultValue: 56.0);

        /// <summary>
        /// Bindable property for the headers selection command.
        /// </summary>
        public static readonly BindableProperty HeadersSelectionCommandProperty =
            BindableProperty.Create(
                nameof(HeadersSelectionCommand),
                typeof(ICommand),
                typeof(CustomTabView),
                defaultValue: null);

        private int _previousSelectedIndex = -1;

        public CustomTabView()
        {
            InitializeComponent();
            
            // Create the selection command
            HeadersSelectionCommand = new Command<object>(OnTabHeaderSelectionChanged);
            
            // Setup after component is initialized
            this.Loaded += OnViewLoaded;
        }

        /// <summary>
        /// Gets or sets the collection of tab items.
        /// </summary>
        public ObservableCollection<CustomTabItem> Items
        {
            get => (ObservableCollection<CustomTabItem>)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        /// <summary>
        /// Gets or sets the currently selected tab index.
        /// </summary>
        public int SelectedIndex
        {
            get => (int)GetValue(SelectedIndexProperty);
            set => SetValue(SelectedIndexProperty, value);
        }

        /// <summary>
        /// Gets or sets the background color of the tab bar.
        /// </summary>
        public Color TabBarBackground
        {
            get => (Color)GetValue(TabBarBackgroundProperty);
            set => SetValue(TabBarBackgroundProperty, value);
        }

        /// <summary>
        /// Gets or sets the color of the selected tab indicator.
        /// </summary>
        public Color SelectedIndicatorColor
        {
            get => (Color)GetValue(SelectedIndicatorColorProperty);
            set => SetValue(SelectedIndicatorColorProperty, value);
        }

        /// <summary>
        /// Gets or sets the height of the tab bar.
        /// </summary>
        public double TabBarHeight
        {
            get => (double)GetValue(TabBarHeightProperty);
            set => SetValue(TabBarHeightProperty, value);
        }

        /// <summary>
        /// Gets or sets the selection command for tab headers.
        /// </summary>
        public ICommand HeadersSelectionCommand
        {
            get => (ICommand)GetValue(HeadersSelectionCommandProperty);
            set => SetValue(HeadersSelectionCommandProperty, value);
        }

        private void OnViewLoaded(object sender, EventArgs e)
        {
            SetupCollectionView();
        }

        private void SetupCollectionView()
        {
            if (TabHeadersCollectionView != null)
            {
                TabHeadersCollectionView.ItemsSource = Items;
            }
            
            // Display the first tab content by default
            if (Items != null && Items.Count > 0)
            {
                if (ContentPresenter != null)
                {
                    Items[0].IsSelected = true;
                    ContentPresenter.Content = Items[0].Content;
                }
            }
        }

        private static void OnItemsPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is CustomTabView tabView)
            {
                if (tabView.TabHeadersCollectionView != null && newValue != null)
                {
                    tabView.TabHeadersCollectionView.ItemsSource = newValue as ObservableCollection<CustomTabItem>;
                }

                // Select the first item by default if available
                if (newValue is ObservableCollection<CustomTabItem> items && items.Count > 0)
                {
                    // Display first tab content
                    if (tabView.ContentPresenter != null)
                    {
                        items[0].IsSelected = true;
                        tabView.ContentPresenter.Content = items[0].Content;
                    }
                }
            }
        }

        private static void OnSelectedIndexPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is CustomTabView tabView)
            {
                int newIndex = (int)newValue;

                if (oldValue is int oldIndex && oldIndex != newIndex && oldIndex >= 0 && oldIndex < tabView.Items.Count)
                {
                    tabView.Items[oldIndex].IsSelected = false;
                }

                if (newIndex >= 0 && newIndex < tabView.Items.Count)
                {
                    tabView.Items[newIndex].IsSelected = true;
                    tabView.ContentPresenter.Content = tabView.Items[newIndex].Content;

                    // Scroll to the selected tab header
                    if (tabView.TabHeadersCollectionView != null)
                    {
                        tabView.TabHeadersCollectionView.ScrollTo(newIndex, position: ScrollToPosition.Center, animate: true);
                    }
                }
            }
        }

        private static object CoerceSelectedIndex(BindableObject bindable, object value)
        {
            if (bindable is CustomTabView tabView && tabView.Items != null)
            {
                int index = (int)value;
                if (index < 0)
                    return 0;
                if (index >= tabView.Items.Count)
                    return tabView.Items.Count > 0 ? tabView.Items.Count - 1 : 0;
            }
            return value;
        }

        private void OnTabHeaderSelectionChanged(object obj)
        {
            // obj is SelectionChangedEventArgs
            if (obj is SelectionChangedEventArgs args && args.CurrentSelection != null && args.CurrentSelection.Count > 0)
            {
                if (args.CurrentSelection[0] is CustomTabItem selectedItem && Items.Contains(selectedItem))
                {
                    SelectedIndex = Items.IndexOf(selectedItem);
                }
            }
        }

        private void TabHeadersCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection != null && e.CurrentSelection.Count > 0)
            {
                if (e.CurrentSelection[0] is CustomTabItem selectedItem && Items.Contains(selectedItem))
                {
                    int selectedIndex = Items.IndexOf(selectedItem);
                    SelectedIndex = selectedIndex;
                }
            }
        }
    }
}
