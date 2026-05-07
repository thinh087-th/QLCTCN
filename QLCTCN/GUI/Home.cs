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
using QLCTCN.DAO;
using System.Windows.Forms.DataVisualization.Charting;

namespace QLCTCN.GUI
{
    public partial class Home : Form
    {
        Database db;
        public Home()
        {
            InitializeComponent();
        }

        private void Home_Load(object sender, EventArgs e)
        {
            db = new Database();

            try
            {
                string sqlChi = "SELECT SUM(Sotien) FROM Giaodich WHERE LoaiGD = N'Chi' AND UserID = " + USER.UserID;
                DataTable dtChi = db.laydl(sqlChi);

                string sqlThu = "SELECT SUM(Sotien) FROM Giaodich WHERE LoaiGD = N'Thu' AND UserID = " + USER.UserID;
                DataTable dtThu = db.laydl(sqlThu);

                decimal tongChi = (dtChi.Rows.Count > 0 && dtChi.Rows[0][0] != DBNull.Value) ? Convert.ToDecimal(dtChi.Rows[0][0]) : 0;
                decimal tongThu = (dtThu.Rows.Count > 0 && dtThu.Rows[0][0] != DBNull.Value) ? Convert.ToDecimal(dtThu.Rows[0][0]) : 0;

                lbchi.Text = tongChi.ToString("N0") + " VNĐ";
                lbthu.Text = tongThu.ToString("N0") + " VNĐ";
                lbdu.Text = (tongThu - tongChi).ToString("N0") + " VNĐ";

                string sqlGrid = "SELECT TOP 5 NgayGD, Note, Sotien FROM Giaodich WHERE UserID = " + USER.UserID + " ORDER BY NgayGD DESC";
                DataTable dtGrid = db.laydl(sqlGrid);

                if (dtGrid != null)
                {
                    dtggiaodichgan.DataSource = dtGrid;
                    dtggiaodichgan.Columns[0].HeaderText = "Ngày giao dịch";
                    dtggiaodichgan.Columns[1].HeaderText = "Nội dung/Ghi chú";
                    dtggiaodichgan.Columns[2].HeaderText = "Số tiền (VNĐ)";
                    dtggiaodichgan.Columns[2].DefaultCellStyle.Format = "N0";
                }
                VeBieuĐo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống khi tải dữ liệu: " + ex.Message, "Thông báo");
            }
        }

        private void dtggiaodichgan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }
        private void VeBieuĐo()
        {
            try
            {
                string sqlChart = @"SELECT d.TenDM, SUM(g.Sotien) as TongTien 
                                    FROM Giaodich g 
                                    JOIN Danhmuc d ON g.MaDM = d.MaDM 
                                    WHERE g.LoaiGD = N'Chi' AND g.UserID = " + USER.UserID +
                                    " GROUP BY d.TenDM";

                DataTable dtChart = db.laydl(sqlChart);

                if (dtChart != null && dtChart.Rows.Count > 0)
                {
                    chart1.Series.Clear();

                    Series series = new Series("ChiTieu");
                    series.ChartType = SeriesChartType.Pie;
                    chart1.Series.Add(series);

                    chart1.DataSource = dtChart;
                    series.XValueMember = "TenDM";
                    series.YValueMembers = "TongTien";

                    series.Label = "#PERCENT";
                    series.LegendText = "#VALX";

                    chart1.DataBind();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi vẽ biểu đồ: " + ex.Message);
            }
        }
        private void chart1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
