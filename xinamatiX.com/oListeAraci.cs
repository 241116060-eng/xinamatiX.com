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
    public partial class oListeAraci : UserControl
    {
        public oListeAraci()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=xinamatiXVT;Integrated Security=True");
        private void lblAdi_Click(object sender, EventArgs e)
        {

            if (lblAdi.ForeColor == Color.DarkSlateBlue)
            {
                lblAdi.ForeColor = Color.MediumVioletRed;
                pictureBox1.ImageLocation = "C:\\Users\\smyyd\\Downloads\\images.png";
                baglanti.Open();
                SqlCommand komut = new SqlCommand("insert into Tbl_Secilen (KISI, TUR) VALUES (@kisi,@tur)", baglanti);
                komut.Parameters.AddWithValue("@kisi", lblAdi.Text);
                komut.Parameters.AddWithValue("@tur", "OYUNCU");
                komut.ExecuteNonQuery();
                baglanti.Close();

            }
            else
            {
                lblAdi.ForeColor = Color.DarkSlateBlue;
                pictureBox1.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (16).jpeg";
                baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from Tbl_Secilen  where KISI=@kisi AND TUR=@tur", baglanti);
                komut.Parameters.AddWithValue("@kisi", lblAdi.Text);
                komut.Parameters.AddWithValue("@tur", "OYUNCU");
                komut.ExecuteNonQuery();
                baglanti.Close();
            }
        }

        private void lblAdi_MouseMove(object sender, MouseEventArgs e)
        {
            lblAdi.Font = new Font(lblAdi.Font.Name, 12, FontStyle.Underline);
        }

        private void lblAdi_MouseLeave(object sender, EventArgs e)
        {
            lblAdi.Font = new Font(lblAdi.Font.Name, 12, FontStyle.Regular);
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
        }

        private void oListeAraci_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from Tbl_Secilen Where KISI=@kisi AND TUR=@tur", baglanti);
            komut.Parameters.AddWithValue("@kisi", lblAdi.Text);
            komut.Parameters.AddWithValue("@tur", "OYUNCU");
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read())
            {

                lblAdi.ForeColor = Color.FromArgb(249, 164, 26);
                pictureBox1.ImageLocation = "C:\\Users\\smyyd\\Downloads\\images.png";
            }
            else
            {
                lblAdi.ForeColor = Color.FromArgb(17, 28, 43);
                pictureBox1.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (16).jpeg";
            }
            baglanti.Close();
        }
    }
}
