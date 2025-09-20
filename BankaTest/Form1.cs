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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=LAPTOP-AFJ3B4BE\SQLEXPRESS02;Initial Catalog=DbBankaTest;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

        private void LnkKayitOl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form3 frm= new Form3();
            frm.Show();
        }

        private void BtnGirisYap_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from  TBLKISILER where hesapno=@p1 and sifre=@p2", baglanti);
            komut.Parameters.AddWithValue("@p1",MskHesapNo.Text);
            komut.Parameters.AddWithValue("@p2",TxtSifre.Text);
           SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())

            { 
            Form2 fr = new Form2();
                fr.hesap= MskHesapNo;
                fr.Show(); 
            }
            else
            {
                MessageBox.Show("Hatalı Bilgi");

            }
            baglanti.Close();
        }
    }
}
