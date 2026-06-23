using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;

namespace Sample.Controls
{
    /// <summary>
    /// Represents a tab item in the CustomTabView control.
    /// </summary>
    [ContentProperty(nameof(Content))]
    public class CustomTabItem : INotifyPropertyChanged
    {
        private string _header = string.Empty;
        private View _content;
        private bool _isSelected;

        /// <summary>
        /// Gets or sets the header text for the tab.
        /// </summary>
        public string Header
        {
            get => _header;
            set
            {
                if (_header != value)
                {
                    _header = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Gets or sets the content view for the tab.
        /// </summary>
        public View Content
        {
            get => _content;
            set
            {
                if (_content != value)
                {
                    _content = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Gets or sets whether this tab is currently selected.
        /// </summary>
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
