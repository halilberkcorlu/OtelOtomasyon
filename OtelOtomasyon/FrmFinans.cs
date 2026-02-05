using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;

namespace OtelOtomasyon
{
    public partial class FrmFinans : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=REVERAN;Initial Catalog=BestApartHotel;Integrated Security=True");
        public FrmFinans()
        {
            InitializeComponent();
        }

        

        private void FrmFinans_Load(object sender, EventArgs e)
        {   //Kasa Toplam
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select sum(Ucret) as Toplam from MusteriEkle", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                LblKasaToplam.Text = oku["Toplam"].ToString();
            }
            baglanti.Close();
            //Gida Gider
            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("Select sum(Gida) as Toplam1 from Stoklar", baglanti);
            SqlDataReader oku2 = komut2.ExecuteReader();
            while (oku2.Read())
            {
                LblUrunToplam.Text = oku2["Toplam1"].ToString();
            }
            baglanti.Close();
            //icecek Gider
            baglanti.Open();
            SqlCommand komut3 = new SqlCommand("Select sum(Icecek) as Toplam2 from Stoklar", baglanti);
            SqlDataReader oku3 = komut3.ExecuteReader();
            while (oku3.Read())
            {
                LblUrunToplam1.Text = oku3["Toplam2"].ToString();
            }
            baglanti.Close();

            //Mini-Bar Gider
            baglanti.Open();
            SqlCommand komut4 = new SqlCommand("Select sum(Cerezler) as Toplam3 from Stoklar", baglanti);
            SqlDataReader oku4 = komut4.ExecuteReader();
            while (oku4.Read())
            {
                LblUrunToplam2.Text = oku4["Toplam3"].ToString();
            }
            baglanti.Close();

            //Elektrik Gider
            baglanti.Open();
            SqlCommand komut5 = new SqlCommand("Select sum(Elektrik) as Toplam4 from Faturalar", baglanti);
            SqlDataReader oku5 = komut5.ExecuteReader();
            while (oku5.Read())
            {
                LblFatura1.Text = oku5["Toplam4"].ToString();
            }
            baglanti.Close();

            //Su Gider
            baglanti.Open();
            SqlCommand komut6 = new SqlCommand("Select sum(Su) as Toplam5 from Faturalar", baglanti);
            SqlDataReader oku6 = komut6.ExecuteReader();
            while (oku6.Read())
            {
                LblFatura2.Text = oku6["Toplam5"].ToString();
            }
            baglanti.Close();

            //internet Gider
            baglanti.Open();
            SqlCommand komut7 = new SqlCommand("Select sum(Internet) as Toplam6 from Faturalar", baglanti);
            SqlDataReader oku7 = komut7.ExecuteReader();
            while (oku7.Read())
            {
                LblFatura3.Text = oku7["Toplam6"].ToString();
            }
            baglanti.Close();

           
        }

        private void BtnHesapla_Click(object sender, EventArgs e)
        {
            int personel;
            personel = Convert.ToInt32(textBox1.Text);
            LblPersonelMaas.Text = (personel * 3000).ToString();

            int sonuc;
            sonuc = Convert.ToInt32(LblKasaToplam.Text) - (Convert.ToInt32(LblPersonelMaas.Text) + Convert.ToInt32(LblUrunToplam.Text) + 
                Convert.ToInt32(LblUrunToplam1.Text) + Convert.ToInt32(LblUrunToplam2.Text) +
                Convert.ToInt32(LblFatura1.Text) + Convert.ToInt32(LblFatura2.Text) + Convert.ToInt32(LblFatura3.Text));
            LblSonuc.Text = sonuc.ToString();

        }
    }
}
