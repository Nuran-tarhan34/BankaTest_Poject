using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BankaTest
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        SqlConnection baglanti=new SqlConnection(@"Data Source=LAPTOP-AFJ3B4BE\SQLEXPRESS02;Initial Catalog=DbBankaTest;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void BtbKaydet_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut=new SqlCommand("Insert Into TBLKISILER Ad,Soyad.Tc,Telefon,HesapNo,Şifre) values (@p1,@p2,@p3,@p4,@p5,@p6",baglanti);
            komut.Parameters.AddWithValue("@p1",TxtAd.Text);
            komut.Parameters.AddWithValue("@p2", TxtSoyad.Text);
            komut.Parameters.AddWithValue("@p3",MskTc.Text);
            komut.Parameters.AddWithValue("@p4",MskTelefon.Text);
            komut.Parameters.AddWithValue("@p5",MskHesapNo.Text);
            komut.Parameters.AddWithValue("@p6", TxtSifre.Text);
            MessageBox.Show("Müşteri Bilgiileri Sisteme Kaydedildi.");

        }

        private void BtnHesapNo_Click(object sender, EventArgs e)
        {
            Random rastgele = new Random();
            int sayi=rastgele.Next(100000,1000000);
            MskHesapNo.Text = sayi.ToString();

        }
    }
}
