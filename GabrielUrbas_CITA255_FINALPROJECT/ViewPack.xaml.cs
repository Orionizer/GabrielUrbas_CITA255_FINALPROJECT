using System.Collections.ObjectModel;
using System.Text.Json;

namespace GabrielUrbas_CITA255_FINALPROJECT;

public partial class ViewPage : ContentPage
{
    public ObservableCollection<Modpack> Modpack { get; } = new ObservableCollection<Modpack>();
    Modpack modpack;
	public ViewPage()
	{
		InitializeComponent();
        BindingContext = this;
        Load();
        Modpack.Add(modpack);
	}
    bool isSelected = false;
    private void OnModpackSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count > 0)
        {
            isSelected = true;
        }
        modpack = (Modpack)e.CurrentSelection[0];
    }
    private void OnAddModsClicked(object sender, EventArgs e)
    {
        if (!isSelected)
        {
            AddModsView.Text = "Please select a modpack";
            return;
        }
        Shell.Current.GoToAsync("AddMods");
    }
    private void OnDeleteClicked(object sender, EventArgs e)
    {
        Modpack.Remove(modpack);
        modpack = null;
        Save();
    }

    string path = Path.Combine(FileSystem.AppDataDirectory, "Modpack.json");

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
            return;
        }
        string json = File.ReadAllText(path);
        Modpack saved = JsonSerializer.Deserialize<Modpack>(json);
        modpack = saved;
    }
}