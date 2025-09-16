using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace orai3.Model
{
    public class CharacterEventArgs : EventArgs
    {
        public int Str { get; private set; }
        public int Dex { get; private set; }
        public int Con { get; private set; }
        public int Int { get; private set; }
        public int Wis { get; private set; }
        public int Cha { get; private set; }

        public string ImgSrc { get; private set; }

        public CharacterEventArgs(int str, int dex, int con, int @int, int wis, int cha, string imgSrc)
        {
            Str = str;
            Dex = dex;
            Con = con;
            Int = @int;
            Wis = wis;
            Cha = cha;
            ImgSrc = imgSrc;
        }
    }
}
