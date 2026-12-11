using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GabrielUrbas_CITA255_FINALPROJECT
{
    public class Modpack
    {
        public string Name { get; set; }
        public string Desc { get; set; }
        public string Version { get; set; }
        public List<Mod> mods { get; set; } = new List<Mod>();
        public string ModNames => mods == null || mods.Count == 0
            ? "No mods added"
            : string.Join(", ", mods.Select(mod => mod.Name));
    }
}
