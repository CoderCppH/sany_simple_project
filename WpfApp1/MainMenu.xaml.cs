using System;
using System.IO;
using System.Windows;

namespace WpfApp1
{
    public partial class MainMenu : Window
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void maniGrid_Unloaded(object sender, RoutedEventArgs e)
        {
            Core.FirstWindow.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            File.Delete(Core._configName);
            this.Close();
        }
    }
}
