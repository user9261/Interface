using Interface.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    internal class Bird : Animal     // Animalクラスを継承
    {
        public string Beak { get; set; } = "三角";   // くちばしの形

        public override Image Sing()
        {
            return Resources.BirdCookieSing;
        }

        public override Image Reset()
        {
            return Resources.BirdCookie;
        }
    }
}
