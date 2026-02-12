using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ACBligaCLI
{
    internal class kosar
    {
        public string hazai { get; set; }
        public string idegen { get; set;}
        public int hazaiPont { get; set; }
        public int idegenPont { get; set; }
        public string helyszin { get; set; }
        public DateTime idopont { get; set; }

        public kosar(string hazai, string idegen, string hazaiPont, string idegenPont, string helyszin, DateTime idopont)
        {
            this.hazai = hazai;
            this.idegen = idegen;
            this.hazaiPont = int.Parse(hazaiPont);
            this.idegenPont = int.Parse(idegenPont);
            this.helyszin = helyszin;
            this.idopont = idopont;
        }

        public override string ToString() =>
            $"\t{hazai} - {idegen} ({hazaiPont} : {idegenPont})";
    }
}
