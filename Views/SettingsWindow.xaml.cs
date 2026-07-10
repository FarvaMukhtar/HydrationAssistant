using System.Windows;
using HydrationAssistant.ViewModels;

namespace HydrationAssistant.Views
{
    public partial class SettingsWindow : Window
    {
        private readonly SettingsViewModel _vm;

        public SettingsWindow(SettingsViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = vm;
            _vm.CloseRequested += (_, _) => Close();
        }
    }
}
