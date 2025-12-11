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
    public partial class FrmBiletDetay : Form
    {
        public FrmBiletDetay()
        {
            InitializeComponent();
        }

        public string biletNo = "";
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=xinamatiXVT;Integrated Security=True");
        private void FrmBiletDetay_Load(object sender, EventArgs e)
        {
            lblBiletNo.Text = biletNo;
            lblBiletNo2.Text = biletNo;
            barkotNolustur();
            bilgiGetir();
        }
        void bilgiGetir()
        {
            string sorgu = "select * from Tbl_Bilet where BKOD=@kod ";
            baglanti.Open();
            SqlCommand getir = new SqlCommand(sorgu,baglanti);
            getir.Parameters.AddWithValue("@kod",biletNo);
            SqlDataReader oku = getir.ExecuteReader();
            if (oku.Read())
            {
                lblFilmAdi.Text = oku["FILMADI"].ToString();
                lblFilmAdi2.Text = oku["FILMADI"].ToString();
                lblTelNo.Text = oku["TELNO"].ToString();
                lblAdSoyad.Text = oku["ADSOYAD"].ToString();
                lblBiletTuru.Text = oku["TUR"].ToString();
                lblSalonAdi.Text= oku["SALON"].ToString();
                lblSalon2.Text = oku["SALON"].ToString();
                lblTarih2.Text = oku["TARIH"].ToString() + " " + oku["SAAT"].ToString();
                lblTarihSaat.Text = oku["TARIH"].ToString() + " " + oku["SAAT"].ToString();
                lblBugunTarih.Text = oku["ISLEMSAATI"].ToString();
                lblKoltuklar.Text = oku["KOLTUKNO"].ToString();
                lblKoltuk2.Text = oku["KOLTUKNO"].ToString();

            }
            baglanti.Close();
        }
        void barkotNolustur()
        {
            Random rastgele = new Random();
            string karakterler = "1234567899878875645433565768790098675645346543210908747754";
            string kod = "";

            for (int i = 1; i < 11; i++)
            {
                kod += karakterler[rastgele.Next(karakterler.Length)];
            }
            lblBarkod1.Text = kod.ToString();
            lblBarkod2.Text = kod.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTarihSaat_Click(object sender, EventArgs e)
        {

        }
    }
}
