using System;
using System.Collections.Generic;
using System.Text;

namespace GabrielUrbas_CITA255_FINALPROJECT
{
    public class Modpack
    {
        public string Name { get; set; }
        public string Desc { get; set; }
        public string Version { get; set; }
        public List<Mod> mods { get; set; } = new List<Mod>();
    }
}
