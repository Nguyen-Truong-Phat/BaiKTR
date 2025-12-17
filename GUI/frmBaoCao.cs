using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms; // Thư viện báo cáo
using BUS;
using DAL;

namespace GUI
{
    public partial class frmBaoCao : Form
    {
        BUS_XetNghiem bus = new BUS_XetNghiem();

        public frmBaoCao()
        {
            InitializeComponent();
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            // 1. Load danh sách công ty lên ComboBox
            cboCongTy.DataSource = bus.GetAllCongTy();
            cboCongTy.DisplayMember = "TenCty";
            cboCongTy.ValueMember = "MaCty";

            // 2. Làm mới báo cáo (lúc đầu trắng)
            this.rpvNhanVien.RefreshReport();
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy mã công ty được chọn
                string maCty = cboCongTy.SelectedValue.ToString();

                // 2. Lấy danh sách nhân viên theo công ty đó
                List<NHANVIEN> listNV = bus.LayNhanVienTheoCongTy(maCty); // Hàm này mình đã viết ở bước trước

                // 3. Khai báo nguồn dữ liệu cho báo cáo
                // "DataSet1" là tên Dataset bạn đặt ở BƯỚC 1 (trong file rdlc)
                ReportDataSource rds = new ReportDataSource("DataSet1", listNV);

                // 4. Gán vào ReportViewer
                rpvNhanVien.LocalReport.ReportPath = "rptXetNghiem.rdlc"; // Tên file báo cáo
                rpvNhanVien.LocalReport.DataSources.Clear();
                rpvNhanVien.LocalReport.DataSources.Add(rds);

                // 5. Hiển thị
                rpvNhanVien.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}