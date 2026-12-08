using System.Drawing;
using System.Windows.Forms;

namespace HikeManager.Views
{
    internal static class ViewLayout
    {
        public static FlowLayoutPanel Actions(params Button[] buttons)
        {
            var row = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Dock = DockStyle.Top,
                WrapContents = true,
                Margin = Padding.Empty
            };

            foreach (var button in buttons)
            {
                button.AutoSize = true;
                button.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                button.MinimumSize = new Size(0, 36);
                button.Padding = new Padding(9, 3, 9, 3);
                button.Margin = new Padding(0, 3, 6, 3);
                row.Controls.Add(button);
            }
            return row;
        }

        public static TableLayoutPanel Header(string title, Font font, Label subtitle, params Button[] buttons)
        {
            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                Padding = new Padding(0, 0, 0, 5)
            };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            header.Controls.Add(new Label
            {
                Text = title, Font = font, ForeColor = Theme.PrimaryColor,
                AutoSize = true, Dock = DockStyle.Fill, Margin = Padding.Empty
            }, 0, 0);
            subtitle.AutoSize = true;
            subtitle.Dock = DockStyle.Fill;
            subtitle.Font = Theme.SmallFont;
            subtitle.ForeColor = Theme.TextMuted;
            subtitle.Margin = new Padding(0, 1, 0, 4);
            header.Controls.Add(subtitle, 0, 1);
            header.Controls.Add(Actions(buttons), 0, 2);
            return header;
        }

        public static void LayoutEditor(Form form, string? title, Button save, Button cancel,
            params (string Caption, Control Input)[] fields)
        {
            bool stackFields = title == null;
            form.AutoScroll = true;
            form.Padding = new Padding(16);
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = stackFields ? 1 : 2, BackColor = Theme.CardBackground, Padding = new Padding(12)
            };
            if (!stackFields)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            int row = 0;
            if (title != null)
            {
                var heading = new Label
                {
                    Text = title, Font = Theme.SubtitleFont, ForeColor = Theme.PrimaryColor,
                    AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 10)
                };
                table.Controls.Add(heading, 0, row++);
                table.SetColumnSpan(heading, 2);
            }
            foreach (var (caption, input) in fields)
            {
                var label = new Label
                {
                    Text = caption, AutoSize = true, Anchor = AnchorStyles.Left,
                    Font = Theme.BoldFont, ForeColor = Theme.TextPrimary, Margin = new Padding(0, 4, 8, 4)
                };
                table.Controls.Add(label, 0, row);
                if (stackFields) row++;
                input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                input.Margin = stackFields ? new Padding(0, 0, 0, 4) : new Padding(0, 5, 18, 5);
                table.Controls.Add(input, stackFields ? 0 : 1, row++);
            }
            var actions = Actions(cancel, save);
            actions.FlowDirection = FlowDirection.RightToLeft;
            actions.Margin = new Padding(0, 6, 0, 0);
            table.Controls.Add(actions, 0, row);
            table.SetColumnSpan(actions, table.ColumnCount);
            form.Controls.Add(table);
            form.Load += (_, _) =>
            {
                int contentHeight = table.GetPreferredSize(new Size(table.Width, 0)).Height
                    + form.Padding.Vertical;
                int maxHeight = Screen.FromControl(form).WorkingArea.Height - (form.Height - form.ClientSize.Height);
                if (contentHeight > form.ClientSize.Height)
                    form.ClientSize = new Size(form.ClientSize.Width, Math.Min(contentHeight, maxHeight));
            };
        }
    }
}
