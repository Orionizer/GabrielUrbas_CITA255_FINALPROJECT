using Microsoft.Extensions.DependencyInjection;

namespace GabrielUrbas_CITA255_FINALPROJECT
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}