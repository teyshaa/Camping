using System.Drawing;
using System.Windows.Forms;

namespace HikeManager
{
    public static class Theme
    {
        public static readonly Color PrimaryColor = Color.FromArgb(40, 75, 60);
        public static readonly Color BackgroundColor = Color.FromArgb(235, 245, 235);
        public static readonly Color SidebarHover = Color.FromArgb(52, 96, 78);
        public static readonly Color SidebarActive = Color.FromArgb(30, 58, 46);
        public static readonly Color CardBackground = Color.White;
        public static readonly Color TextPrimary = Color.FromArgb(35, 45, 40);
        public static readonly Color TextMuted = Color.FromArgb(100, 115, 105);
        public static readonly Color BorderColor = Color.FromArgb(205, 220, 210);
        public static readonly Color DangerColor = Color.FromArgb(185, 45, 45);
        public static readonly Color DangerHover = Color.FromArgb(160, 35, 35);

        public static readonly Font TitleFont = new Font("Segoe UI", 20, FontStyle.Bold);
        public static readonly Font SubtitleFont = new Font("Segoe UI", 14, FontStyle.Bold);
        public static readonly Font HeaderFont = new Font("Segoe UI", 11, FontStyle.Bold);
        public static readonly Font RegularFont = new Font("Segoe UI", 10, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Segoe UI", 10, FontStyle.Bold);
        public static readonly Font SmallFont = new Font("Segoe UI", 9, FontStyle.Regular);

        public static void StylePrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = PrimaryColor;
            btn.ForeColor = Color.White;
            btn.Font = HeaderFont;
            btn.Cursor = Cursors.Hand;
            btn.Height = 38;
        }

        public static void StyleDangerButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = DangerColor;
            btn.ForeColor = Color.White;
            btn.Font = HeaderFont;
            btn.Cursor = Cursors.Hand;
            btn.Height = 38;
        }

        public static void StyleSecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = BorderColor;
            btn.FlatAppearance.BorderSize = 1;
            btn.BackColor = Color.White;
            btn.ForeColor = TextPrimary;
            btn.Font = BoldFont;
            btn.Cursor = Cursors.Hand;
            btn.Height = 38;
        }

        public static void FitColumnHeaders(DataGridView grid)
        {
            // Set minimums before asking the grid to distribute the remaining width.
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!column.Visible) continue;
                int width = 0;
                foreach (var word in column.HeaderText.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    width = Math.Max(width, TextRenderer.MeasureText(word, HeaderFont).Width);

                // Leave space for cell padding and the native sort indicator.
                width += grid.ColumnHeadersDefaultCellStyle.Padding.Horizontal + grid.LogicalToDeviceUnits(20);
                if (column.ValueType == typeof(DateTime))
                    width = Math.Max(width, TextRenderer.MeasureText("00.00.0000", grid.Font).Width
                        + grid.DefaultCellStyle.Padding.Horizontal);

                column.MinimumWidth = width;
            }
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public static void StyleDataGridView(DataGridView grid)
        {
            grid.BackgroundColor = CardBackground;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(230, 235, 230);
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 36;
            grid.Font = RegularFont;

            grid.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(215, 235, 225);
            grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
            grid.DefaultCellStyle.Padding = new Padding(4);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 252, 248);
        }
    }
}
