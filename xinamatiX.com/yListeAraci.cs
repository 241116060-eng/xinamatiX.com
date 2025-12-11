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
    public partial class yListeAraci : UserControl
    {
        public yListeAraci()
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
                SqlCommand komut = new SqlCommand("insert into Tbl_Secilen (KISI,TUR) VALUES (@kisi,@tur)", baglanti);
                komut.Parameters.AddWithValue("@kisi", lblAdi.Text);
                komut.Parameters.AddWithValue("@tur", "YÖNETMEN");
                komut.ExecuteNonQuery();
                baglanti.Close();
            }
            else
            {
                lblAdi.ForeColor = Color.DarkSlateBlue;
                pictureBox1.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (16).jpeg";

                baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from Tbl_Secilen WHERE KISI=@kisi AND TUR=@tur", baglanti);
                komut.Parameters.AddWithValue("@kisi", lblAdi.Text);
                komut.Parameters.AddWithValue("@tur", "YÖNTMEN");
                komut.ExecuteNonQuery();
                baglanti.Close();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void lblAdi_MouseMove(object sender, MouseEventArgs e)
        {
            lblAdi.Font = new Font(lblAdi.Font.Name, 12, FontStyle.Underline);
        }

        private void lblAdi_MouseLeave(object sender, EventArgs e)
        {
            lblAdi.Font = new Font(lblAdi.Font.Name, 12, FontStyle.Regular);
        }

        private void yListeAraci_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from Tbl_Secilen Where KISI=@kisi AND TUR=@tur",baglanti);
            komut.Parameters.AddWithValue("@kisi", lblAdi.Text);
            komut.Parameters.AddWithValue("@tur","YÖNETMEN");
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read())
            {

                lblAdi.ForeColor = Color.FromArgb(249, 164, 26);
                pictureBox1.ImageLocation = "C:\\Users\\smyyd\\Downloads\\indir (16).jpeg";
            }
            else
            {
                lblAdi.ForeColor = Color.FromArgb(17, 28,43);
                pictureBox1.ImageLocation = "C:\\Users\\smyyd\\Downloads\\images.png";
            }
            baglanti.Close();
        }
    }
}
