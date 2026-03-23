using System.Drawing;
using System.Windows.Forms;
namespace GUI
{
    partial class FormQuanLy
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelForm = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();

            this.btn_TongQuan = CreateMenuButton("Tổng Quan", 100);
            this.btn_SanPham = CreateMenuButton("Quản Lý Sản Phẩm", 160);
            this.btn_KhachHang = CreateMenuButton("Quản Lý Khách Hàng", 220);
            this.btn_NhanVien = CreateMenuButton("Quản Lý Nhân Viên", 280);
            this.btn_NhaCungCap = CreateMenuButton("Quản Lý Nhà Cung Cấp", 340);
            this.btn_BanHang = CreateMenuButton("Bán Hàng", 400);
            this.btn_HoaDon = CreateMenuButton("Hóa Đơn", 460);
            this.btn_NhapHang = CreateMenuButton("Nhập Hàng", 520);
            this.btn_QuanLyPhieuNhap = CreateMenuButton("Quản Lý Phiếu Nhập", 580);
            this.btn_ThongKe = CreateMenuButton("Báo Cáo Thống Kê", 640);

            // ===== PANEL MENU =====
            this.panel1.Dock = DockStyle.Left;
            this.panel1.Width = 260;
            this.panel1.BackColor = Color.FromArgb(0, 120, 212); // DodgerBlue

            // ===== LABEL =====
            this.label1.Text = "DANH MỤC";
            this.label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.label1.ForeColor = Color.White;
            this.label1.AutoSize = true;
            this.label1.Location = new Point(50, 30);

            // ===== PANEL FORM =====
            this.panelForm.Dock = DockStyle.Fill;
            this.panelForm.BackColor = Color.White;
            this.panelForm.BorderStyle = BorderStyle.None;

            // ===== ADD CONTROLS =====
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.AddRange(new Control[]
            {
        btn_TongQuan,
        btn_SanPham,
        btn_KhachHang,
        btn_NhanVien,
        btn_NhaCungCap,
        btn_BanHang,
        btn_HoaDon,
        btn_NhapHang,
        btn_QuanLyPhieuNhap,
        btn_ThongKe
            });

            this.Controls.Add(this.panelForm);
            this.Controls.Add(this.panel1);
            this.Load += new System.EventHandler(this.FormQuanLy_Load);
            // ===== FORM =====
            this.Text = "Quản Lý Hệ Thống";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.WhiteSmoke;
        }

        #endregion

        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_BanHang;
        private System.Windows.Forms.Button btn_ThongKe;
        private System.Windows.Forms.Button btn_NhaCungCap;
        private System.Windows.Forms.Button btn_NhanVien;
        private System.Windows.Forms.Button btn_KhachHang;
        private System.Windows.Forms.Button btn_SanPham;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_NhapHang;
        private System.Windows.Forms.Button btn_TongQuan;
        private System.Windows.Forms.Button btn_QuanLyPhieuNhap;
        private System.Windows.Forms.Button btn_HoaDon;

    private Button CreateMenuButton(string text, int top)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Width = 220;
            btn.Height = 45;
            btn.Left = 20;
            btn.Top = top;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btn.ForeColor = Color.Black;
            btn.BackColor = Color.White; // RoyalBlue
            btn.Cursor = Cursors.Hand;

            //// Hiệu ứng hover
            //btn.MouseEnter += (s, e) =>
            //{
            //    btn.BackColor = Color.FromArgb(100, 149, 237); // CornflowerBlue
            //};
            //btn.MouseLeave += (s, e) =>
            //{
            //    btn.BackColor = Color.FromArgb(65, 105, 225);
            //};

            return btn;
        }

    } }