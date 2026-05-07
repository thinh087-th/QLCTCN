using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QLCTCN.DAO;
using QLCTCN.DTO;
using Excel= Microsoft.Office.Interop.Excel;

namespace QLCTCN.GUI
{
    public partial class Thongke : Form
    {
        Database db;
        public Thongke()
        {
            InitializeComponent();
        }

        private void Thongke_Load(object sender, EventArgs e)
        {
            db = new Database();

            // Thiết lập mặc định: Xem thống kê của tháng hiện tại
            dateBD.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dateKT.Value = DateTime.Now;

            LoadFullThongKe();
        }
        private void LoadFullThongKe()
        {
            HienThiTomTatDuLieu();
            VeBieuDoTron();
            VeBieuDoCot();
        }
        private void HienThiTomTatDuLieu()
        {
            string tuNgay = dateBD.Value.ToString("yyyy-MM-dd");
            string denNgay = dateKT.Value.ToString("yyyy-MM-dd");

            // Query lấy tổng thu
            string sqlThu = $@"SELECT SUM(Sotien) FROM Giaodich 
                               WHERE LoaiGD = N'Thu' AND NgayGD BETWEEN '{tuNgay}' AND '{denNgay}' 
                               AND UserID = {USER.UserID}";
            DataTable dtThu = db.laydl(sqlThu);
            decimal tongThu = 0;
            if (dtThu.Rows.Count > 0 && dtThu.Rows[0][0] != DBNull.Value)
                tongThu = Convert.ToDecimal(dtThu.Rows[0][0]);

            // Query lấy tổng chi
            string sqlChi = $@"SELECT SUM(Sotien) FROM Giaodich 
                               WHERE LoaiGD = N'Chi' AND NgayGD BETWEEN '{tuNgay}' AND '{denNgay}' 
                               AND UserID = {USER.UserID}";
            DataTable dtChi = db.laydl(sqlChi);
            decimal tongChi = 0;
            if (dtChi.Rows.Count > 0 && dtChi.Rows[0][0] != DBNull.Value)
                tongChi = Convert.ToDecimal(dtChi.Rows[0][0]);

            decimal soDu = tongThu - tongChi;

            // Hiển thị lên giao diện
            lblthu.Text = tongThu.ToString("N0") + " VNĐ";
            lblchi.Text = tongChi.ToString("N0") + " VNĐ";
            lbldu.Text = soDu.ToString("N0") + " VNĐ";

            // Đổi màu số dư (Lãi thì xanh, lỗ thì đỏ)
            if (soDu >= 0) lbldu.ForeColor = Color.Blue;
            else lbldu.ForeColor = Color.Red;
        }
        private void VeBieuDoTron()
        {
            string tuNgay = dateBD.Value.ToString("yyyy-MM-dd");
            string denNgay = dateKT.Value.ToString("yyyy-MM-dd");

            string sql = $@"SELECT d.TenDM, SUM(g.Sotien) as TongTien 
                            FROM Giaodich g 
                            JOIN Danhmuc d ON g.MaDM = d.MaDM 
                            WHERE g.LoaiGD = N'Chi' AND g.NgayGD BETWEEN '{tuNgay}' AND '{denNgay}' 
                            AND g.UserID = {USER.UserID}
                            GROUP BY d.TenDM";

            DataTable dt = db.laydl(sql);

            chart1.Series.Clear();
            Series s = new Series("ChiTieu");
            s.ChartType = SeriesChartType.Pie;

            foreach (DataRow row in dt.Rows)
            {
                s.Points.AddXY(row["TenDM"].ToString(), row["TongTien"]);
            }

            chart1.Series.Add(s);
            // Hiện phần trăm và tên trên miếng bánh
            chart1.Series["ChiTieu"]["PieLabelStyle"] = "Outside";
            chart1.Series["ChiTieu"].Label = "#VALX: #PERCENT";
        }
        private void VeBieuDoCot()
        {
            string tuNgay = dateBD.Value.ToString("yyyy-MM-dd");
            string denNgay = dateKT.Value.ToString("yyyy-MM-dd");

            string sql = $@"SELECT NgayGD, SUM(Sotien) as TongTien 
                            FROM Giaodich 
                            WHERE LoaiGD = N'Chi' AND NgayGD BETWEEN '{tuNgay}' AND '{denNgay}' 
                            AND UserID = {USER.UserID}
                            GROUP BY NgayGD ORDER BY NgayGD ASC";

            DataTable dt = db.laydl(sql);

            chart2.Series.Clear();
            Series s = new Series("ChiTheoNgay");
            s.ChartType = SeriesChartType.Column;

            foreach (DataRow row in dt.Rows)
            {
                DateTime ngay = Convert.ToDateTime(row["NgayGD"]);
                s.Points.AddXY(ngay.ToString("dd/MM"), row["TongTien"]);
            }

            chart2.Series.Add(s);
            chart2.Series["ChiTheoNgay"].Label = "#VALY{N0}"; // Hiện số tiền trên đầu cột
        }

        private void btnxemtk_Click(object sender, EventArgs e)
        {
            LoadFullThongKe();
        }

        private void btnxuatbc_Click(object sender, EventArgs e)
        {
            string tuNgay = dateBD.Value.ToString("yyyy-MM-dd");
            string denNgay = dateKT.Value.ToString("yyyy-MM-dd");

            string sql = $@"SELECT g.NgayGD, d.TenDM, g.Sotien, g.LoaiGD, g.Note
                    FROM Giaodich g JOIN Danhmuc d ON g.MaDM = d.MaDM
                    WHERE g.NgayGD BETWEEN '{tuNgay}' AND '{denNgay}' 
                    AND g.UserID = {USER.UserID}";

            DataTable dt = db.laydl(sql);

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!");
                return;
            }

            // Khởi tạo ứng dụng Excel
            Excel.Application excelApp = new Excel.Application();
            Excel.Workbook workbook = excelApp.Workbooks.Add();
            Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];
            worksheet.Name = "ThongKeChiTieu";

            // 1. Tạo tiêu đề cột
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                worksheet.Cells[1, i + 1] = dt.Columns[i].ColumnName;
                worksheet.Cells[1, i + 1].Font.Bold = true;
            }

            // 2. Đổ dữ liệu từ DataTable vào các ô
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    worksheet.Cells[i + 2, j + 1] = dt.Rows[i][j].ToString();
                }
            }

            // 3. Tự động giãn cột cho đẹp
            worksheet.Columns.AutoFit();

            // Hiện ứng dụng Excel lên để người dùng xem/lưu
            excelApp.Visible = true;

            // Giải phóng bộ nhớ (Tránh treo tiến trình Excel chạy ngầm)
            System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
        }
    }
}
