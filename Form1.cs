using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _14.Hafta_YeniYil
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        int sonIndex = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        public void sansMesaji()
        {
            string[] ileti = { "Aşk", "Sağlık", "Mutluluk", "Başarı", "Huzur", "Neşe", "Şans", "Barış", "Sevgi", "Dostluk" };

            int i;
            do
            {
                i = rnd.Next(0, ileti.Length);
            } while (i == sonIndex);

            sonIndex = i;

            string isim = string.IsNullOrWhiteSpace(txtAd.Text) ? "" : txtAd.Text + ", ";
            string tamMesaj = isim + "2027 sana " + ileti[i] + " getirsin!";

            Form2 f2 = new Form2(tamMesaj);
            f2.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtAd.Text == "")
            {
                MessageBox.Show("Lütfen adınızı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            sansMesaji();
           
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        sansMesaji();
        }

        private void txtAd_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            {
                DateTime yeniYil = new DateTime(2027, 1, 1, 0, 0, 0);
                TimeSpan kalan = yeniYil - DateTime.Now;

                if (kalan.TotalSeconds > 0)
                {
                    lblSayac.Text = $"2027'ye: {kalan.Days}g {kalan.Hours:D2}s {kalan.Minutes:D2}dk {kalan.Seconds:D2}sn";
                }
                else
                {
                    lblSayac.Text = "Mutlu Yıllar 2027!";
                    timer1.Stop();
                }
            }
    }
}
}
