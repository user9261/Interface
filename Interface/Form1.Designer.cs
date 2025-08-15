namespace Interface
{
    partial class FormCookie
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PictureBoxDog = new PictureBox();
            PictureBoxCat = new PictureBox();
            PictureBoxBird = new PictureBox();
            ButtonSing = new Button();
            ButtonReset = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)PictureBoxDog).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PictureBoxCat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PictureBoxBird).BeginInit();
            SuspendLayout();
            // 
            // PictureBoxDog
            // 
            PictureBoxDog.Image = Properties.Resources.DogCookie;
            PictureBoxDog.Location = new Point(25, 62);
            PictureBoxDog.Name = "PictureBoxDog";
            PictureBoxDog.Size = new Size(230, 223);
            PictureBoxDog.SizeMode = PictureBoxSizeMode.Zoom;
            PictureBoxDog.TabIndex = 0;
            PictureBoxDog.TabStop = false;
            // 
            // PictureBoxCat
            // 
            PictureBoxCat.Image = Properties.Resources.CatCookie;
            PictureBoxCat.Location = new Point(280, 62);
            PictureBoxCat.Name = "PictureBoxCat";
            PictureBoxCat.Size = new Size(237, 223);
            PictureBoxCat.SizeMode = PictureBoxSizeMode.Zoom;
            PictureBoxCat.TabIndex = 1;
            PictureBoxCat.TabStop = false;
            // 
            // PictureBoxBird
            // 
            PictureBoxBird.Image = Properties.Resources.BirdCookie;
            PictureBoxBird.Location = new Point(545, 62);
            PictureBoxBird.Name = "PictureBoxBird";
            PictureBoxBird.Size = new Size(227, 223);
            PictureBoxBird.SizeMode = PictureBoxSizeMode.Zoom;
            PictureBoxBird.TabIndex = 2;
            PictureBoxBird.TabStop = false;
            // 
            // ButtonSing
            // 
            ButtonSing.Location = new Point(25, 315);
            ButtonSing.Name = "ButtonSing";
            ButtonSing.Size = new Size(747, 39);
            ButtonSing.TabIndex = 3;
            ButtonSing.Text = "鳴く";
            ButtonSing.UseVisualStyleBackColor = true;
            ButtonSing.Click += ButtonSing_Click;
            // 
            // ButtonReset
            // 
            ButtonReset.Location = new Point(25, 374);
            ButtonReset.Name = "ButtonReset";
            ButtonReset.Size = new Size(747, 37);
            ButtonReset.TabIndex = 4;
            ButtonReset.Text = "元に戻す";
            ButtonReset.UseVisualStyleBackColor = true;
            ButtonReset.Click += ButtonReset_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 19);
            label1.Name = "label1";
            label1.Size = new Size(93, 20);
            label1.TabIndex = 5;
            label1.Text = "インターフェイス";
            // 
            // FormCookie
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(ButtonReset);
            Controls.Add(ButtonSing);
            Controls.Add(PictureBoxBird);
            Controls.Add(PictureBoxCat);
            Controls.Add(PictureBoxDog);
            Name = "FormCookie";
            Text = "動物クッキー";
            ((System.ComponentModel.ISupportInitialize)PictureBoxDog).EndInit();
            ((System.ComponentModel.ISupportInitialize)PictureBoxCat).EndInit();
            ((System.ComponentModel.ISupportInitialize)PictureBoxBird).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox PictureBoxDog;
        private PictureBox PictureBoxCat;
        private PictureBox PictureBoxBird;
        private Button ButtonSing;
        private Button ButtonReset;
        private Label label1;
    }
}
