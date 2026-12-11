using System.Collections.ObjectModel;

namespace GabrielUrbas_CITA255_FINALPROJECT;

public partial class AddMods : ContentPage
{
    public ObservableCollection<Mod> Mods { get; } = new ObservableCollection<Mod>();
    public ObservableCollection<Mod> ModpackMods { get; } = new ObservableCollection<Mod>();
    List<Mod> mods =
    [
        new Mod {Name = "Create", GameVersion = "1.21.1", Dependencies = ""},
        new Mod {Name = "Thaumcraft", GameVersion = "1.12.2", Dependencies = ""},
        new Mod {Name = "Aeronautics", GameVersion = "1.21.1", Dependencies = "Create"},
        new Mod {Name = "Born In Chaos", GameVersion = "1.20.1", Dependencies = ""},
        new Mod {Name = "Scorched Guns", GameVersion = "1.20.1", Dependencies = ""}
    ];
    public AddMods()
	{
		InitializeComponent();
        BindingContext = this;
        foreach (Mod mod in mods)
        {
            if mod.GameVersion != modpack;
            Mods.Add(mod);
        }
    }
    Mod modSelect;
    bool isModpackSelected;

    private void OnModpackSelected(object sender, SelectionChangedEventArgs e)
    {
        isModpackSelected = true;
    }
    private void OnModSelected(object sender, SelectionChangedEventArgs e)
    {
        isModpackSelected = false;
        modSelect = (Mod)e.CurrentSelection[0];
        ModpackMods.Add(modSelect);
    }

    private void OnAddRemoveClicked(object sender, EventArgs e)
    {
        if (isModpackSelected == true)
        {
            int index = Mods.Count - 1;
            if (Mods.Count > 0)
            {
                Mods.RemoveAt(index);
            }
        }
        else if (isModpackSelected == false)
        {
            if(modSelect != null)
            {
               ModpackMods.Add(modSelect);
            }
        }
    }

    private void OnSaveClicked(object sender, EventArgs e)
    {

    }
}