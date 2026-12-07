namespace QuanLyCuaHang.Utils
{
    /// <summary>Hàm hỗ trợ định dạng DataGridView.</summary>
    public static class GridHelper
    {
        /// <summary>
        /// Đặt tiêu đề cột. Truyền theo cặp: "TenCot", "Tiêu đề", "TenCot2", "Tiêu đề 2"...
        /// </summary>
        public static void DatTieuDe(DataGridView dgv, params string[] cap)
        {
            for (int i = 0; i + 1 < cap.Length; i += 2)
            {
                if (dgv.Columns.Contains(cap[i]))
                    dgv.Columns[cap[i]].HeaderText = cap[i + 1];
            }
        }

        /// <summary>Ẩn các cột không cần hiển thị.</summary>
        public static void AnCot(DataGridView dgv, params string[] tenCot)
        {
            foreach (string c in tenCot)
            {
                if (dgv.Columns.Contains(c)) dgv.Columns[c].Visible = false;
            }
        }

        /// <summary>Định dạng cột tiền: 1,000,000 và căn phải.</summary>
        public static void DinhDangTien(DataGridView dgv, params string[] tenCot)
        {
            foreach (string c in tenCot)
            {
                if (dgv.Columns.Contains(c))
                {
                    dgv.Columns[c].DefaultCellStyle.Format = "N0";
                    dgv.Columns[c].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        /// <summary>Định dạng cột ngày giờ.</summary>
        public static void DinhDangNgay(DataGridView dgv, string format, params string[] tenCot)
        {
            foreach (string c in tenCot)
            {
                if (dgv.Columns.Contains(c)) dgv.Columns[c].DefaultCellStyle.Format = format;
            }
        }

        public static string Tien(decimal soTien)
        {
            return soTien.ToString("N0") + " đ";
        }
    }
}
