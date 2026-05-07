using QLCTCN.DAO;
using QLCTCN.DTO;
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
    public partial class Hoso : Form
    {
        public Hoso()
        {
            InitializeComponent();
        }
        Database db;
        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void Hoso_Load(object sender, EventArgs e)
        {
            db = new Database();
            LoadThongTinNguoiDung();

            // Mặc định khóa các ô lại, chỉ cho xem
            KhoaTextBox(true);
            btnluu.Text = "CHỈNH SỬA";
        }
        private void KhoaTextBox(bool isLock)
        {
            txthoten.ReadOnly = isLock;
            txtemail.ReadOnly = isLock;
            txtsdt.ReadOnly = isLock;

            // Đổi màu nền để phân biệt trạng thái khóa/mở
            Color backColor = isLock ? Color.WhiteSmoke : Color.White;
            txthoten.BackColor = backColor;
            txtemail.BackColor = backColor;
            txtsdt.BackColor = backColor;
        }
        private void LoadThongTinNguoiDung()
        {
            try
            {
                // Truy vấn lấy đầy đủ thông tin dựa trên UserID đang đăng nhập
                string sql = $"SELECT FullName, Email, Sdt FROM Users WHERE UserID = {USER.UserID}";
                DataTable dt = db.laydl(sql);

                if (dt != null && dt.Rows.Count > 0)
                {
                    // Điền dữ liệu vào các TextBox
                    txthoten.Text = dt.Rows[0]["FullName"].ToString();
                    txtemail.Text = dt.Rows[0]["Email"].ToString();
                    txtsdt.Text = dt.Rows[0]["Sdt"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải thông tin: " + ex.Message);
            }
        }
        bool dangChinhSua = false;
        private void btnluu_Click(object sender, EventArgs e)
        {
            if (!dangChinhSua)
            {
                // Cho phép sửa
                dangChinhSua = true;
                KhoaTextBox(false);
                btnluu.Text = "XÁC NHẬN LƯU";
                btnluu.BackColor = Color.Blue; // Đổi màu nút cho nổi bật
            }
            else
            {
                // Thực hiện Update vào SQL
                string sqlUpdate = $@"UPDATE Users 
                                     SET FullName = N'{txthoten.Text}', 
                                         Email = '{txtemail.Text}', 
                                         Sdt = '{txtsdt.Text}' 
                                     WHERE UserID = {USER.UserID}";

                // Dùng hàm laydl hoặc Execute tùy vào class Database của bạn
                db.laydl(sqlUpdate);

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo");

                // Lưu xong thì khóa lại
                dangChinhSua = false;
                KhoaTextBox(true);
                btnluu.Text = "CHỈNH SỬA";
                btnluu.BackColor = Color.Blue; // Trả về màu cũ
            }
        }
    }
}
