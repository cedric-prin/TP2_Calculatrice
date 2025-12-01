using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TP2_Calculatrice
{
    public partial class Calculatrice : Form
    {

        private void initPicture()
        {
            pictureBox_division.Visible = false;
            pictureBox_addition.Visible = false;
            pictureBox_multiplication.Visible = false;
            pictureBox_soustraction.Visible = false;

        }

        public Calculatrice()
        {
            InitializeComponent();
            initPicture();
        }

        private void btn_effacer_Click(object sender, EventArgs e)
        {
            txt_nb1.Text = "";
            txt_nb2.Text = "";
            txt_nb3.Text = "";
        }

        private void btn_arreter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_addition_Click(object sender, EventArgs e)
        {
            float nb1 = float.Parse(txt_nb1.Text);
            float nb2 = float.Parse(txt_nb2.Text);
            //int nb3 = nb1 + nb2;
            string nb3 = (nb1 + nb2).ToString();
            
            txt_nb3.Text = nb3;
            initPicture();
            pictureBox_addition.Visible = true;
            
        }

        private void btn_multiplication_Click(object sender, EventArgs e)
        {
            txt_nb3.Text = (float.Parse(txt_nb1.Text) * float.Parse(txt_nb2.Text)).ToString();
            initPicture();
            pictureBox_multiplication.Visible = true;
        }

        private void txt_nb1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_nb2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_nb3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_division_Click(object sender, EventArgs e)
        {
            txt_nb3.Text = (float.Parse(txt_nb1.Text) / float.Parse(txt_nb2.Text)).ToString();
            initPicture();
            pictureBox_division.Visible = true;
        }

        private void btn_soustraction_Click(object sender, EventArgs e)
        {
            float nb1 = float.Parse(txt_nb1.Text);
            float nb2 = float.Parse(txt_nb2.Text);
            //int nb3 = nb1 - nb2;
            string nb3 = (nb1 - nb2).ToString();

            txt_nb3.Text = nb3;
            initPicture();
            pictureBox_soustraction.Visible = true;
        }

        private void pictureBox_addition_Click(object sender, EventArgs e)
        {
           
        }

        private void pictureBox_multiplication_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox_division_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox_soustraction_Click(object sender, EventArgs e)
        {

        }
    }
}