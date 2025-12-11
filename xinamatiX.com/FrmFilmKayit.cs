using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xinamatiX.com
{
    public partial class FrmFilmKayit : Form
    {
        public FrmFilmKayit()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=xinamatiXVT;Integrated Security=True");
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            verileriSil();
        }
        
        void verileriSil()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("delete from Tbl_Secilen", baglanti);
            komut.ExecuteNonQuery();
            baglanti.Close();
        }
        private void rB1_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "1";
        }

        private void rB2_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "2";
        }

        private void rB3_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "3";
        }

        private void rB4_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "4";
        }

        private void rB5_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "5";
        }

        private void rB6_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "6";
        }

        private void rB7_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "7";
        }

        private void rB8_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "8";
        }

        private void rB9_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "9";
        }

        private void rB10_CheckedChanged(object sender, EventArgs e)
        {
            lblRating.Text = "10";
        }
        private void groupBox9_Enter(object sender, EventArgs e)
        {

        }
        string resimYolu = "";
        private void btnResimYukle_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "RESİM SEÇME EKRANI";
            ofd.Filter = "PNG | *.png |JPG-JPEG | *.jpg; *.jpeg | All Files | *.*";
            ofd.FilterIndex = 3;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pBResim.Image = new Bitmap(ofd.FileName);
                resimYolu = ofd.FileName.ToString();
            }
        }

        private void txtFilmDetay_TextChanged(object sender, EventArgs e)
        {
            int karakterSayisi = txtFilmDetay.Text.Length;
            int geri = 300 - karakterSayisi;
            lblKarakter.Text = geri.ToString();
            if (geri > 20)
            {
                lblKarakter.ForeColor = Color.DarkSlateBlue;
            }
            if (geri <= 20)
            {
                lblKarakter.ForeColor = Color.Green;
            }
            if (geri <= 10)
            {
                lblKarakter.ForeColor = Color.Red;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FrmFilmKayit_Load(object sender, EventArgs e)
        {
            yListesiGetir();
            oListesiGetir();
            bugununTarihi();
            txtFilmAdi.Focus();
        }
        void bugununTarihi()
        {
            nGun.Value = DateTime.Today.Day;
            nAy.Value = DateTime.Today.Month;
            nYil.Value = DateTime.Today.Year;
        }
        void yListesiGetir()
        {
            string sorgu = "select * from tbl_Yonetmen ORDER BY ADSOYAD ASC";
            fYonetmenPaneli.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                yListeAraci arac = new yListeAraci();
                arac.lblAdi.Text = oku["ADSOYAD"].ToString();
                fYonetmenPaneli.Controls.Add(arac);
            }
            baglanti.Close();
        }
        void oListesiGetir()
        {
            string sorgu = "select * from tbl_Oyuncular ORDER BY ADSOYAD ASC";
            fOyuncuPaneli.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                oListeAraci arac = new oListeAraci();
                arac.lblAdi.Text = oku["ADSOYAD"].ToString();
                fOyuncuPaneli.Controls.Add(arac);
            }
            baglanti.Close();
        }

        private void txtYonetmenAra_TextChanged(object sender, EventArgs e)
        {
            yonetmenAra();
        }
        private void textBox1_MouseMove(object sender, MouseEventArgs e)
        {
        }

        private void textBox1_MouseLeave(object sender, EventArgs e)
        {
        }
        private void txtOyuncuAra_MouseMove(object sender, MouseEventArgs e)
        {
            lblOyuncuAra.Visible = true;
        }

        private void txtOyuncuAra_MouseLeave(object sender, EventArgs e)
        {
            lblOyuncuAra.Visible = false;
        }
        private void lblOyuncuAra_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void txtYonetmenAra_MouseMove(object sender, MouseEventArgs e)
        {
            lblYonetmenAra.Visible = true;
        }

        private void txtYonetmenAra_MouseLeave(object sender, EventArgs e)
        {
            lblYonetmenAra.Visible = false;
        }

        private void txtOyuncuAra_TextChanged(object sender, EventArgs e)
        {
            oyuncuAra();
        }
        void oyuncuAra()
        {
            string sorgu = "select * from tbl_Oyuncular Where ADSOYAD Like'%" + txtOyuncuAra.Text + "%' collate Turkish_CI_AS ORDER BY ADSOYAD ASC";
            fOyuncuPaneli.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                oListeAraci arac = new oListeAraci();
                arac.lblAdi.Text = oku["ADSOYAD"].ToString();
                fOyuncuPaneli.Controls.Add(arac);
            }
            baglanti.Close();
        }

        void yonetmenAra()
        {
            string sorgu = "select * from tbl_Yonetmen Where ADSOYAD Like'%" + txtYonetmenAra.Text + "%' collate Turkish_CI_AS ORDER BY ADSOYAD ASC";
            fYonetmenPaneli.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                yListeAraci arac = new yListeAraci();
                arac.lblAdi.Text = oku["ADSOYAD"].ToString();
                fYonetmenPaneli.Controls.Add(arac);
            }
            baglanti.Close();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void lblAksiyon_Click(object sender, EventArgs e)
        {
            if (lblAksiyon.ForeColor == Color.DarkSlateBlue)
            {
                lblAksiyon.ForeColor = Color.MediumVioletRed;
            }
            else
            {
                lblAksiyon.ForeColor = Color.DarkSlateBlue;
            }
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            if (label2.ForeColor == Color.DarkSlateBlue)
            {
                label2.ForeColor = Color.MediumVioletRed;
            }
            else
            {
                label2.ForeColor = Color.DarkSlateBlue;
            }
        }

        private void lblKorku_Click(object sender, EventArgs e)
        {
            if (lblKorku.ForeColor == Color.DarkSlateBlue)
            {
                lblKorku.ForeColor = Color.MediumVioletRed;
            }
            else
            {
                lblKorku.ForeColor = Color.DarkSlateBlue;
            }
        }

        private void lblGerilim_Click(object sender, EventArgs e)
        {
            if (lblGerilim.ForeColor == Color.DarkSlateBlue)
            {
                lblGerilim.ForeColor = Color.MediumVioletRed;
            }
            else
            {
                lblGerilim.ForeColor = Color.DarkSlateBlue;
            }
        }

        private void lblDrama_Click(object sender, EventArgs e)
        {
            if (lblDrama.ForeColor == Color.DarkSlateBlue)
            {
                lblDrama.ForeColor = Color.MediumVioletRed;
            }
            else
            {
                lblDrama.ForeColor = Color.DarkSlateBlue;
            }
        }

        

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void lblTurkce_Click(object sender, EventArgs e)
        {
            if (lblTurkce.ForeColor == Color.DarkSlateBlue)
            {
                lblTurkce.ForeColor = Color.DarkRed;
            }
            else
            {
                lblTurkce.ForeColor = Color.DarkSlateBlue;
            }
        }

        private void lbl_Ingılızce_Click(object sender, EventArgs e)
        {
            if (lbl_Ingılızce.ForeColor == Color.DarkSlateBlue)
            {
                lbl_Ingılızce.ForeColor = Color.DarkRed;
            }
            else
            {
                lbl_Ingılızce.ForeColor = Color.DarkSlateBlue;
            }
        }

        private void lbl_Altyazı_Click(object sender, EventArgs e)
        {
            if (lbl_Altyazı.ForeColor == Color.DarkSlateBlue)
            {
                lbl_Altyazı.ForeColor = Color.DarkRed;
            }
            else
            {
                lbl_Altyazı.ForeColor = Color.DarkSlateBlue;
            }
        }


        private void lblKorkuSiddet_Click(object sender, EventArgs e)
        {
            if (lblKorkuSiddet.ForeColor == Color.DarkSlateBlue)
            {
                lblKorkuSiddet.ForeColor = Color.SaddleBrown;
                pb1.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (20).jpeg";
            }
            else
            {
                lblKorkuSiddet.ForeColor = Color.DarkSlateBlue;
                pb1.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (17).jpeg";
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            if (label3.ForeColor == Color.DarkSlateBlue)
            {
                label3.ForeColor = Color.SaddleBrown;
                pb2.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (20).jpeg";
            }
            else
            {
                label3.ForeColor = Color.DarkSlateBlue;
                pb2.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (17).jpeg";
            }
        }

        private void lblGenel_Click(object sender, EventArgs e)
        {
            if (lblGenel.ForeColor == Color.DarkSlateBlue)
            {
                lblGenel.ForeColor = Color.SaddleBrown;
                pb4.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (20).jpeg";
            }
            else
            {
                lblGenel.ForeColor = Color.DarkSlateBlue;
                pb4.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (17).jpeg";
            }
        }

        private void lblCins_Click(object sender, EventArgs e)
        {
            if (lblCins.ForeColor == Color.DarkSlateBlue)
            {
                lblCins.ForeColor = Color.SaddleBrown;
                pb3.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (20).jpeg";
            }
            else
            {
                lblCins.ForeColor = Color.DarkSlateBlue;
                pb3.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (17).jpeg";
            }
        }

        private void lblYedi_Click(object sender, EventArgs e)
        {
            if (lblYedi.ForeColor == Color.DarkSlateBlue)
            {
                lblYedi.ForeColor = Color.SaddleBrown;
                pb5.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (20).jpeg";
            }
            else
            {
                lblYedi.ForeColor = Color.DarkSlateBlue;
                pb5.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (17).jpeg";
            }
        }

        private void lblOnUc_Click(object sender, EventArgs e)
        {
            if (lblOnUc.ForeColor == Color.DarkSlateBlue)
            {
                lblOnUc.ForeColor = Color.SaddleBrown;
                pb6.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (20).jpeg";
            }
            else
            {
                lblOnUc.ForeColor = Color.DarkSlateBlue;
                pb6.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (17).jpeg";
            }
        }


        private void button5_Click(object sender, EventArgs e)
        {
            vizyonTarihiHesapla();
        }

        string vTarih = "";
        string durum = "0";
        void vizyonTarihiHesapla()
        {
            vTarih = nGun.Value + "-" + nAy.Value + "-" + nYil.Value;
            DateTime dVTarih = Convert.ToDateTime(vTarih);
            DateTime bugunTarihi = DateTime.Today;

            TimeSpan tSpan = dVTarih - bugunTarihi;

            if (tSpan.TotalDays < 0)
            {
                MessageBox.Show("GEÇMİŞ TARİHLERE AİT FİLM EKLEMESİ YAPILAMAZ!!");
                bugununTarihi();
            }
            else if (tSpan.TotalDays == 0)
            {
                MessageBox.Show(txtFilmAdi.Text.ToUpper()+" FİLMİ BUGÜN VİZYONDA!");
                durum = "1";
            }
            else
            {
                MessageBox.Show(txtFilmAdi.Text.ToUpper()+" "+tSpan.TotalDays.ToString()+" GÜN SONRA VİZYONA GİRECEKTİR!");
                durum = "0";
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTarih.Text = DateTime.Now.ToShortDateString();
            lblSaat.Text = DateTime.Now.ToShortTimeString();
        }

        string yonetmen = "";
        string oyuncu = "";

        void secilenYonetmen()
        {
            yonetmen = "";

            string sorgu = "select * from Tbl_Secilen WHERE TUR='YÖNETMEN'";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu,baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                yonetmen += " ," + oku["KISI"].ToString();
            }
            baglanti.Close();
        }

        void secilenOyuncu()
        {
            oyuncu = "";
            string sorgu = "select * from Tbl_Secilen WHERE TUR='OYUNCU'";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                oyuncu += " ," + oku["KISI"].ToString();
            }

            baglanti.Close();
        }
         void temizlemeMetodu()
        {
            this.Controls.Clear();
            this.InitializeComponent();

            txtFilmAdi.Focus();
            verileriSil();
            yListesiGetir();
            oListesiGetir();
            bugununTarihi();
        }
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            secilenYonetmen();
            secilenOyuncu();

            tur();
            ozellik();
            bicim();


            if (txtFilmAdi.Text != "" && txtFilmDetay.Text != "" && yonetmen != "" && oyuncu != "" && resimYolu != "" && vTarih != "" && secilenBicim!="" && secilenOzellik!="" && secilenTur!="")
            {
                string sorgu = "insert into Tbl_Filmler (ADI,TURU,OZELLIKLERI,BICIMI,YONETMEN,OYUNCU,DETAY,PUAN,AFIS,TARIH,DURUM) VALUES (@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11)";
                baglanti.Open();
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", txtFilmAdi.Text.ToUpper());
                if (secilenTur.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p2", secilenTur.Substring(2));
                }
                else
                {
                    komut.Parameters.AddWithValue("@p2", secilenTur);
                }

                if (secilenOzellik.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p3", secilenOzellik.Substring(2));
                }
                else
                {
                    komut.Parameters.AddWithValue("@p3", secilenOzellik);
                }

                if (secilenBicim.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p4", secilenBicim.Substring(2));
                }
                else
                {
                    komut.Parameters.AddWithValue("@p4", secilenBicim);
                }
                if (yonetmen.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p5", yonetmen.Substring(2));
                }
                else
                {
                    komut.Parameters.AddWithValue("@p5", yonetmen);
                }
                if (oyuncu.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p6", oyuncu.Substring(2));
                }
                else
                {
                    komut.Parameters.AddWithValue("@p6", oyuncu);
                }
                komut.Parameters.AddWithValue("@p7", txtFilmDetay.Text.ToUpper());
                komut.Parameters.AddWithValue("@p8", lblRating.Text);
                komut.Parameters.AddWithValue("@p9", resimYolu);
                komut.Parameters.AddWithValue("@p10", vTarih);
                komut.Parameters.AddWithValue("@p11", durum);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("FİLM KAYDI BAŞARILI BİR ŞEKİLDE EKLENDİ!");
                temizlemeMetodu();
            }
            else
            {
                MessageBox.Show("LÜTFEN İLGİLİ SEÇİMLERİ YAPINIZ!!");
            }
        }
        string secilenTur = "";
        string secilenOzellik = "";
        string secilenBicim = "";
        void tur()
        {
            foreach (Control arac in grBTur.Controls)
            {
                if (arac is Label)
                {
                    if (arac.ForeColor == Color.DarkSlateBlue)
                    {

                    }
                    else
                    {
                        secilenTur += " ," + arac.Text.ToString();
                    }
                }
            }
        }

        void ozellik()
        {
            foreach (Control arac in grBOzellikler.Controls)
            {
                if (arac is Label)
                {
                    if (arac.ForeColor == Color.DarkSlateBlue)
                    {

                    }
                    else
                    {
                        secilenOzellik += " ," + arac.Text.ToString();
                    }
                }
            }
        }

        void bicim()
        {
            foreach (Control arac in grBicim.Controls)
            {
                if (arac is Label)
                {
                    if (arac.ForeColor == Color.DarkSlateBlue)
                    {

                    }
                    else
                    {
                        secilenBicim += " ," + arac.Text.ToString();
                    }
                }
            }
        }

        private void lblKomedi_Click(object sender, EventArgs e)
        {
            if (lblKomedi.ForeColor == Color.DarkSlateBlue)
            {
                lblKomedi.ForeColor = Color.MediumVioletRed;
            }
            else
            {
                lblKomedi.ForeColor = Color.DarkSlateBlue;
            }
        }
    }
}
