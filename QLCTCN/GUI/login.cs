using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLCTCN.DAO;
using QLCTCN.DTO;

namespace QLCTCN.GUI
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }
        Database db;
        DataTable dt;
        private void login_Load(object sender, EventArgs e)
        {

        }

        private void btndangky_Click(object sender, EventArgs e)
        {
            this.Hide();
            dangky dk=new dangky();
            dk.ShowDialog();
            this.Show();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            db = new Database();
            string user=txttendn.Text.Trim();
            string pass=txtmk.Text.Trim();
            if (string.IsNullOrEmpty(user) | string.IsNullOrEmpty(pass)) {
                MessageBox.Show("Vui lòng không để trống tài khoản/mật khẩu!", "Thông báo");
                return;
            }
            try
            {
                string sql = $"SELECT * FROM USERS WHERE Username ='{user}' AND PasswordHash  ='{pass}'";
                DataTable dt = db.laydl(sql);
                if(dt !=null && dt.Rows.Count > 0)
                {
                    USER.UserID = Convert.ToInt32(dt.Rows[0]["UserID"]);
                    USER.Username = dt.Rows[0]["Username"].ToString();
                    USER.FullName = dt.Rows[0]["Fullname"].ToString();
                    MessageBox.Show("Welcome " + USER.FullName + "đã quay trở lại!");

                    this.Hide();
                    frmMain main = new frmMain();
                    main.FormClosed += (s, args) =>
                    {
                        if (!this.IsDisposed)
                        {
                            USER.UserID = 0;
                            USER.Username = "";
                            USER.FullName = "";

                            txtmk.Clear();
                            txttendn.Clear();
                            this.Show();
                            txttendn.Focus();
                        }
                    };
                    main.Show();
                }
                else
                {
                    MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!","Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }
    }
}
