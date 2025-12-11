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

namespace xinamatiX.com
{
    public partial class FrmYonetmenKayit : Form
    {
        public FrmYonetmenKayit()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=xinamatiXVT;Integrated Security=True");

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            cinsiyet = "1";
        }

        public string resimYolu = "";
        private void btnResimYukle_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "RESİM SEÇME EKRANI";
            ofd.Filter = "PNG | *.png |JPG-JPEG | *.jpg; *.jpeg | All Files | *.*";
            ofd.FilterIndex = 3;
            if (ofd.ShowDialog()==DialogResult.OK)
            {
                pBResim.Image = new Bitmap(ofd.FileName);
                resimYolu = ofd.FileName.ToString();
            }
        }

        private void rBErkek_CheckedChanged(object sender, EventArgs e)
        {
            cinsiyet = "0";
        }
        public string cinsiyet = "0";

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            yasHesaplama();

            if (txtAd.Text != "" && txtSoyad.Text != "" && txtBiyografi.Text != "" && resimYolu != "")
            {
                string adSoyad = txtAd.Text.ToString().ToUpper() + " " + txtSoyad.Text.ToString().ToUpper();

                baglanti.Open();
                SqlCommand kayit = new SqlCommand("insert into tbl_Yonetmen (ADSOYAD,CINSIYET,YAS,BIYOGRAFI,RESİM) VALUES (@p1,@p2,@p3,@p4,@p5)", baglanti);
                kayit.Parameters.AddWithValue("@p1", adSoyad);
                kayit.Parameters.AddWithValue("@p2", cinsiyet);
                kayit.Parameters.AddWithValue("@p3", bYas);
                kayit.Parameters.AddWithValue("@p4", txtBiyografi.Text.ToString().ToUpper());
                kayit.Parameters.AddWithValue("@p5", resimYolu);
                kayit.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("YÖNETMEN KAYIT İŞLEMİ BAŞARILI BİR ŞEKİLDE GERÇEKLETİRİLDİ!");
                aracTemizleme();
            }
            else
            {
                MessageBox.Show("LÜTFEN TÜM ALANLARI EKSİKSİZ BİR ŞEKİLDE DOLDURUNUZ!!");
            }

        }
        void aracTemizleme()
        {
            txtAd.Text = "";
            txtSoyad.Text = "";
            txtBiyografi.Text = "";
            nGun.Value = 1;
            nAy.Value = 1;
            nYil.Value = 2025;
            rBErkek.Checked = true;
            rBKadin.Checked = false;
            lblKarakter.Text = "300";
            cinsiyet = "0";
            bYas = "00";
            pBResim.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (12).jpeg";
            txtAd.Focus();

        }

        public string bYas="00";
        void yasHesaplama()
        {
            string dogum = nGun.Value.ToString() + "-" + nAy.Value.ToString() + "-" + nYil.Value.ToString();

            DateTime dogumTarihi = Convert.ToDateTime(dogum);
            DateTime bugun = DateTime.Today;
            int yas = bugun.Year - dogumTarihi.Year;
            
            //if (yas < 0)
            //{
                //MessageBox.Show("Yaşınız Negatif Olamaz!1");
            //}
            //else if (yas < 18)
            //{
                //MessageBox.Show("Yaşınız 18'den Küçüktür!!");
            //}
            //else
            //{
                //MessageBox.Show(yas.ToString());
            //}
            bYas = yas.ToString();
        }

        private void txtBiyografi_TextChanged(object sender, EventArgs e)
        {
            int karakterSayisi = txtBiyografi.Text.Length;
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
            if(geri<= 10)
            {
                lblKarakter.ForeColor = Color.Red;
            }
            //MessageBox.Show(karakterSayisi.ToString());
        }

        private void FrmYonetmenKayit_Load(object sender, EventArgs e)
        {

        }

        private void pBResim_Click(object sender, EventArgs e)
        {

        }
    }
}
