using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace GabrielUrbas_CITA255_FINALPROJECT;

public partial class CreatePack : ContentPage
{
    List<string> versions =
    [
        "1.21.1",
        "1.20.1",
        "1.16.5",
        "1.12.2",
        "1.7.4",
    ];
    public CreatePack()
	{
		InitializeComponent();
        VersionList.ItemsSource = versions;
	}

    public Modpack modpack;

	string versionSelect;

    public ObservableCollection<Mod> Mod { get; } = new ObservableCollection<Mod>();

	private void OnVersionSelected(object sender, SelectionChangedEventArgs e)
	{

		versionSelect = e.CurrentSelection[0].ToString();
	}

    private void OnSaveAddClicked(object sender, EventArgs e)
    {
        if (nameEntry == null)
        {
            nameEntry.Placeholder = "Please input a name";
            return;
        }
        if (descEntry == null)
        {
            new Modpack { Name = nameEntry.Text.ToString(), Desc = "No Description", Version = versionSelect }; ;
        }
        if (versionSelect == null)
        {
            SaveAddButton.Text = "Please select a version";
            return;
        }
        modpack = new Modpack {Name = nameEntry.Text.ToString(), Desc = descEntry.Text.ToString(), Version = versionSelect, mods = new List<Mod>() };
        Save();
        Shell.Current.GoToAsync("AddMods");
    }
    string path = Path.Combine(FileSystem.AppDataDirectory, "Modpack.json");

    void Save()
    {
        string json = JsonSerializer.Serialize(modpack);
        File.WriteAllText(path, json);
        Console.WriteLine("saved");
    }

}