using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLCTCN.GUI
{
    public partial class dangky : Form
    {
        public dangky()
        {
            InitializeComponent();
        }

        private void linklogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();

        }

        private void btndangky_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đăng ký thành công");
            this.Close();
        }
    }
}
