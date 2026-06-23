using System.Collections.ObjectModel;
using Sample.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Sample
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            this.BindingContext = new CustomizeViewViewModel();
        }
    }

    public partial class CustomizeListViewModel : ObservableObject
    {
        [ObservableProperty]
        private string? theName;
    }


    public partial class CustomizeViewViewModel : ObservableObject
    {
        public CustomizeViewViewModel()
        {
            ListItems = [new CustomizeListViewModel() { TheName = "item1" }];
        }

        [ObservableProperty]
        private ObservableCollection<CustomizeListViewModel> listItems;
    }
}