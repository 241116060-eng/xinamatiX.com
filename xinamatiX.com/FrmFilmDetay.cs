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
    public partial class FrmFilmDetay : Form
    {
        public FrmFilmDetay()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=xinamatiXVT;Integrated Security=True");

        public string İdNo = "";

        private void FrmFilmDetay_Load(object sender, EventArgs e)
        {
            string sorgu = "select * from Tbl_Filmler WHERE ID=@p1";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@p1", İdNo);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read())
            {
                pBResim.ImageLocation = oku["AFIS"].ToString();
                lblFilmAdi.Text = oku["ADI"].ToString();
                lblBicim.Text = oku["BICIMI"].ToString();
                lblOzellik.Text = oku["OZELLIKLERI"].ToString(); 
                lblTur.Text = oku["TURU"].ToString();
                lblOyuncu.Text = oku["OYUNCU"].ToString(); 
                lblYonetmen.Text = oku["YONETMEN"].ToString();
                lblVizyonTarihi.Text = oku["TARIH"].ToString();
                lblDurum.Text = oku["DURUM"].ToString();
                lblDrtay.Text = oku["DETAY"].ToString();
                lblPuan.Text = oku["PUAN"].ToString();
            }
            baglanti.Close();
            if (lblDurum.Text == "0")
            {
                lblDurum.Text = "FİLM VİZYONDA!";
            }
            else
            {
                lblDurum.Text = "FİLM VİZYONA GİRMEDİ!!";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
