namespace Interface
{
    public partial class FormCookie : Form
    {
        public FormCookie()
        {
            InitializeComponent();
        }

        Animal animalCookie;     // クラス全体で使えるAnimalクラスのインスタンス変数

        // 動物クッキー.鳴く() の実装 
        private void ButtonSing_Click(object sender, EventArgs e)
        {
            animalCookie = new Dog();                     // Dogクラスのインスタンスを設定
            PictureBoxDog.Image = animalCookie.Sing();    //　犬クッキーの裏側の画像を設定
            animalCookie = new Cat();
            PictureBoxCat.Image = animalCookie.Sing();    //　猫クッキーの裏側の画像を設定
            animalCookie = new Bird();
            PictureBoxBird.Image = animalCookie.Sing();   //　鳥クッキーの裏側の画像を設定
        }

        // 動物クッキーを表側にリセット
        private void ButtonReset_Click(object sender, EventArgs e)
        {
            animalCookie = new Dog();
            PictureBoxDog.Image = animalCookie.Reset();   //　犬クッキーの表側の画像を設定
            animalCookie = new Cat();
            PictureBoxCat.Image = animalCookie.Reset();   //　猫クッキーの表側の画像を設定
            animalCookie = new Bird();
            PictureBoxBird.Image = animalCookie.Reset();  //　鳥クッキーの表側の画像を設定
        }
    }
}