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
using System.Xml.Schema;

namespace xinamatiX.com
{
    public partial class frmSalonKayit : Form
    {
        public frmSalonKayit()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=xinamatiXVT;Integrated Security=True");
        
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnResimYukle_Click(object sender, EventArgs e)
        {
            if (txtSalonAdi.Text!= "" && cbKoltukSayisi.Text!="")
            {
                baglanti.Open();
                SqlCommand kayet = new SqlCommand("insert into tbl_Salonlar (SALONADI,KOLTUKSAYISI) Values (@p1,@p2)", baglanti);
                kayet.Parameters.AddWithValue("@p1", txtSalonAdi.Text.ToUpper());
                kayet.Parameters.AddWithValue("@p2", cbKoltukSayisi.Text);
                kayet.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("SALON KAYDETME İŞLEMİ BAŞARILI BİR ŞEKİLDE GERÇEKLEŞTİRİLDİ!");
                txtSalonAdi.Text = "";
                cbKoltukSayisi.Text = "";
                txtSalonAdi.Focus();
                listeGetir();
            }
            else
            {
                MessageBox.Show("LÜTFEN BİR DEĞER GİRİNİZ!!");
            }
        }

        private void frmSalonKayit_Load(object sender, EventArgs e)
        {
            kOlustur();
            listeGetir();
        }
        void kOlustur()
        {
            for (int i = 1; i <= 200; i++)
            {
                cbKoltukSayisi.Items.Add(i);
            }
        }
        void listeGetir()
        {
            panelSalon.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from tbl_Salonlar ORDER BY SALONADI ASC", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                salonListesi arac = new salonListesi();
                arac.lblSalonAdi.Text = oku["SALONADI"].ToString();
                arac.lblKoltukSayisi.Text = oku["KOLTUKSAYISI"].ToString();
                panelSalon.Controls.Add(arac);
            }
            baglanti.Close();
        }

        private void panelSalon_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
