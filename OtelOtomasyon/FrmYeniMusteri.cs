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
    public partial class FrmYeniMusteri : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=REVERAN;Initial Catalog=BestApartHotel;Integrated Security=True");
        public FrmYeniMusteri()
        {
            InitializeComponent();
        }

        private void BtnOda101_Click(object sender, EventArgs e)
        {
            TxtOdaNo.Text = "101";
            //baglanti.Open();
            //SqlCommand komut = new SqlCommand("insert into Oda101(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
            //komut.ExecuteNonQuery();
            //baglanti.Close();
        }

        private void BtnOda102_Click(object sender, EventArgs e)
        {
            TxtOdaNo.Text = "102";
            //baglanti.Open();
            //SqlCommand komut = new SqlCommand("insert into Oda102(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
            //komut.ExecuteNonQuery();
            //baglanti.Close();

        }

        private void BtnOda103_Click(object sender, EventArgs e)
        {
            TxtOdaNo.Text = "103";
            //baglanti.Open();
            //SqlCommand komut = new SqlCommand("insert into Oda103(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
            //komut.ExecuteNonQuery();
            //baglanti.Close();
        }

        private void BtnOda201_Click(object sender, EventArgs e)
        {
            TxtOdaNo.Text = "201";
            //baglanti.Open();
            //SqlCommand komut = new SqlCommand("insert into Oda201(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
            //komut.ExecuteNonQuery();
            //baglanti.Close();
        }

        private void BtnOda202_Click(object sender, EventArgs e)
        {
            TxtOdaNo.Text = "202";
            //baglanti.Open();
            //SqlCommand komut = new SqlCommand("insert into Oda202(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
            //komut.ExecuteNonQuery();
            //baglanti.Close();
        }

        private void BtnOda203_Click(object sender, EventArgs e)
        {
            TxtOdaNo.Text = "203";
            //baglanti.Open();
            //SqlCommand komut = new SqlCommand("insert into Oda203(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
            //komut.ExecuteNonQuery();
            //baglanti.Close();
        }

        private void BtnOda301_Click(object sender, EventArgs e)
        {
            TxtOdaNo.Text = "301";
            //baglanti.Open();
            //SqlCommand komut = new SqlCommand("insert into Oda301(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
            //komut.ExecuteNonQuery();
            //baglanti.Close();
        }

        private void BtnOda302_Click(object sender, EventArgs e)
        {
            TxtOdaNo.Text = "302";
            //baglanti.Open();
            //SqlCommand komut = new SqlCommand("insert into Oda302(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
            //komut.ExecuteNonQuery();
            //baglanti.Close();
        }

        private void BtnOda303_Click(object sender, EventArgs e)
        {
            TxtOdaNo.Text = "303";
            //baglanti.Open();
            //SqlCommand komut = new SqlCommand("insert into Oda303(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
            //komut.ExecuteNonQuery();
            //baglanti.Close();
        }

        private void BtnDolu_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Kırmızı Renkli Butonlar Dolu Odaları Gösterir");
        }

        private void BtnBos_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Yeşil Renkli Butonlar Boş Odaları Gösterir");
        }

        private void DtpCikisTarihi_ValueChanged(object sender, EventArgs e)
        {
            int Ucret;
            DateTime KucukTarih = Convert.ToDateTime(DtpGirisTarihi.Text);
            DateTime BuyukTarih = Convert.ToDateTime(DtpCikisTarihi.Text);

            TimeSpan Sonuc; 
                Sonuc = BuyukTarih - KucukTarih;
            string ToplamGun = "";
            ToplamGun = Sonuc.TotalDays.ToString();
            Ucret = Convert.ToInt32(ToplamGun)*450;
            TxtUcret.Text = Ucret.ToString();



        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into MusteriEkle (Adi,Soyadi,Cinsiyet,Telefon,Mail,KimlikNo,OdaNo,Ucret,GirisTarihi,CikisTarihi) values('"+TxtAdi.Text+"','"
                +TxtSoyadi.Text+"','"+CmbCinsiyet.Text+"','"+MskTxtTelefon.Text+"','"+TxtMail.Text+"','"+TxtKimlikNo.Text+"','"+TxtOdaNo.Text+"','"+TxtUcret.Text+"'," +
                "'"+DtpGirisTarihi.Value.ToString("yyyy-MM-dd")+"','"+DtpCikisTarihi.Value.ToString("yyyy-MM-dd")+"')",baglanti);
            komut.ExecuteNonQuery();

            if (TxtOdaNo.Text=="101")
            {
                
                SqlCommand komut2 = new SqlCommand("insert into Oda101(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
                komut2.ExecuteNonQuery();
            }

            if (TxtOdaNo.Text == "102")
            {

                SqlCommand komut3 = new SqlCommand("insert into Oda102(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
                komut3.ExecuteNonQuery();
            }
            if (TxtOdaNo.Text == "103")
            {

                SqlCommand komut4 = new SqlCommand("insert into Oda103(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
                komut4.ExecuteNonQuery();
            }
            if (TxtOdaNo.Text == "201")
            {

                SqlCommand komut5 = new SqlCommand("insert into Oda201(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
                komut5.ExecuteNonQuery();
            }
            if (TxtOdaNo.Text == "202")
            {

                SqlCommand komut6 = new SqlCommand("insert into Oda202(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
                komut6.ExecuteNonQuery();
            }
            if (TxtOdaNo.Text == "203")
            {

                SqlCommand komut7 = new SqlCommand("insert into Oda203(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
                komut7.ExecuteNonQuery();
            }
            if (TxtOdaNo.Text == "301")
            {

                SqlCommand komut8 = new SqlCommand("insert into Oda301(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
                komut8.ExecuteNonQuery();
            }

            if (TxtOdaNo.Text == "302")
            {

                SqlCommand komut9 = new SqlCommand("insert into Oda302(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
                komut9.ExecuteNonQuery();
            }
            if (TxtOdaNo.Text == "303")
            {

                SqlCommand komut10 = new SqlCommand("insert into Oda303(Adi,Soyadi) values('" + TxtAdi.Text + "','" + TxtSoyadi.Text + "')", baglanti);
                komut10.ExecuteNonQuery();
            }

            baglanti.Close();
            MessageBox.Show("Müşteri Kaydı Yapıldı");
        }

        private void FrmYeniMusteri_Load(object sender, EventArgs e)
        {
            //Oda101
            baglanti.Open();
            SqlCommand komut1 = new SqlCommand("Select * from Oda101", baglanti);
            SqlDataReader oku1 = komut1.ExecuteReader();
            while (oku1.Read())
            {
                BtnOda101.Text = oku1["Adi"].ToString() + " " + oku1["Soyadi"].ToString();

            }
            baglanti.Close();
            if (BtnOda101.Text != "101")
            {
                BtnOda101.BackColor = Color.Red;
                BtnOda101.Enabled = false;
            }
            //Oda102
            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("Select * from Oda102", baglanti);
            SqlDataReader oku2 = komut2.ExecuteReader();
            while (oku2.Read())
            {
                BtnOda102.Text = oku2["Adi"].ToString() + " " + oku2["Soyadi"].ToString();

            }
            baglanti.Close();
            if (BtnOda102.Text != "102")
            {
                BtnOda102.BackColor = Color.Red;
                BtnOda102.Enabled = false;
            }
            //Oda103
            baglanti.Open();
            SqlCommand komut3 = new SqlCommand("Select * from Oda103", baglanti);
            SqlDataReader oku3 = komut3.ExecuteReader();
            while (oku3.Read())
            {
                BtnOda103.Text = oku3["Adi"].ToString() + " " + oku3["Soyadi"].ToString();

            }
            baglanti.Close();
            if (BtnOda103.Text != "103")
            {
                BtnOda103.BackColor = Color.Red;
                BtnOda103.Enabled = false;
            }
            //Oda201
            baglanti.Open();
            SqlCommand komut4 = new SqlCommand("Select * from Oda201", baglanti);
            SqlDataReader oku4 = komut4.ExecuteReader();
            while (oku4.Read())
            {
                BtnOda201.Text = oku4["Adi"].ToString() + " " + oku4["Soyadi"].ToString();

            }
            baglanti.Close();
            if (BtnOda201.Text != "201")
            {
                BtnOda201.BackColor = Color.Red;
                BtnOda201.Enabled = false;
            }
            //Oda202
            baglanti.Open();
            SqlCommand komut5 = new SqlCommand("Select * from Oda202", baglanti);
            SqlDataReader oku5 = komut5.ExecuteReader();
            while (oku5.Read())
            {
                BtnOda202.Text = oku5["Adi"].ToString() + " " + oku5["Soyadi"].ToString();

            }
            baglanti.Close();
            if (BtnOda202.Text != "202")
            {
                BtnOda202.BackColor = Color.Red;
                BtnOda202.Enabled = false;
            }
            //Oda203
            baglanti.Open();
            SqlCommand komut6 = new SqlCommand("Select * from Oda203", baglanti);
            SqlDataReader oku6 = komut6.ExecuteReader();
            while (oku6.Read())
            {
                BtnOda203.Text = oku6["Adi"].ToString() + " " + oku6["Soyadi"].ToString();

            }
            baglanti.Close();
            if (BtnOda203.Text != "203")
            {
                BtnOda203.BackColor = Color.Red;
                BtnOda203.Enabled = false;
            }
            //Oda301
            baglanti.Open();
            SqlCommand komut7 = new SqlCommand("Select * from Oda301", baglanti);
            SqlDataReader oku7 = komut7.ExecuteReader();
            while (oku7.Read())
            {
                BtnOda301.Text = oku7["Adi"].ToString() + " " + oku7["Soyadi"].ToString();

            }
            baglanti.Close();
            if (BtnOda301.Text != "301")
            {
                BtnOda301.BackColor = Color.Red;
                BtnOda301.Enabled = false;
            }
            //Oda302
            baglanti.Open();
            SqlCommand komut8 = new SqlCommand("Select * from Oda302", baglanti);
            SqlDataReader oku8 = komut8.ExecuteReader();
            while (oku8.Read())
            {
                BtnOda302.Text = oku8["Adi"].ToString() + " " + oku8["Soyadi"].ToString();

            }
            baglanti.Close();
            if (BtnOda302.Text != "302")
            {
                BtnOda302.BackColor = Color.Red;
                BtnOda302.Enabled = false;
            }
            //Oda303
            baglanti.Open();
            SqlCommand komut9 = new SqlCommand("Select * from Oda303", baglanti);
            SqlDataReader oku9 = komut9.ExecuteReader();
            while (oku9.Read())
            {
                BtnOda303.Text = oku9["Adi"].ToString() + " " + oku9["Soyadi"].ToString();

            }
            baglanti.Close();
            if (BtnOda303.Text != "303")
            {
                BtnOda303.BackColor = Color.Red;
                BtnOda303.Enabled = false;
            }
        }
    }
}
