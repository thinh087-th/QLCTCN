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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            OpenChildForm(new Home());
        }
        public void OpenChildForm(Form childForm)
        {
            childForm.Dock = DockStyle.Fill;
            pnmain.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None; 
            childForm.Dock = DockStyle.Fill;

            pnmain.Controls.Add(childForm);
            pnmain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void btnhome_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Home());
        }

        private void btngiaodich_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Giaodich());
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btndanhmuc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Danhmuc());
        }

        private void btnngansach_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Ngansach());
        }

        private void btnthongke_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Thongke());
        }

        private void btnhoso_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Hoso());
        }
        bool isLoggingOut = false;
        private void btndangxuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                isLoggingOut = true;
                this.Close();
            }
        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!isLoggingOut)
            {
                Environment.Exit(0);
            }
        }
    }
}
