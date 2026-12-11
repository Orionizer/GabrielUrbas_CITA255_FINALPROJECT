namespace GabrielUrbas_CITA255_FINALPROJECT
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("CreatePack", typeof(CreatePack));
            Routing.RegisterRoute("AddMods", typeof(AddMods));
            Routing.RegisterRoute("ViewPack", typeof(ViewPage));
        }
    }
}
