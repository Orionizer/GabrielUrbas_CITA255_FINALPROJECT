using System.Collections.ObjectModel;
using System.Text.Json;

namespace GabrielUrbas_CITA255_FINALPROJECT;

public partial class AddMods : ContentPage
{
    public ObservableCollection<Mod> Mods { get; } = new ObservableCollection<Mod>();
    public ObservableCollection<Mod> ModpackMods { get; } = new ObservableCollection<Mod>();

    List<Mod> mods =
    [
        new Mod { Name = "Create", GameVersion = "1.21.1", Dependencies = "" },
        new Mod { Name = "Thaumcraft", GameVersion = "1.12.2", Dependencies = "" },
        new Mod { Name = "Aeronautics", GameVersion = "1.21.1", Dependencies = "Create" },
        new Mod { Name = "Born In Chaos", GameVersion = "1.20.1", Dependencies = "" },
        new Mod { Name = "Scorched Guns", GameVersion = "1.20.1", Dependencies = "" }
    ];

    Modpack modpack;
    Mod modSelect;
    bool isModpackSelected;
    string path = Path.Combine(FileSystem.AppDataDirectory, "Modpack.json");

    public AddMods()
    {
        InitializeComponent();
        BindingContext = this;
        Load();

        foreach (Mod mod in mods)
        {
            if (string.IsNullOrEmpty(modpack?.Version) || mod.GameVersion == modpack.Version)
            {
                Mods.Add(mod);
            }
        }
    }

    private void OnModpackSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count > 0)
        {
            ModList.SelectedItem = null;
            isModpackSelected = true;
            modSelect = e.CurrentSelection[0] as Mod;
        }
    }

    private void OnModSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count > 0)
        {
            ModpackModList.SelectedItem = null;
            isModpackSelected = false;
            modSelect = e.CurrentSelection[0] as Mod;
        }
    }

    private void OnAddRemoveClicked(object sender, EventArgs e)
    {
        if (modSelect == null) return;

        if (isModpackSelected)
        {
            ModpackMods.Remove(modSelect);
            ModpackModList.SelectedItem = null;
            modSelect = null;
        }
        else
        {
            if (!ModpackMods.Contains(modSelect))
            {
                ModpackMods.Add(modSelect);
            }
        }
    }

    private void OnSaveClicked(object sender, EventArgs e)
    {
        List<Mod> l = new List<Mod>();

        foreach (Mod mod in ModpackMods)
        {
            l.Add(mod);
        }

        modpack.mods = l;
        SaveButton.Text = "Saved";
        Save();
    }

    void Save()
    {
        string json = JsonSerializer.Serialize(modpack);
        File.WriteAllText(path, json);
        Console.WriteLine("saved");
    }

    void Load()
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("no save file");
            modpack = new Modpack();
            return;
        }

        string json = File.ReadAllText(path);
        modpack = JsonSerializer.Deserialize<Modpack>(json) ?? new Modpack();

        if (modpack.mods != null)
        {
            foreach (Mod mod in modpack.mods)
            {
                ModpackMods.Add(mod);
            }
        }
    }
}
