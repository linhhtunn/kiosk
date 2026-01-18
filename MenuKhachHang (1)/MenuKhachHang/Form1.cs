using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MenuKhachHang
{
    public partial class Form1 : Form
    {
        int cartQty = 0;
        decimal cartTotal = 0m;
        const decimal PRICE_FALLBACK = 50000m;

        readonly Dictionary<string, int> itemQty = new Dictionary<string, int>();
        readonly Dictionary<string, string> itemMaMon = new Dictionary<string, string>();

        Label _lblTotalAmount;

        string connectionString = "Data Source=LINH\\MSSQLSERVER01;Initial Catalog=QUANLYCUAHANG;Integrated Security=True;Trust Server Certificate=True";

        public Form1()
        {
            InitializeComponent();
            UpdateCartLabel();

            pnlCart.Visible = false;
            pnlCart.BringToFront();

            lblCart.Cursor = Cursors.Hand;
            lblCart.Click -= lblCart_Click;
            lblCart.Click += lblCart_Click;

            this.Resize += (_, __) => { if (pnlCart.Visible) PositionCartPanel(); };

            _lblTotalAmount =
                this.Controls.Find("lblTotalAmount", true).FirstOrDefault() as Label ??
                this.Controls.Find("lblTong", true).FirstOrDefault() as Label ??
                this.Controls.Find("lblCartTotal", true).FirstOrDefault() as Label ??
                this.Controls.Find("lblTotalValue", true).FirstOrDefault() as Label;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            flpCart.Controls.Clear();
            ketNoiDb();
        }

        private void ketNoiDb()
        {
            flpMenu.Controls.Clear();
            string sql = "SELECT MaMon, TenMon, Gia, MaLoai,HinhAnh, SoLuong FROM MON_AN";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string ma = reader["MaMon"].ToString().Trim();
                        string ten = reader["TenMon"].ToString().Trim();
                        decimal gia = Convert.ToDecimal(reader["Gia"]);
                        string loai = reader["MaLoai"].ToString().Trim();
                        int soLuong = Convert.ToInt32(reader["SoLuong"]);

                        string img = reader["HinhAnh"]?.ToString().Trim();
                        string imageFolder = @"D:\Nam 3 ky 1\Laptrinh.net\MenuKhachHang_ThanhToan_LuuDB (2)\MenuKhachHang_ThanhToan_LuuDB (2)\MenuKhachHang (1)\img";
                        string imagePath = Path.Combine(imageFolder, img);

                        if (!File.Exists(imagePath))
                            imagePath = Path.Combine(imageFolder, "default.jpg");
                        Panel theMon = new Panel()
                        {
                            Width = 200,
                            Height = 250,
                            BackColor = Color.White,
                            BorderStyle = BorderStyle.FixedSingle,
                            Tag = loai
                        };

                        PictureBox pic = new PictureBox()
                        {
                            ImageLocation = imagePath,
                            SizeMode = PictureBoxSizeMode.StretchImage,
                            Dock = DockStyle.Top,
                            Height = 130
                        };

                        Label lblTen = new Label()
                        {
                            Text = ten,
                            Dock = DockStyle.Top,
                            Height = 35,
                            TextAlign = ContentAlignment.MiddleCenter,
                            Font = new Font("Segoe UI", 10, FontStyle.Bold)
                        };

                        Label lblGia = new Label()
                        {
                            Text = $"Giá: {gia:N0} đ",
                            Dock = DockStyle.Top,
                            Height = 25,
                            TextAlign = ContentAlignment.MiddleCenter
                        };

                        Label lblSoLuong = new Label()
                        {
                            Text = $"Còn lại: {soLuong}",
                            Dock = DockStyle.Top,
                            Height = 25,
                            TextAlign = ContentAlignment.MiddleCenter,
                            ForeColor = soLuong > 0 ? Color.DarkGreen : Color.Red
                        };

                        Button btnAdd = new Button()
                        {
                            Text = "Thêm vào giỏ",
                            Dock = DockStyle.Bottom,
                            Tag = gia,
                            AccessibleDescription = ten,
                            Name = ma,
                            Enabled = soLuong > 0
                        };

                        btnAdd.Click += btnAddToCart_Click;

                        theMon.Controls.Add(btnAdd);
                        theMon.Controls.Add(lblSoLuong);
                        theMon.Controls.Add(lblGia);
                        theMon.Controls.Add(lblTen);
                        theMon.Controls.Add(pic);

                        flpMenu.Controls.Add(theMon);
                    }
                }
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;

            string maMon = btn.Name;

            decimal price = PRICE_FALLBACK;
            if (btn.Tag != null && decimal.TryParse(btn.Tag.ToString(), out var p))
                price = p;

            string name = string.IsNullOrWhiteSpace(btn.AccessibleDescription)
                            ? btn.Text
                            : btn.AccessibleDescription;

            Image thumb = GetCardImageFrom(btn);

            if (!itemMaMon.ContainsKey(name))
            {
                itemMaMon[name] = maMon;
            }

            if (!itemQty.ContainsKey(name)) itemQty[name] = 0;
            itemQty[name]++;

            cartQty++;
            cartTotal += price;

            AddCartRow(name, price, thumb);
            UpdateCartLabel();
        }

        void UpdateCartLabel()
        {
            lblCart.Text = $"{cartQty} món - {FormatVnd(cartTotal)}";

            if (_lblTotalAmount != null)
                _lblTotalAmount.Text = FormatVnd(cartTotal);
        }

        static string FormatVnd(decimal money)
        {
            var vi = CultureInfo.GetCultureInfo("vi-VN");
            return $"VND {money.ToString("N0", vi)}";
        }

        private void ApplyFilter(string category)
        {
            foreach (Control card in flpMenu.Controls)
            {
                if (card is Panel)
                {
                    var tag = (card.Tag ?? "").ToString().Trim();
                    bool match = string.IsNullOrEmpty(category)
                                 || tag.Equals(category, StringComparison.OrdinalIgnoreCase);
                    card.Visible = match;
                }
            }
            SetActiveButtonStyle(category);
        }

        private void SetActiveButtonStyle(string category)
        {
            var buttons = new[] { btnAll, btnMonMy, btnMonBanh, btnDoCuon };
            foreach (var b in buttons)
            {
                b.BackColor = SystemColors.Control;
                b.ForeColor = Color.Black;
            }
            Button active = btnAll;
            if (string.Equals(category, "MonMy", StringComparison.OrdinalIgnoreCase)) active = btnMonMy;
            else if (string.Equals(category, "MonBanh", StringComparison.OrdinalIgnoreCase)) active = btnMonBanh;
            else if (string.Equals(category, "DoCuon", StringComparison.OrdinalIgnoreCase)) active = btnDoCuon;

            active.BackColor = Color.MediumSlateBlue;
            active.ForeColor = Color.White;
        }

        private void btnAll_Click(object sender, EventArgs e) => ApplyFilter(null);
        private void btnMonMy_Click(object sender, EventArgs e) => ApplyFilter("LM01");
        private void btnMonBanh_Click(object sender, EventArgs e) => ApplyFilter("LM02");
        private void btnDoCuon_Click(object sender, EventArgs e) => ApplyFilter("LM03");

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void flowLayoutPanel5_Paint(object sender, PaintEventArgs e) { }
        private void panel1_MouseEnter(object sender, EventArgs e) { }
        private void panel1_MouseLeave(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void panel1_Paint_1(object sender, PaintEventArgs e) { }
        private void cartItemControl1_Load(object sender, EventArgs e) { }

        private void PositionCartPanel()
        {
            var bottomRightScreen = lblCart.PointToScreen(new Point(lblCart.Width, lblCart.Height));
            var host = pnlCart.Parent ?? this;
            var p = host.PointToClient(bottomRightScreen);

            int x = p.X - pnlCart.Width;
            int y = p.Y + 6;

            x = Math.Max(0, Math.Min(x, host.ClientSize.Width - pnlCart.Width - 4));
            y = Math.Max(0, Math.Min(y, host.ClientSize.Height - pnlCart.Height - 4));

            pnlCart.Location = new Point(x, y);
            pnlCart.BringToFront();
        }

        private void lblCart_Click(object sender, EventArgs e)
        {
            UpdateCartLabel();

            if (!pnlCart.Visible)
            {
                foreach (Control c in flpCart.Controls)
                    c.Width = flpCart.ClientSize.Width - 8;

                PositionCartPanel();
                pnlCart.Visible = true;
            }
            else pnlCart.Visible = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            flpCart.Controls.Clear();
            cartQty = 0;
            cartTotal = 0;
            itemQty.Clear();
            itemMaMon.Clear();
            UpdateCartLabel();
            pnlCart.Visible = false;
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cartQty == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var items = BuildCheckoutItems();

            // ẨN FORM MENU TRƯỚC KHI MỞ FORM THANH TOÁN
            this.Hide();

            using (var frm = new FrmThanhToan(items, cartTotal))
            {
                var rs = frm.ShowDialog();

                // HIỂN THỊ LẠI FORM MENU SAU KHI THANH TOÁN XONG
                this.Show();

                if (rs == DialogResult.OK)
                {
                    btnClear_Click(sender, e);
                    // Reload lại dữ liệu món ăn để cập nhật số lượng
                    ketNoiDb();
                }
            }
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            pnlCart.Visible = false;
        }

        private Image GetCardImageFrom(Button btn)
        {
            Control card = btn;
            while (card != null && !(card is Panel)) card = card.Parent;
            if (card == null) card = btn.Parent;

            var pic = card.Controls.CastControlTree()
                                   .OfType<PictureBox>()
                                   .FirstOrDefault();
            return pic?.Image;
        }

        private void AddCartRow(string name, decimal price, Image thumb)
        {
            var row = new CartItemControl
            {
                ItemName = name,
                Price = price
            };
            if (thumb != null) row.Thumbnail = thumb;
            row.Width = flpCart.ClientSize.Width - 8;

            row.RemoveRequested += (s, e) =>
            {
                flpCart.Controls.Remove(row);
                cartQty = Math.Max(0, cartQty - 1);
                cartTotal = Math.Max(0, cartTotal - price);

                if (itemQty.ContainsKey(name))
                {
                    itemQty[name] = Math.Max(0, itemQty[name] - 1);
                    if (itemQty[name] == 0)
                    {
                        itemQty.Remove(name);
                        itemMaMon.Remove(name);
                    }
                }

                UpdateCartLabel();
                if (cartQty == 0) pnlCart.Visible = false;
            };

            flpCart.Controls.Add(row);
            flpCart.ScrollControlIntoView(row);
        }

        private List<FrmThanhToan.CheckoutItem> BuildCheckoutItems()
        {
            var result = new List<FrmThanhToan.CheckoutItem>();

            foreach (var kv in itemQty)
            {
                string tenMon = kv.Key;
                int soLuong = kv.Value;
                decimal donGia = FindPriceForItem(tenMon);

                string maMon = itemMaMon.ContainsKey(tenMon) ? itemMaMon[tenMon] : "";

                result.Add(new FrmThanhToan.CheckoutItem
                {
                    MaMon = maMon,
                    TenMon = tenMon,
                    SoLuong = soLuong,
                    DonGia = donGia
                });
            }

            if (result.Count == 0)
            {
                foreach (Control c in flpCart.Controls)
                {
                    if (c is CartItemControl row)
                    {
                        string tenMon = row.ItemName;
                        string maMon = itemMaMon.ContainsKey(tenMon) ? itemMaMon[tenMon] : "";

                        result.Add(new FrmThanhToan.CheckoutItem
                        {
                            MaMon = maMon,
                            TenMon = tenMon,
                            SoLuong = 1,
                            DonGia = row.Price
                        });
                    }
                }
            }

            return result;
        }

        private decimal FindPriceForItem(string tenMon)
        {
            foreach (Control c in flpCart.Controls)
            {
                if (c is CartItemControl row &&
                    string.Equals(row.ItemName, tenMon, StringComparison.CurrentCultureIgnoreCase))
                {
                    return row.Price;
                }
            }
            return PRICE_FALLBACK;
        }
    }

    static class ControlExtensions
    {
        public static IEnumerable<Control> CastControlTree(this Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                foreach (var child in c.Controls.CastControlTree())
                    yield return child;
                yield return c;
            }
        }
    }
}