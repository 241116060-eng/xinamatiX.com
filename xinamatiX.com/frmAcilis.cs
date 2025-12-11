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
    public partial class FrmAcilis : Form
    {
        public FrmAcilis()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=xinamatiXVT;Integrated Security=True");

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand sorgula = new SqlCommand("select * from tbl_Kullanicilar WHERE KADI=@p1 AND KSİFRE=@p2", baglanti);
            sorgula.Parameters.AddWithValue("@p1", txtKullaniciAdi.Text);
            sorgula.Parameters.AddWithValue("@p2", txtSifre.Text);
            SqlDataReader oku = sorgula.ExecuteReader();
            if (oku.Read())
            {
                //MessageBox.Show("GİRİŞ BAŞARILI!");
                frmAnaform frm = new frmAnaform();
                frm.kisiAdiSoyadi = oku["ADSOYADİ"].ToString();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("KULLANICI ADI YA DA ŞİFRE HATALI!!");
            }
            baglanti.Close();

            txtKullaniciAdi.Text = "";
            txtSifre.Text = "";
            txtKullaniciAdi.Focus();
        }

        private void FrmAcilis_Load(object sender, EventArgs e)
        {

        }
    }
}
