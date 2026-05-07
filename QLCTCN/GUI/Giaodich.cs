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
    public partial class Giaodich : Form
    {
        public Giaodich()
        {
            InitializeComponent();
        }
        Database db;
        private void Giaodich_Load(object sender, EventArgs e)
        {
            db = new Database();
            rachi.Checked = true;
            LoadHangMuc();
            LoadLichSu();
            cbloc.Items.Add("Tất cả");
            cbloc.Items.Add("Thu nhập");
            cbloc.Items.Add("Chi tiêu");
            cbloc.SelectedIndex = 0;
        }
        private void LoadHangMuc()
        {
            string loai = rathu.Checked ? "Thu" : "Chi";
            string sql = $"SELECT MaDM, TenDM FROM Danhmuc WHERE LoaiDM = N'{loai}' AND UserID = {USER.UserID}";

            DataTable dt = db.laydl(sql);
            cbhangmuc.DataSource = dt;
            cbhangmuc.DisplayMember = "TenDM";
            cbhangmuc.ValueMember = "MaDM";
        }

        private void rathu_CheckedChanged(object sender, EventArgs e)
        {
            LoadHangMuc();
        }

        private void rachi_CheckedChanged(object sender, EventArgs e)
        {
            LoadHangMuc();
        }
        private void LoadLichSu(string dieukien="")
        {
            string sql = $@"SELECT g.MaGD, g.NgayGD, d.TenDM, g.Sotien, g.Note 
                    FROM Giaodich g 
                    JOIN Danhmuc d ON g.MaDM = d.MaDM 
                    WHERE g.UserID = {USER.UserID} {dieukien} 
                    ORDER BY g.NgayGD DESC";

            DataTable dt = db.laydl(sql);
            if (dt != null)
            {
                dtggiaodich.DataSource = dt;
                dtggiaodich.Columns["MaGD"].Visible = false;
                dtggiaodich.Columns["NgayGD"].HeaderText = "Ngày";
                dtggiaodich.Columns["TenDM"].HeaderText = "Hạng mục";
                dtggiaodich.Columns["Sotien"].HeaderText = "Số tiền";
                dtggiaodich.Columns["Note"].HeaderText = "Ghi chú";

                dtggiaodich.Columns["Sotien"].DefaultCellStyle.Format = "N0";
                dtggiaodich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void btnluu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtsotien.Text))
            {
                MessageBox.Show("Vui lòng nhập số tiền!");
                return;
            }

            try
            {
                decimal soTien = decimal.Parse(txtsotien.Text);
                string loaiGD = rathu.Checked ? "Thu" : "Chi";
                string ngayGD = datengay.Value.ToString("yyyy-MM-dd HH:mm:ss");
                string ghiChu = txtghichu.Text;
                int maDM = (int)cbhangmuc.SelectedValue;

                string sql = $@"INSERT INTO Giaodich (Sotien, LoaiGD, NgayGD, Note, MaDM, UserID) 
                                VALUES ({soTien}, N'{loaiGD}', '{ngayGD}', N'{ghiChu}', {maDM}, {USER.UserID})";

                db.laydl(sql);
                MessageBox.Show("Đã thêm giao dịch thành công!");

                LoadLichSu();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void LamMoiForm()
        {
            txtsotien.Clear();
            txtghichu.Clear();
            datengay.Value = DateTime.Now;
            txtsotien.Focus();
        }

        private void dtggiaodich_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtggiaodich.Rows[e.RowIndex];

                datengay.Value = Convert.ToDateTime(row.Cells["NgayGD"].Value);
                cbhangmuc.Text = row.Cells["TenDM"].Value.ToString();
                txtsotien.Text = row.Cells["Sotien"].Value.ToString();
                txtghichu.Text = row.Cells["Note"].Value.ToString();

                this.Tag = row.Cells["MaGD"].Value;
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            if (this.Tag == null)
            {
                MessageBox.Show("Vui lòng chọn giao dịch cần sửa trong bảng!");
                return;
            }

            try
            {
                int maGD = Convert.ToInt32(this.Tag);
                decimal soTien = decimal.Parse(txtsotien.Text);
                string ngayGD = datengay.Value.ToString("yyyy-MM-dd HH:mm:ss");
                int maDM = (int)cbhangmuc.SelectedValue;
                string ghiChu = txtghichu.Text;

                string sql = $@"UPDATE Giaodich 
                        SET Sotien = {soTien}, NgayGD = '{ngayGD}', 
                            MaDM = {maDM}, Note = N'{ghiChu}' 
                        WHERE MaGD = {maGD}";

                db.laydl(sql);
                MessageBox.Show("Cập nhật giao dịch thành công!");
                LoadLichSu();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (this.Tag == null)
            {
                MessageBox.Show("Chọn giao dịch muốn xóa cái đã!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa giao dịch này không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string sql = $"DELETE FROM Giaodich WHERE MaGD = {this.Tag}";
                    db.laydl(sql);

                    MessageBox.Show("Đã xóa xong!");
                    LoadLichSu();
                    LamMoiForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }

        private void cbloc_SelectedIndexChanged(object sender, EventArgs e)
        {
            string luaChon = cbloc.SelectedItem.ToString();
            string query = "";

            if (luaChon == "Thu nhập")
            {
                query = " AND g.LoaiGD = N'Thu'";
            }
            else if (luaChon == "Chi tiêu")
            {
                query = " AND g.LoaiGD = N'Chi'";
            }
            else
            {
                query = "";
            }
            LoadLichSu(query);
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            this.Tag = null;
        }
    }
}
