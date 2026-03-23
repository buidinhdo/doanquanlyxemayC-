using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace GUI
{
    partial class FormTrangChu
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelMain;
        private Panel panelStats;

        private Panel cardXe;
        private Panel cardKhach;
        private Panel cardNV;
        private Panel cardDoanhThu;

        private Label lbXe;
        private Label lbKhach;
        private Label lbNV;
        private Label lbDoanhThu;

        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThu;
        private DataGridView dgvXeBanChay;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            panelMain = new Panel();
            panelStats = new FlowLayoutPanel();

            cardXe = CreateStatCard("TỔNG XE", out lbXe, Color.FromArgb(79, 172, 254), Color.FromArgb(0, 242, 254));
            cardKhach = CreateStatCard("KHÁCH HÀNG", out lbKhach, Color.FromArgb(250, 112, 154), Color.FromArgb(254, 225, 64));
            cardNV = CreateStatCard("NHÂN VIÊN", out lbNV, Color.FromArgb(67, 233, 123), Color.FromArgb(56, 249, 215));
            cardDoanhThu = CreateStatCard("DOANH THU", out lbDoanhThu, Color.FromArgb(255, 154, 158), Color.FromArgb(250, 208, 196));

            chartDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dgvXeBanChay = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)(chartDoanhThu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dgvXeBanChay)).BeginInit();
            SuspendLayout();

            // ================= PANEL MAIN =================
            panelMain.Dock = DockStyle.Fill;
            panelMain.BackColor = Color.FromArgb(245, 247, 250);
            panelMain.Padding = new Padding(20);

            // ================= PANEL STATS =================
            panelStats.Dock = DockStyle.Top;
            panelStats.Height = 160;
            panelStats.AutoScroll = false;
            //panelStats.WrapContents = false;
            panelStats.Padding = new Padding(0, 0, 0, 10);

            panelStats.Controls.AddRange(new Control[]
            {
        cardXe, cardKhach, cardNV, cardDoanhThu
            });

            // ================= CHART =================
            chartDoanhThu.Height = 320;
            chartDoanhThu.Dock = DockStyle.Top;
            chartDoanhThu.Margin = new Padding(0, 10, 0, 10);
            chartDoanhThu.BackColor = Color.White;

            var area = new System.Windows.Forms.DataVisualization.Charting.ChartArea("Main");
            area.BackColor = Color.White;
            area.AxisX.MajorGrid.LineColor = Color.Gainsboro;
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 9);
            chartDoanhThu.ChartAreas.Add(area);

            var series = new System.Windows.Forms.DataVisualization.Charting.Series("DoanhThu");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series.BorderWidth = 4;
            series.Color = Color.FromArgb(0, 122, 255);
            series.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series.MarkerSize = 7;
            chartDoanhThu.Series.Add(series);

            // ================= TABLE =================
            dgvXeBanChay.Dock = DockStyle.Fill;
            dgvXeBanChay.BackgroundColor = Color.White;
            dgvXeBanChay.BorderStyle = BorderStyle.None;
            dgvXeBanChay.RowHeadersVisible = false;

            dgvXeBanChay.EnableHeadersVisualStyles = false;
            dgvXeBanChay.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 122, 255);
            dgvXeBanChay.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvXeBanChay.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvXeBanChay.ColumnHeadersHeight = 40;

            dgvXeBanChay.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvXeBanChay.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 255);
            dgvXeBanChay.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvXeBanChay.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);
            dgvXeBanChay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ================= FORM =================
            Controls.Add(dgvXeBanChay);
            Controls.Add(chartDoanhThu);
            Controls.Add(panelStats);
            Controls.Add(panelMain);

            panelMain.Controls.Add(dgvXeBanChay);
            panelMain.Controls.Add(chartDoanhThu);
            panelMain.Controls.Add(panelStats);

            ClientSize = new Size(1150, 800);
            Text = "Trang chủ - Dashboard";

            ((System.ComponentModel.ISupportInitialize)(chartDoanhThu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dgvXeBanChay)).EndInit();
            ResumeLayout(false);
        }
        private Panel CreateStatCard(string title, out Label valueLabel, Color c1, Color c2)
        {
            Panel card = new Panel();
            card.Width = 260;
            card.Height = 120;
            card.Margin = new Padding(10);
            card.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    card.ClientRectangle, c1, c2, LinearGradientMode.ForwardDiagonal))
                {
                    e.Graphics.FillRectangle(brush, card.ClientRectangle);
                }
            };

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.ForeColor = Color.Black;
            lblTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTitle.Location = new Point(15, 15);
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;

            valueLabel = new Label();
            valueLabel.Text = "0";
            valueLabel.ForeColor = Color.Black;
            valueLabel.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            valueLabel.Location = new Point(15, 45);
            valueLabel.AutoSize = true;
            valueLabel.BackColor = Color.Transparent;

            card.Controls.Add(lblTitle);
            card.Controls.Add(valueLabel);

            return card;
        }


    }
}
