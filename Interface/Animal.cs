using Interface.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    internal class Animal
    {
        // すべての動物クッキーに共通している値を定義します。
        public string Color { get; set; } = "茶";          // 色のプロパティ
        public string Smell { get; set; } = "コーヒー";     // 匂いのプロパティ
        public string Flavor { get; set; } = "チョコレート"; // 味のプロパティ

        // 動物の鳴き声
        public virtual Image Sing()
        {
            return Resources.AnimalCookieSing;
        }

        public virtual Image Reset()
        {
            return Resources.AnimalCookie;
        }
    }
}
