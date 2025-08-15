using Interface.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    internal class Cat : Animal    // Animalクラスを継承
    {
        public string Ear { get; set; } = "丸";   // 耳の形

        public override Image Sing()
        {
            return Resources.CatCookieSing;
        }

        public override Image Reset()
        {
            return Resources.CatCookie;
        }
    }
}
