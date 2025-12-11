using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xinamatiX.com
{
    public partial class frmAnaform : Form
    {
        public frmAnaform()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        public string kisiAdiSoyadi = "";

        private void frmAnaform_Load(object sender, EventArgs e)
        {
            //MessageBox.Show(kisiAdiSoyadi);  
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
             FrmYonetmenKayit frm = new FrmYonetmenKayit();
             frm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FrmYonetmenListe frm = new FrmYonetmenListe();
            frm.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            frmOyuncuKayit frm = new frmOyuncuKayit();
            frm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmOyuncuListesi frm = new frmOyuncuListesi();
            frm.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            frmSalonKayit frm = new frmSalonKayit();
            frm.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            FrmFilmKayit frm = new FrmFilmKayit();
            frm.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            FrmFilmListe frm = new FrmFilmListe();
            frm.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            FrmBiletOlustur frm = new FrmBiletOlustur();
            frm.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            FrmBiletSorgula frm = new FrmBiletSorgula();
            frm.ShowDialog();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            FrmSalonAtama frm = new FrmSalonAtama();
            frm.ShowDialog();
        }
    }
}
