using Interface.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    internal class Dog : Animal, ITopping     // 追加でトッピングインターフェイスを継承
    {
        public string Nose { get; set; } = "丸"; // 鼻の形

        // インターフェイスの実装例
        // インターフェイスを継承すると、実装が終わるまでエラーが出続けます。
        public string WrapChocolate { get; set; } = "ホワイトチョコ";


        public override Image Sing()
        {
            return this is ITopping ? Resources.DogCookieSingWhite : Resources.DogCookieSing;

        }

        public override Image Reset()
        {
            return this is ITopping ? Resources.DogCookieWhite : Resources.DogCookie;

        }
    }
}
