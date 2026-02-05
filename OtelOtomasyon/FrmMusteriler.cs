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
    public partial class FrmMusteriler : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=REVERAN;Initial Catalog=BestApartHotel;Integrated Security=True");
        public FrmMusteriler()
        {
            InitializeComponent();
        }
        private void verigoster()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select * from MusteriEkle", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                ListViewItem ekle = new ListViewItem();
                ekle.Text = oku["MusteriID"].ToString();
                ekle.SubItems.Add(oku["Adi"].ToString());
                ekle.SubItems.Add(oku["Soyadi"].ToString());
                ekle.SubItems.Add(oku["Cinsiyet"].ToString());
                ekle.SubItems.Add(oku["Telefon"].ToString());
                ekle.SubItems.Add(oku["Mail"].ToString());
                ekle.SubItems.Add(oku["KimlikNo"].ToString());
                ekle.SubItems.Add(oku["OdaNo"].ToString());
                ekle.SubItems.Add(oku["Ucret"].ToString());
                ekle.SubItems.Add(oku["GirisTarihi"].ToString());
                ekle.SubItems.Add(oku["CikisTarihi"].ToString());

                listView1.Items.Add(ekle);
            }
            baglanti.Close();
        }
       

        private void button1_Click_1(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            verigoster();
        }
        int id = 0;
        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            id = int.Parse(listView1.SelectedItems[0].SubItems[0].Text);
            TxtAdi.Text = listView1.SelectedItems[0].SubItems[1].Text;
            TxtSoyadi.Text = listView1.SelectedItems[0].SubItems[2].Text;
            CmbCinsiyet.Text= listView1.SelectedItems[0].SubItems[3].Text;
            MskTxtTelefon.Text = listView1.SelectedItems[0].SubItems[4].Text;
            TxtMail.Text = listView1.SelectedItems[0].SubItems[5].Text;
            TxtKimlikNo.Text = listView1.SelectedItems[0].SubItems[6].Text;
            TxtOdaNo.Text = listView1.SelectedItems[0].SubItems[7].Text;
            TxtUcret.Text = listView1.SelectedItems[0].SubItems[8].Text;
            DtpGirisTarihi.Text = listView1.SelectedItems[0].SubItems[9].Text;
            DtpCikisTarihi.Text = listView1.SelectedItems[0].SubItems[10].Text;

        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (TxtOdaNo.Text=="101")
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from MusteriEkle where MusteriID=" + id + "", baglanti);
                komut.ExecuteNonQuery();
                SqlCommand komut2 = new SqlCommand("delete from Oda101", baglanti);
                komut2.ExecuteNonQuery();
                baglanti.Close();
                listView1.Items.Clear();
                verigoster();
                MessageBox.Show("Kayıt Silindi");
            }

            if (TxtOdaNo.Text == "102")
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from MusteriEkle where MusteriID=" + id + "", baglanti);
                komut.ExecuteNonQuery();
                SqlCommand komut2 = new SqlCommand("delete from Oda102", baglanti);
                komut2.ExecuteNonQuery();
                baglanti.Close();
                listView1.Items.Clear();
                verigoster();
                MessageBox.Show("Kayıt Silindi");
            }

            if (TxtOdaNo.Text == "103")
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from MusteriEkle where MusteriID=" + id + "", baglanti);
                komut.ExecuteNonQuery();
                SqlCommand komut2 = new SqlCommand("delete from Oda103", baglanti);
                komut2.ExecuteNonQuery();
                baglanti.Close();
                listView1.Items.Clear();
                verigoster();
                MessageBox.Show("Kayıt Silindi");
            }

            if (TxtOdaNo.Text == "201")
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from MusteriEkle where MusteriID=" + id + "", baglanti);
                komut.ExecuteNonQuery();
                SqlCommand komut2 = new SqlCommand("delete from Oda201", baglanti);
                komut2.ExecuteNonQuery();
                baglanti.Close();
                listView1.Items.Clear();
                verigoster();
                MessageBox.Show("Kayıt Silindi");
            }

            if (TxtOdaNo.Text == "202")
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from MusteriEkle where MusteriID=" + id + "", baglanti);
                komut.ExecuteNonQuery();
                SqlCommand komut2 = new SqlCommand("delete from Oda202", baglanti);
                komut2.ExecuteNonQuery();
                baglanti.Close();
                listView1.Items.Clear();
                verigoster();
                MessageBox.Show("Kayıt Silindi");
            }
            if (TxtOdaNo.Text == "203")
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from MusteriEkle where MusteriID=" + id + "", baglanti);
                komut.ExecuteNonQuery();
                SqlCommand komut2 = new SqlCommand("delete from Oda203", baglanti);
                komut2.ExecuteNonQuery();
                baglanti.Close();
                listView1.Items.Clear();
                verigoster();
                MessageBox.Show("Kayıt Silindi");
            }
            if (TxtOdaNo.Text == "301")
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from MusteriEkle where MusteriID=" + id + "", baglanti);
                komut.ExecuteNonQuery();
                SqlCommand komut2 = new SqlCommand("delete from Oda301", baglanti);
                komut2.ExecuteNonQuery();
                baglanti.Close();
                listView1.Items.Clear();
                verigoster();
                MessageBox.Show("Kayıt Silindi");
            }

            if (TxtOdaNo.Text == "302")
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from MusteriEkle where MusteriID=" + id + "", baglanti);
                komut.ExecuteNonQuery();
                SqlCommand komut2 = new SqlCommand("delete from Oda302", baglanti);
                komut2.ExecuteNonQuery();
                baglanti.Close();
                listView1.Items.Clear();
                verigoster();
                MessageBox.Show("Kayıt Silindi");
            }

            if (TxtOdaNo.Text == "303")
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from MusteriEkle where MusteriID=" + id + "", baglanti);
                komut.ExecuteNonQuery();
                SqlCommand komut2 = new SqlCommand("delete from Oda303", baglanti);
                komut2.ExecuteNonQuery();
                baglanti.Close();
                listView1.Items.Clear();
                verigoster();
                MessageBox.Show("Kayıt Silindi");
            }

        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            TxtAdi.Clear();
            TxtSoyadi.Clear();
            CmbCinsiyet.Text = "";
            MskTxtTelefon.Clear();
            TxtMail.Clear();
            TxtKimlikNo.Clear();
            TxtOdaNo.Clear();
            TxtUcret.Clear();
            DtpGirisTarihi.Text = "";
            DtpCikisTarihi.Text = "";

        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {   
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update MusteriEkle set Adi=@Adi,Soyadi=@Soyadi,Cinsiyet=@Cinsiyet," +
                "Telefon=@Telefon,Mail=@Mail,KimlikNo=@KimlikNo,OdaNo=@OdaNo,Ucret=@Ucret,GirisTarihi=@GirisTarihi,CikisTarihi=@CikisTarihi where MusteriID="+id+"",baglanti);
            komut.Parameters.AddWithValue("@Adi", TxtAdi.Text);
            komut.Parameters.AddWithValue("@Soyadi", TxtSoyadi.Text);
            komut.Parameters.AddWithValue("@Cinsiyet", CmbCinsiyet.Text);
            komut.Parameters.AddWithValue("@Telefon", MskTxtTelefon.Text);
            komut.Parameters.AddWithValue("@Mail", TxtMail.Text);
            komut.Parameters.AddWithValue("@KimlikNo", TxtKimlikNo.Text);
            komut.Parameters.AddWithValue("@OdaNo", TxtOdaNo.Text);
            komut.Parameters.AddWithValue("@Ucret", TxtUcret.Text);
            komut.Parameters.AddWithValue("@GirisTarihi", DtpGirisTarihi.Value.ToString("yyyy-MM-dd"));
            komut.Parameters.AddWithValue("@CikisTarihi", DtpCikisTarihi.Value.ToString("yyyy-MM-dd"));
            komut.ExecuteNonQuery();
            baglanti.Close();
            listView1.Items.Clear();
            verigoster();
            MessageBox.Show("Güncelleme Başarılı");
            
        }

        private void BtnAra_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            listView1.Items.Clear();
            SqlCommand komut = new SqlCommand("Select * from MusteriEkle where Adi like '"+TxtArama.Text+"%'", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                ListViewItem ekle = new ListViewItem();
                ekle.Text = oku["MusteriID"].ToString();
                ekle.SubItems.Add(oku["Adi"].ToString());
                ekle.SubItems.Add(oku["Soyadi"].ToString());
                ekle.SubItems.Add(oku["Cinsiyet"].ToString());
                ekle.SubItems.Add(oku["Telefon"].ToString());
                ekle.SubItems.Add(oku["Mail"].ToString());
                ekle.SubItems.Add(oku["KimlikNo"].ToString());
                ekle.SubItems.Add(oku["OdaNo"].ToString());
                ekle.SubItems.Add(oku["Ucret"].ToString());
                ekle.SubItems.Add(oku["GirisTarihi"].ToString());
                ekle.SubItems.Add(oku["CikisTarihi"].ToString());

                listView1.Items.Add(ekle);
            }
            baglanti.Close();
            
            

        }
    }
}
