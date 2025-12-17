using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BUS; // Tham chiếu tới project BUS
using DAL; // Tham chiếu tới project DAL (Để dùng class NHANVIEN)

namespace GUI
{
    public partial class Form1 : Form
    {
        // Khởi tạo BUS để gọi logic
        BUS_XetNghiem bus = new BUS_XetNghiem();
        
        // Biến cờ: True = Đang cập nhật, False = Đang thêm mới
        bool isUpdate = false; 

        public Form1()
        {
            InitializeComponent();
        }

        // Sự kiện Form Load
        private void Form1_Load(object sender, EventArgs e)
        {
            dgvNhanVien.AutoGenerateColumns = false; // Tắt tự tạo cột để dùng cột mình design
            LoadData();
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LoadCombobox();
            ResetForm();
        }

        // Hàm load dữ liệu lên GridView
        void LoadData()
        {
            dgvNhanVien.DataSource = bus.GetAllNhanVien();
        }

        // Hàm load dữ liệu Công ty vào ComboBox
        void LoadCombobox()
        {
            cboCongTy.DataSource = bus.GetAllCongTy();
            cboCongTy.DisplayMember = "TenCty";
            cboCongTy.ValueMember = "MaCty";
        }

        // Hàm reset form về trạng thái ban đầu
        void ResetForm()
        {
            grpThongTin.Enabled = false; // Khóa lại, chờ lần tìm kiếm tiếp theo
            txtID.Text = "";
            txtHoTen.Text = "";
            txtSLXN.Text = "";
            radAmTinh.Checked = true;
            if (cboCongTy.Items.Count > 0) cboCongTy.SelectedIndex = 0;

            txtID.Focus(); // Đưa con trỏ về ô nhập ID
        }

        // Sự kiện Format hiển thị cột "Kết quả"
        private void dgvNhanVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Kiểm tra đúng cột AmTinh
            if (dgvNhanVien.Columns[e.ColumnIndex].Name == "AmTinh" && e.Value != null)
            {
                bool val = (bool)e.Value;
                // True -> Âm Tính, False -> +
                e.Value = val ? "Âm Tính" : "+";
                e.FormattingApplied = true;
            }
        }

        // 1. Xử lý nút TÌM
        private void btnTim_Click(object sender, EventArgs e)
        {
            string id = txtID.Text.Trim();

            // Kiểm tra tính hợp lệ ID (như code cũ)
            string check = bus.KiemTraID(id);
            if (check != "OK") { MessageBox.Show(check); return; }

            NHANVIEN nv = bus.TimNhanVien(id);

            // DÒNG QUAN TRỌNG NHẤT: Mở khóa GroupBox để người dùng nhập liệu
            grpThongTin.Enabled = true;

            if (nv == null)
            {
                // === TRƯỜNG HỢP 3.1: ID CHƯA CÓ -> CHUẨN BỊ THÊM MỚI ===
                txtHoTen.Text = "";           // Xóa trắng tên để người dùng nhập
                txtSLXN.Text = "1";           // Lần xét nghiệm đầu tiên
                txtSLXN.ReadOnly = true;      // Không cho sửa số lần
                radAmTinh.Checked = true;     // Mặc định Âm tính

                // Đặt cờ là FALSE (nghĩa là đang Thêm mới)
                isUpdate = false;

                MessageBox.Show("Mã nhân viên chưa tồn tại. Mời nhập thông tin để thêm mới.", "Thông báo");
            }
            else
            {
                // === TRƯỜNG HỢP: ID ĐÃ CÓ -> CHUẨN BỊ CẬP NHẬT ===
                txtHoTen.Text = nv.HoTen;
                txtSLXN.Text = (nv.SoLanXN + 1).ToString(); //[cite: 204]: Tăng số lần lên 1
                txtSLXN.ReadOnly = true;

                if (nv.AmTinh) radAmTinh.Checked = true; else radDuongTinh.Checked = true;
                cboCongTy.SelectedValue = nv.MaCty;

                // Đặt cờ là TRUE (nghĩa là đang Sửa)
                isUpdate = true;
            }
        }

        // 2. Xử lý nút CẬP NHẬT
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            // Validate: Bắt buộc phải nhập tên mới cho lưu
            if (string.IsNullOrEmpty(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên nhân viên!");
                return;
            }

            // Gom dữ liệu từ giao diện vào đối tượng
            NHANVIEN nv = new NHANVIEN();
            nv.ID = txtID.Text.Trim(); // ID lấy từ ô tìm kiếm
            nv.HoTen = txtHoTen.Text;
            nv.SoLanXN = int.Parse(txtSLXN.Text);
            nv.AmTinh = radAmTinh.Checked;
            nv.MaCty = cboCongTy.SelectedValue.ToString();

            // === XỬ LÝ YÊU CẦU 3.1: THÊM MỚI ===
            if (isUpdate == false)
            {
                // Gọi BUS thêm nhân viên
                if (bus.ThemNhanVien(nv))
                {
                    MessageBox.Show("Thêm mới thành công!"); // [cite: 210]
                    LoadData();   //[cite: 214]: Cập nhật lại DataGridView
                    ResetForm();  //[cite: 215]: Reset về mặc định
                }
                else
                {
                    MessageBox.Show("Thêm thất bại (Có thể ID bị trùng trong CSDL)!");
                }
            }
            // === XỬ LÝ YÊU CẦU 3.2: CẬP NHẬT ===
            else
            {
                // Gọi BUS cập nhật nhân viên
                if (bus.CapNhatNhanVien(nv))
                {
                    MessageBox.Show("Cập nhật thành công!"); // [cite: 213]
                    LoadData();   // [cite: 214]
                    ResetForm();  // [cite: 215]
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại!");
                }
            }
        }

        // 3. Menu F1: Danh sách Dương tính
        private void menuDuongTinh_Click(object sender, EventArgs e)
        {
            // Gọi BUS lấy danh sách dương tính và đổ vào GridView
            dgvNhanVien.DataSource = bus.LayDSDuongTinh();
        }

        // Xử lý Menu F2: Danh sách Công ty đủ Yêu cầu [cite: 247]
        private void menuCtyDuYC_Click(object sender, EventArgs e)
        {
            // Lấy danh sách tên công ty từ BUS
            List<string> dsCongTy = bus.LayDSCongTyDuYC();

            if (dsCongTy.Count == 0)
            {
                MessageBox.Show("Chưa có công ty nào test đủ số lượng yêu cầu.");
            }
            else
            {
                // Tạo chuỗi thông báo
                string thongBao = "Các Công Ty đã test đủ Y/C:\n";
                for (int i = 0; i < dsCongTy.Count; i++)
                {
                    // Format: 1. Tên Công Ty (xuống dòng) [cite: 252]
                    thongBao += (i + 1) + ". " + dsCongTy[i] + "\n";
                }

                MessageBox.Show(thongBao, "Thông báo");
            }
        }

        private void menuBaoCao_Click(object sender, EventArgs e)
        {
            frmBaoCao f = new frmBaoCao();
            f.ShowDialog();
        }
    }
}