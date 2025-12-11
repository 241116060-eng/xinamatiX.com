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
    public partial class salonListesi : UserControl
    {
        public salonListesi()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void gel(object sender, MouseEventArgs e)
        {

            lblSalonAdi.ForeColor = Color.White;
            this.BackColor = Color.MediumPurple;
        }

        private void ayril(object sender, EventArgs e)
        {

            lblSalonAdi.ForeColor = Color.DarkSlateBlue;
            this.BackColor = Color.AliceBlue;
        }
    }
}
