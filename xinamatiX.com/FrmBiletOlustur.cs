using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    public partial class FrmBiletOlustur : Form
    {
        public FrmBiletOlustur()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=xinamatiXVT;Integrated Security=True");

        private void FrmBiletOlustur_Load(object sender, EventArgs e)
        {
            FilmAdiGetir();
            biletNolustur();
        }
        void biletNolustur()
        {
            Random rastgele = new Random();
            string karakterler = "1234567899878875645433565768790098675645346543210908747754";
            string kod = "";

            for(int i=1; i<11; i++)
            {
                kod += karakterler[rastgele.Next(karakterler.Length)];
            }
            txtBarkod.Text = kod.ToString();
        }
        void FilmAdiGetir()
        {
            string sorgu = "select * from Tbl_Filmler ORDER BY ADI ASC";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                string gelenTarih = oku["TARIH"].ToString();

                DateTime fTarih = Convert.ToDateTime(gelenTarih);
                DateTime bugun = DateTime.Today;

                TimeSpan timeSpan = fTarih - bugun;
                if (timeSpan.TotalDays <= 0)
                {
                    cbFilmAdi.Items.Add(oku["ADI"].ToString());
                }
            }
            baglanti.Close();
        }

        private void cbFilmAdi_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbTarih.Items.Clear();
            string sorgu = "select DISTINCT TARIH from Tbl_Kontrol WHERE FILMADI=@filmadi";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@filmadi", cbFilmAdi.Text.ToString());
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                cbTarih.Items.Add(oku["TARIH"].ToString());
            }
            baglanti.Close();
        }
        private void cbTarih_SelectedIndexChanged(object sender, EventArgs e)
        {
            panelSEANS.Controls.Clear();
            string saatler = "";

            string sorgu = "select DISTINCT SAAT from Tbl_Kontrol WHERE FILMADI=@filmadi AND TARIH=@tarih";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@filmadi", cbFilmAdi.Text.ToString());
            komut.Parameters.AddWithValue("@tarih", cbTarih.Text.ToString());
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                saatler = oku["SAAT"].ToString();
                RadioButton rnd = new RadioButton();
                rnd.Text = saatler;
                rnd.ForeColor = Color.MediumVioletRed;
                rnd.FlatStyle = FlatStyle.Flat;
                rnd.CheckedChanged += new EventHandler(SeansSaatleri);
                panelSEANS.Controls.Add(rnd);

            }
            baglanti.Close();
        }
        private void SeansSaatleri(object sender, EventArgs e)
        {
            foreach(RadioButton item in panelSEANS.Controls)
            {
                if (item.Checked)
                {
                    lblSeansSec.Text = item.Text;
                    cbSalon.Items.Clear();

                    string sorgu = "select DISTINCT SALONADI from Tbl_Kontrol WHERE FILMADI=@filmadi AND TARIH=@tarih AND SAAT=@saat";
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@filmadi", cbFilmAdi.Text.ToString());
                    komut.Parameters.AddWithValue("@tarih", cbTarih.Text.ToString());
                    komut.Parameters.AddWithValue("@saat", lblSeansSec.Text.ToString());
                    SqlDataReader oku = komut.ExecuteReader();
                    while (oku.Read())
                    {
                        cbSalon.Items.Add(oku["SALONADI"].ToString());

                    }
                    baglanti.Close();
                }
            }
        }

        void biletNoSorgula()
        {
            string sorgu = "select * from Tbl_Bilet where BKOD=@no";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu ,baglanti);
            komut.Parameters.AddWithValue("@no",txtBarkod.Text.ToString());
            SqlDataReader oku = komut.ExecuteReader();
            if (!oku.Read())
            {
                kaydetMETODU();
            }
            else
            {
                biletNolustur();
                baglanti.Close();
                biletNoSorgula();
            }

                baglanti.Close();
        }

        void kaydetMETODU()
        {
            string sorgu = "insert into Tbl_Bilet (BKOD, ADSOYAD, TELNO, KOLTUKNO, FILMADI, TARIH, SAAT, SALON, TUR, ISLEMSAATI) Values (@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10)";
            baglanti.Close();
            baglanti.Open();
            SqlCommand kayit = new SqlCommand(sorgu, baglanti);
            kayit.Parameters.AddWithValue("@p1", txtBarkod.Text.ToString());
            kayit.Parameters.AddWithValue("@p2", txtAdSoyad.Text.ToUpper().ToString());
            kayit.Parameters.AddWithValue("@p3", txtTelNo.Text.ToString());
            kayit.Parameters.AddWithValue("@p4", txtKoltuklar.Text.ToString());
            kayit.Parameters.AddWithValue("@p5", cbFilmAdi.Text.ToString());
            kayit.Parameters.AddWithValue("@p6", cbTarih.Text.ToString());
            kayit.Parameters.AddWithValue("@p7", lblSeansSec.Text.ToString());
            kayit.Parameters.AddWithValue("@p8", cbSalon.Text.ToString());
            kayit.Parameters.AddWithValue("@p9", cbBiletTuru.Text.ToString());
            kayit.Parameters.AddWithValue("@p10", DateTime.Now.ToString());
            kayit.ExecuteNonQuery();
            baglanti.Close();

            baglanti.Open();
            string sorgu2 = "UPDATE Tbl_Kontrol SET KOLTUKLAR = @numara WHERE FILMADI = @filmadi AND TARIH = @tarih AND SAAT = @saat AND SALONADI = @salonadi ";
            SqlCommand guncelle = new SqlCommand(sorgu2,baglanti);
            guncelle.Parameters.AddWithValue("@numara", lblGelenKoltuk.Text.ToString() + "," + txtKoltuklar.Text.ToString());
            guncelle.Parameters.AddWithValue("@filmadi", cbFilmAdi.Text.ToString());
            guncelle.Parameters.AddWithValue("@tarih", cbTarih.Text.ToString());
            guncelle.Parameters.AddWithValue("@saat", lblSeansSec.Text.ToString());
            guncelle.Parameters.AddWithValue("@salonadi", cbSalon.Text.ToString());
            guncelle.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("BİLET SATIŞI BAŞARILI BİR ŞEKİLDE GERÇEKLEŞTİRİLDİ!");
            salonDurumGeldi();

            lblGelenKoltuk.Text = "";
            listeGelenKoltuk.Items.Clear();
            lbBelirlenen.Items.Clear();
            txtKoltuklar.Text = "";

        }
        private void btnOlustur_Click(object sender, EventArgs e)
        {
            if (txtAdSoyad.Text != "" && txtBarkod.Text != "" && txtKoltuklar.Text != "" && txtTelNo.Text != "" && cbBiletTuru.Text != "" && cbFilmAdi.Text != "" && cbTarih.Text != "")
            {
                biletNoSorgula();
            }
            else
            {
                MessageBox.Show("LÜTFEN TÜM ALANLARI EKSİKSİZ DOLDURUNUZ!!");
            }
        }
        
        void secTiklerimiz()
        {
            txtKoltuklar.Text = "";
            foreach (string item in lbBelirlenen.Items)
            {
                txtKoltuklar.Text += "," + item;
            }
            if (txtKoltuklar.Text.Length > 1)
            {
                txtKoltuklar.Text = txtKoltuklar.Text.Substring(1);
            }
        }
        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.ForeColor == Color.Black)//acık pembe//dolu
            {
                MessageBox.Show("BU KOLTUK DOLUDUR!");
            }
            else
            {
                if (btn.ForeColor == Color.White)
                {
                    btn.ForeColor = Color.Blue;
                    lbBelirlenen.Items.Add(btn.Text);
                    secTiklerimiz();
                }
                else
                {
                    btn.ForeColor = Color.White;
                    lbBelirlenen.Items.Remove(btn.Text);
                    secTiklerimiz();
                }
            }
            
        }
        private void cbSalon_SelectedIndexChanged(object sender, EventArgs e)
        {
            salonDurumGeldi();
        }

        void salonDurumGeldi()
        {
            string sorgu = "select * from tbl_Salonlar WHERE SALONADI=@salonadi";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@salonadi", cbSalon.Text.ToString());
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                lblKoltukSayisi.Text = (oku["KOLTUKSAYISI"].ToString());

            }
            baglanti.Close();
            koltukGetir();
            DOLDUR();
        }

        void DOLDUR()
        {
            KoltukPaneli.Controls.Clear();
            int sayi = Convert.ToInt16(lblKoltukSayisi.Text);
            for (int i = 1; i <= sayi; i++)
            {
                Button btn = new Button();

                if (i <= 11)
                {
                    btn.Text = "A" + i.ToString();
                    btn.Name = "A" + i.ToString();
                }

                else if (i <= 22)
                {
                    btn.Text = "B" + (i-11).ToString();
                    btn.Name = "B" + (i - 11).ToString();
                }

                else if (i <= 33)
                {
                    btn.Text = "C" + (i - 11*2).ToString();
                    btn.Name = "C" + (i - 11*2).ToString();
                }
                else if (i <= 44)
                {
                    btn.Text = "D" + (i - 11*3).ToString();
                    btn.Name = "D" + (i - 11*3).ToString();
                }

                else if (i <= 55)
                {
                    btn.Text = "E" + (i - 11*4).ToString();
                    btn.Name = "E" + (i - 11*4).ToString();
                }

                else if (i <= 66)
                {
                    btn.Text = "F" + (i - 11 * 5).ToString();
                    btn.Name = "F" + (i - 11 * 5).ToString();
                }

                else if (i <= 77)
                {
                    btn.Text = "G" + (i - 11 * 6).ToString();
                    btn.Name = "G" + (i - 11 * 6).ToString();
                }
                else if (i <= 88)
                {
                    btn.Text = "H" + (i - 11 * 7).ToString();
                    btn.Name = "H" + (i - 11 * 7).ToString();
                }
                btn.Width = 45;
                btn.Height = 45;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new System.Drawing.Font("Segoe UI Semibold", 10);
                btn.BackColor = Color.White;
                btn.ForeColor = Color.Purple;
                btn.Click += Btn_Click;

                if (listeGelenKoltuk.Items.Contains(btn.Text))
                {
                    btn.ForeColor = Color.Black;
                    btn.BackColor = Color.Pink; //seçilen koltuk
                }
                else
                {
                    btn.ForeColor = Color.White;
                    btn.BackColor = Color.DeepPink; //seçilmeyen kotuk
                }

                KoltukPaneli.Controls.Add(btn);
            }
        }
        void koltukGetir()
        {
            lblGelenKoltuk.Text = "";
            string sorgu = "select * from Tbl_Kontrol WHERE FILMADI=@filmadi AND TARIH=@tarih  AND SAAT=@saat  AND SALONADI=@salonadi";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@filmadi", cbFilmAdi.Text.ToString());
            komut.Parameters.AddWithValue("@tarih", cbTarih.Text.ToString());
            komut.Parameters.AddWithValue("@saat", lblSeansSec.Text.ToString());
            komut.Parameters.AddWithValue("@salonadi", cbSalon.Text.ToString());
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                lblGelenKoltuk.Text += " ," + oku["KOLTUKLAR"].ToString();
                if (lblGelenKoltuk.Text.Length > 2)
                {
                    lblGelenKoltuk.Text = lblGelenKoltuk.Text.Substring(2);
                }
                else
                {
                    lblGelenKoltuk.Text = "";
                }
            }
            baglanti.Close();
            koltukAyırma();
        }

        void koltukAyırma()
        {
            listeGelenKoltuk.Items.Clear();
            string no = "";
            string [] sec;
            no = lblGelenKoltuk.Text.ToString();
            sec = no.Split(',');
            foreach(string bulunan in sec)
            {
                listeGelenKoltuk.Items.Add(bulunan);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtAdSoyad.Text = "";
            txtTelNo.Text = "";
            txtKoltuklar.Text = "";
            cbBiletTuru.Text = "";
            cbSalon.Text = "";
            cbTarih.Text = "";
            txtBarkod.Text = "";
            lblGelenKoltuk.Text = "";
            lblKoltukSayisi.Text = "";
            lblSeansSec.Text = "";
            cbSalon.Items.Clear();
            cbTarih.Items.Clear();
            cbBiletTuru.Items.Clear();
            cbBiletTuru.Items.Add("YETİŞKİN");
            cbBiletTuru.Items.Add("ÖĞRENCİ");
            biletNolustur();
            panelSEANS.Controls.Clear();
            KoltukPaneli.Controls.Clear();
            lbBelirlenen.Items.Clear();
            listeGelenKoltuk.Items.Clear();
            cbFilmAdi.Items.Clear();
            FilmAdiGetir();
            txtAdSoyad.Focus();


        }

        private void lbBelirlenen_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panelSEANS_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
