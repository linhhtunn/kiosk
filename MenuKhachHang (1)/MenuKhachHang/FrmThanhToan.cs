using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MenuKhachHang
{
    public partial class FrmThanhToan : Form
    {
        // ===== Model một dòng hàng =====
        public class CheckoutItem
        {
            public string MaMon { get; set; }      
            public string TenMon { get; set; }
            public int SoLuong { get; set; }
            public decimal DonGia { get; set; }
            public decimal ThanhTien => SoLuong * DonGia;
        }

        private readonly List<CheckoutItem> _items;
        private readonly decimal _tong;

        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["QUANLYCUAHANG"].ConnectionString;

        public FrmThanhToan(List<CheckoutItem> items, decimal tong)
        {
            InitializeComponent();
            _items = items ?? new List<CheckoutItem>();
            _tong = tong;
            this.StartPosition = FormStartPosition.CenterParent;
            this.AcceptButton = btnXong;
        }

        private void FrmThanhToan_Load(object sender, EventArgs e)
        {
            dgvOrder.AutoGenerateColumns = false;
            dgvOrder.Columns.Clear();

            dgvOrder.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Món",
                DataPropertyName = nameof(CheckoutItem.TenMon),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvOrder.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "SL",
                DataPropertyName = nameof(CheckoutItem.SoLuong),
                Width = 50
            });
            dgvOrder.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Đơn giá",
                DataPropertyName = nameof(CheckoutItem.DonGia),
                DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight },
                Width = 100
            });
            dgvOrder.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Thành tiền",
                DataPropertyName = nameof(CheckoutItem.ThanhTien),
                DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight },
                Width = 120
            });

            dgvOrder.DataSource = _items;
            lblTongTien.Text = _tong.ToString("N0") + " đ";

            if (cboQuan.Items.Count == 0)
            {
                cboQuan.Items.AddRange(new object[] {
                    "Ba Đình","Hoàn Kiếm","Đống Đa","Hai Bà Trưng",
                    "Cầu Giấy","Thanh Xuân","Hà Đông"
                });
                cboQuan.SelectedIndex = 0;
            }

            rdoChuyenKhoan.Checked = true;
            picQR.Visible = true;
        }

        // ================== TẠO MÃ TỰ ĐỘNG ==================

        private string TaoMaKhachHang()
        {
            string maKH = "KH001";
            try
            {
                string query = "SELECT TOP 1 MaKH FROM KHACH_HANG ORDER BY MaKH DESC";
                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            string lastMa = result.ToString().Trim();
                            if (lastMa.Length >= 3 && int.TryParse(lastMa.Substring(2), out int number))
                            {
                                maKH = "KH" + (number + 1).ToString("000");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo mã KH: " + ex.Message);
            }
            return maKH;
        }

        private string TaoMaPhien()
        {
            string maPhien = "P001";
            try
            {
                string query = "SELECT TOP 1 MaPhien FROM PHIEN_ORDER ORDER BY CAST(SUBSTRING(MaPhien, 2, LEN(MaPhien)-1) AS INT) DESC";

                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            string lastMa = result.ToString().Trim();
                            if (lastMa.Length >= 2 && int.TryParse(lastMa.Substring(1), out int number))
                            {
                                maPhien = "P" + (number + 1).ToString("000");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo mã phiên: " + ex.Message);
            }
            return maPhien;
        }

        private string TaoMaHoaDon()
        {
            string maHD = "HD001";
            try
            {
                string query = @"
                SELECT TOP 1 MaHD 
                FROM HOA_DON 
                ORDER BY CAST(SUBSTRING(MaHD, 3, LEN(MaHD) - 2) AS INT) DESC";

                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            string lastMa = result.ToString().Trim();
                            if (lastMa.Length >= 3 && int.TryParse(lastMa.Substring(2), out int number))
                            {
                                maHD = "HD" + (number + 1).ToString("000");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo mã hóa đơn: " + ex.Message);
            }
            return maHD;
        }

        // ===== LƯU ĐƠN HÀNG =====
        private string LuuDonHang()
        {
            if (_items == null || _items.Count == 0)
                throw new Exception("Giỏ hàng trống!");

            foreach (var item in _items)
            {
                if (string.IsNullOrWhiteSpace(item.MaMon))
                    throw new Exception($"Món '{item.TenMon}' thiếu mã món (MaMon)!");
            }

            string maKH = null, maPhien = null, maHD = null;

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. KHÁCH HÀNG
                    string checkKH = "SELECT MaKH FROM KHACH_HANG WHERE SDT = @SDT";
                    using (SqlCommand cmd = new SqlCommand(checkKH, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@SDT", txtPhone.Text.Trim());
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            maKH = result.ToString().Trim();
                        else
                        {
                            maKH = TaoMaKhachHang();
                            string diaChiFull = cboQuan.Text + ", " + txtDiaChi.Text.Trim();
                            string insertKH = @"INSERT INTO KHACH_HANG (MaKH, TenKH, SDT, DiaChi)
                                               VALUES (@MaKH, @TenKH, @SDT, @DiaChi)";
                            using (SqlCommand cmdKH = new SqlCommand(insertKH, conn, transaction))
                            {
                                cmdKH.Parameters.AddWithValue("@MaKH", maKH);
                                cmdKH.Parameters.AddWithValue("@TenKH", txtHoTen.Text.Trim());
                                cmdKH.Parameters.AddWithValue("@SDT", txtPhone.Text.Trim());
                                cmdKH.Parameters.AddWithValue("@DiaChi", diaChiFull);
                                cmdKH.ExecuteNonQuery();
                            }
                        }
                    }

                    // 2. PHIÊN ORDER
                    maPhien = TaoMaPhien();
                    string insertPhien = @"INSERT INTO PHIEN_ORDER (MaPhien, MaKH, MaMay, ThoiGianBatDau, TrangThai)
                                          VALUES (@MaPhien, @MaKH, 'M01', GETDATE(), 'Hoat dong')";
                    using (SqlCommand cmdPhien = new SqlCommand(insertPhien, conn, transaction))
                    {
                        cmdPhien.Parameters.AddWithValue("@MaPhien", maPhien);
                        cmdPhien.Parameters.AddWithValue("@MaKH", maKH);
                        cmdPhien.ExecuteNonQuery();
                    }

                    // 3. HÓA ĐƠN
                    maHD = TaoMaHoaDon();
                    string phuongThuc = rdoChuyenKhoan.Checked ? "Chuyển khoản" : "Tiền mặt";
                    string insertHD = @"INSERT INTO HOA_DON (MaHD, NgayLap, MaNV, MaPhien, TongTien, PhuongThucTT, TrangThai)
                                       VALUES (@MaHD, GETDATE(), 'NV01', @MaPhien, @TongTien, @PhuongThucTT, 'Pending')";
                    using (SqlCommand cmdHD = new SqlCommand(insertHD, conn, transaction))
                    {
                        cmdHD.Parameters.AddWithValue("@MaHD", maHD);
                        cmdHD.Parameters.AddWithValue("@MaPhien", maPhien);
                        cmdHD.Parameters.AddWithValue("@TongTien", _tong);
                        cmdHD.Parameters.AddWithValue("@PhuongThucTT", phuongThuc);
                        cmdHD.ExecuteNonQuery();
                    }

                    // 4. CHI TIẾT HÓA ĐƠN + CẬP NHẬT TỒN KHO
                    string insertCTHD = @"INSERT INTO CHI_TIET_HOA_DON (MaHD, MaMon, SoLuong, DonGia)
                                         VALUES (@MaHD, @MaMon, @SoLuong, @DonGia)";
                    foreach (var item in _items)
                    {
                        // Kiểm tra đủ hàng
                        string checkSql = "SELECT SoLuong FROM MON_AN WHERE MaMon = @MaMon";
                        using (SqlCommand cmdCheck = new SqlCommand(checkSql, conn, transaction))
                        {
                            cmdCheck.Parameters.AddWithValue("@MaMon", item.MaMon.Trim());
                            int ton = Convert.ToInt32(cmdCheck.ExecuteScalar() ?? 0);
                            if (ton < item.SoLuong)
                                throw new Exception($"Món '{item.TenMon}' không đủ hàng (còn {ton}).");
                        }

                        // Thêm chi tiết hóa đơn
                        using (SqlCommand cmdCT = new SqlCommand(insertCTHD, conn, transaction))
                        {
                            cmdCT.Parameters.AddWithValue("@MaHD", maHD);
                            cmdCT.Parameters.AddWithValue("@MaMon", item.MaMon.Trim());
                            cmdCT.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                            cmdCT.Parameters.AddWithValue("@DonGia", item.DonGia);
                            cmdCT.ExecuteNonQuery();
                        }

                        
                    }

                    transaction.Commit();
                    return maHD;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Lỗi lưu đơn hàng: " + ex.Message);
                }
            }
        }

        // ===== NÚT XONG =====
        private void btnXong_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên.");
                txtHoTen.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại.");
                txtPhone.Focus();
                return;
            }


            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ.");
                txtDiaChi.Focus();
                return;
            }
            string sdt = txtPhone.Text.Trim();
            if (!Regex.IsMatch(sdt, @"^0\d{9,10}$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ!\n\n" +
                               "Yêu cầu:\n" +
                               "• Bắt đầu bằng số 0\n" +
                               "• Có đúng 10-11 chữ số\n" +
                               "• Chỉ chứa chữ số",
                               "Lỗi định dạng",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
                txtPhone.Focus();
                txtPhone.SelectAll();
                return;
            }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnXong.Enabled = false;

                string maHD = LuuDonHang();

                this.Cursor = Cursors.Default;
                btnXong.Enabled = true;

                MessageBox.Show($"✓ Đã tạo đơn hàng {maHD} thành công!\n\n" +
                               $"Tổng tiền: {_tong:N0} đ\n" +
                               $"Đơn hàng đang chờ xác nhận từ quản lý.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                btnXong.Enabled = true;

                MessageBox.Show("❌ Có lỗi:\n\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rdoChuyenKhoan_CheckedChanged(object sender, EventArgs e)
            => picQR.Visible = rdoChuyenKhoan.Checked;

        private void rdoTienMat_CheckedChanged(object sender, EventArgs e)
            => picQR.Visible = rdoChuyenKhoan.Checked;

        private void FrmThanhToan_Load_1(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void grbOrder_Enter(object sender, EventArgs e) { }
    }
}
