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
    public partial class Ngansach : Form
    {
        public Ngansach()
        {
            InitializeComponent();
        }
        Database db;
        private void Ngansach_Load(object sender, EventArgs e)
        {
            db = new Database();
            LoadHangMuc();
            HienThiTinhHinhNganSach();
        }
        private void LoadHangMuc()
        {
            string sql = $"SELECT MaDM, TenDM FROM Danhmuc WHERE LoaiDM = N'Chi' AND UserID = {USER.UserID}";
            DataTable dt = db.laydl(sql);
            cbhangmuc.DataSource = dt;
            cbhangmuc.DisplayMember = "TenDM";
            cbhangmuc.ValueMember = "MaDM";
        }
        private void HienThiTinhHinhNganSach()
        {
            DateTime dauThang = new DateTime(datethang.Value.Year, datethang.Value.Month, 1);
            string sql = $@"
                SELECT TOP 3
                    d.TenDM, ns.Hanmuc,
                    ISNULL((SELECT SUM(Sotien) FROM Giaodich g 
                            WHERE g.MaDM = ns.MaDM 
                            AND g.NgayGD >= ns.StartDate 
                            AND g.NgayGD <= ns.EndDate), 0) as DaTieu
                FROM Ngansach ns
                JOIN Danhmuc d ON ns.MaDM = d.MaDM
                WHERE ns.UserID = {USER.UserID} 
                AND ns.StartDate = '{dauThang:yyyy-MM-dd}'";

            DataTable dt = db.laydl(sql);
            LamMoiCacKhoi(); // Dọn dẹp label trước khi hiển thị

            if (dt != null && dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string tenDM = dt.Rows[i]["TenDM"].ToString();
                    decimal hanMuc = Convert.ToDecimal(dt.Rows[i]["Hanmuc"]);
                    decimal daTieu = Convert.ToDecimal(dt.Rows[i]["DaTieu"]);
                    decimal conLai = hanMuc - daTieu;

                    int phanTram = (int)((daTieu / hanMuc) * 100);
                    if (phanTram > 100) phanTram = 100;

                    // Gọi hàm đổ dữ liệu vào từng khối theo index i
                    FillDataToBlock(i, tenDM, hanMuc, daTieu, conLai, phanTram);
                }
            }
        }
        private void FillDataToBlock(int index, string ten, decimal hanmuc, decimal datieu, decimal conlai, int phantram)
        {
            if (index == 0) // Khối 1
            {
                lblhangmuc1.Text = ten;
                lblhanmuc1.Text = hanmuc.ToString("N0") + "đ";
                lbltieu1.Text = datieu.ToString("N0") + "đ";
                lblconlai1.Text = (conlai < 0 ? "Vượt: " : "Còn lại: ") + Math.Abs(conlai).ToString("N0") + "đ";
                progressBar1.Value = phantram;
                SetProgressColor(progressBar1, phantram);
                lblconlai1.ForeColor = conlai < 0 ? Color.Red : Color.DarkGreen;
            }
            else if (index == 1) // Khối 2
            {
                lblhangmuc2.Text = ten;
                lblhanmuc2.Text = hanmuc.ToString("N0") + "đ";
                lbltieu2.Text = datieu.ToString("N0") + "đ";
                lblconlai2.Text = (conlai < 0 ? "Vượt: " : "Còn lại: ") + Math.Abs(conlai).ToString("N0") + "đ";
                progressBar2.Value = phantram;
                SetProgressColor(progressBar2, phantram);
                lblconlai2.ForeColor = conlai < 0 ? Color.Red : Color.DarkGreen;
            }
            else if (index == 2) // Khối 3
            {
                lblhangmuc3.Text = ten;
                lblhanmuc3.Text = hanmuc.ToString("N0") + "đ";
                lbltieu3.Text = datieu.ToString("N0") + "đ";
                lblconlai3.Text = (conlai < 0 ? "Vượt: " : "Còn lại: ") + Math.Abs(conlai).ToString("N0") + "đ";
                progressBar3.Value = phantram;
                SetProgressColor(progressBar3, phantram);
                lblconlai3.ForeColor = conlai < 0 ? Color.Red : Color.DarkGreen;
            }
        }
        private void SetProgressColor(ProgressBar pb, int phantram)
        {
            if (phantram >= 100)
            {
                pb.ForeColor = Color.Red;
            }
            else if (phantram >=80)
            {
                pb.ForeColor = Color.Gold;
            }
            else
            {
                pb.ForeColor = Color.Green;
            }
        }
        private void LamMoiCacKhoi()
        {
            // Khối 1
            lblhangmuc1.Text = "Trống"; lblhanmuc1.Text = "0đ"; lbltieu1.Text = "0đ"; lblconlai1.Text = "0đ"; progressBar1.Value = 0;
            // Khối 2
            lblhangmuc2.Text = "Trống"; lblhanmuc2.Text = "0đ"; lbltieu2.Text = "0đ"; lblconlai2.Text = "0đ"; progressBar2.Value = 0;
            // Khối 3
            lblhangmuc3.Text = "Trống"; lblhanmuc3.Text = "0đ"; lbltieu3.Text = "0đ"; lblconlai3.Text = "0đ"; progressBar3.Value = 0;
        }

        private void btndatns_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txttiengh.Text)) return;

            int maDM = (int)cbhangmuc.SelectedValue;
            decimal hanMuc = decimal.Parse(txttiengh.Text);
            DateTime startDate = new DateTime(datethang.Value.Year, datethang.Value.Month, 1);
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);

            string sqlCheck = $"SELECT MaNS FROM Ngansach WHERE MaDM={maDM} AND StartDate='{startDate:yyyy-MM-dd}' AND UserID={USER.UserID}";
            DataTable dt = db.laydl(sqlCheck);

            string sql = dt.Rows.Count > 0
                ? $"UPDATE Ngansach SET Hanmuc={hanMuc} WHERE MaNS={dt.Rows[0]["MaNS"]}"
                : $"INSERT INTO Ngansach (Hanmuc, StartDate, EndDate, MaDM, UserID) VALUES ({hanMuc}, '{startDate:yyyy-MM-dd}', '{endDate:yyyy-MM-dd}', {maDM}, {USER.UserID})";

            db.laydl(sql);
            MessageBox.Show("Thành công!");
            HienThiTinhHinhNganSach();
        }

        private void btnhuy_Click(object sender, EventArgs e)
        {
            txttiengh.Clear(); // Xóa trống ô tiền
            datethang.Value = DateTime.Now; // Đưa ngày về hiện tại
            if (cbhangmuc.Items.Count > 0)
                cbhangmuc.SelectedIndex = 0;
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txttiengh.Text))
            {
                MessageBox.Show("Vui lòng nhập số tiền hạn mức mới!");
                return;
            }

            int maDM = (int)cbhangmuc.SelectedValue;
            decimal hanMucMoi = decimal.Parse(txttiengh.Text);
            DateTime dauThang = new DateTime(datethang.Value.Year, datethang.Value.Month, 1);

            // Lệnh UPDATE dựa trên mã danh mục và tháng
            string sql = $@"UPDATE Ngansach 
                    SET Hanmuc = {hanMucMoi} 
                    WHERE MaDM = {maDM} 
                    AND StartDate = '{dauThang:yyyy-MM-dd}' 
                    AND UserID = {USER.UserID}";

            // Kiểm tra xem thực tế có dòng nào để sửa không
            // (Vì nếu tháng đó chưa 'Đặt ngân sách' thì không thể 'Sửa')
            db.laydl(sql);

            MessageBox.Show("Đã cập nhật hạn mức mới!");
            HienThiTinhHinhNganSach();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (cbhangmuc.SelectedValue == null) return;

            // Hỏi lại cho chắc trước khi xóa
            DialogResult dr = MessageBox.Show("Bạn có muốn xóa ngân sách của hạng mục này trong tháng đã chọn không?",
                                              "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                int maDM = (int)cbhangmuc.SelectedValue;
                // Lấy ngày đầu tháng để làm điều kiện xóa cho đúng
                DateTime dauThang = new DateTime(datethang.Value.Year, datethang.Value.Month, 1);

                string sql = $@"DELETE FROM Ngansach 
                        WHERE MaDM = {maDM} 
                        AND StartDate = '{dauThang:yyyy-MM-dd}' 
                        AND UserID = {USER.UserID}";

                db.laydl(sql); // Chạy lệnh xóa
                MessageBox.Show("Đã xóa ngân sách thành công!");

                HienThiTinhHinhNganSach(); // Load lại mấy cái thanh ProgressBar bên phải
            }
        }

        private void datethang_ValueChanged(object sender, EventArgs e)
        {
            HienThiTinhHinhNganSach();
        }
    }
}
