using System.Diagnostics;

namespace GabrielUrbas_CITA255_FINALPROJECT
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCreatePackClicked(Object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("CreatePack");
        }
        private void OnViewPackClicked(Object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("ViewPack");
        }

    }
}
