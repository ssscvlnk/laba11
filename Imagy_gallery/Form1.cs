using System;
using System.Windows.Forms;

namespace Imagy_gallery
{
    public partial class Form1 : Form
    {
        int i = 1;
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonNext(object sender, EventArgs e)
        {

        }

        private void buttonBack(object sender, EventArgs e)
        {

        }
        private void changeImage(int number)
        {
            switch (number)
            {
                case 1: pictureBox1.Image = Properties.Resources._1; break;
                case 2: pictureBox1.Image = Properties.Resources._2; break;
                case 3: pictureBox1.Image = Properties.Resources._3; break;
                case 4: pictureBox1.Image = Properties.Resources._4; break;
                case 5: pictureBox1.Image = Properties.Resources._5; break;
            }
        }
    }
}
