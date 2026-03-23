using System;
using System.Data;
using System.Windows.Forms;

namespace GUI
{
    public partial class FormTrangChu : Form
    {
        public FormTrangChu()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        // --------------------------------------------------------
        //  DỮ LIỆU MẶC ĐỊNH — KHÔNG DÙNG SQL
        // --------------------------------------------------------
        private void LoadDashboardData()
        {
            // Card thống kê
            lbXe.Text = "152";
            lbKhach.Text = "89";
            lbNV.Text = "12";
            lbDoanhThu.Text = "25,300,000 đ";

            LoadChart_Mock();
            LoadXeBanChay_Mock();
        }

        // --------------------------------------------------------
        //  CHART DOANH THU MẶC ĐỊNH
        // --------------------------------------------------------
        private void LoadChart_Mock()
        {
            chartDoanhThu.Series["DoanhThu"].Points.Clear();

            // 12 tháng giả lập
            var months = new[] { "T1", "T2", "T3", "T4", "T5", "T6", "T7", "T8", "T9", "T10", "T11", "T12" };
            var values = new[] { 12, 18, 20, 30, 28, 40, 55, 50, 44, 38, 30, 25 };

            for (int i = 0; i < months.Length; i++)
            {
                chartDoanhThu.Series["DoanhThu"].Points.AddXY(months[i], values[i] * 1_000_000);
            }
        }

        // --------------------------------------------------------
        //  DỮ LIỆU XE BÁN CHẠY MẶC ĐỊNH
        // --------------------------------------------------------
        private void LoadXeBanChay_Mock()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Tên xe");
            dt.Columns.Add("Số lượng bán");
            dt.Columns.Add("Doanh thu");

            dt.Rows.Add("Honda Wave Alpha", 32, "450,000,000 đ");
            dt.Rows.Add("Yamaha Exciter 155", 21, "740,000,000 đ");
            dt.Rows.Add("Honda SH 150i", 18, "1,050,000,000 đ");
            dt.Rows.Add("Vision 2024", 15, "330,000,000 đ");
            dt.Rows.Add("Suzuki Raider 150", 13, "420,000,000 đ");

            dgvXeBanChay.DataSource = dt;
        }
    }
}
