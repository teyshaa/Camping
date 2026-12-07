using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HikeManager.Views;

namespace HikeManager
{
    public partial class Form1 : Form
    {
        private Panel _mainArea = null!;
        private readonly List<Button> _menuButtons = new();
        private Button? _activeButton;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            Text = "HikeManager — Керування гірськими походами";
            Size = new Size(1150, 720);
            MinimumSize = new Size(950, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.BackgroundColor;

            Panel sideMenu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = Theme.PrimaryColor
            };

            var logoPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown, WrapContents = false,
                Padding = new Padding(16, 14, 8, 12)
            };
            logoPanel.Controls.Add(new Label
            {
                Text = "HikeManager", Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = true, Margin = Padding.Empty
            });
            logoPanel.Controls.Add(new Label
            {
                Text = "Планування та логістика", Font = Theme.SmallFont,
                ForeColor = Color.FromArgb(180, 210, 195), AutoSize = true, Margin = Padding.Empty
            });

            Button btnRoutes = CreateMenuButton("Маршрути", () => ShowView(new RoutesView()));
            Button btnHikes = CreateMenuButton("Походи", () => ShowView(new HikesView(showHistory: false)));
            Button btnHistory = CreateMenuButton("Історія", () => ShowView(new HikesView(showHistory: true)));

            sideMenu.Controls.Add(btnHistory);
            sideMenu.Controls.Add(btnHikes);
            sideMenu.Controls.Add(btnRoutes);
            sideMenu.Controls.Add(logoPanel);

            _mainArea = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.BackgroundColor
            };

            Controls.Add(_mainArea);
            Controls.Add(sideMenu);

            SetActiveButton(btnRoutes);
            ShowView(new RoutesView());
        }

        private Button CreateMenuButton(string text, Action onClickAction)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 52,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance =
                {
                    BorderSize = 0,
                    MouseOverBackColor = Theme.SidebarHover,
                    MouseDownBackColor = Theme.SidebarActive
                },
                ForeColor = Color.White,
                Font = Theme.HeaderFont,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Cursor = Cursors.Hand,
                BackColor = Theme.PrimaryColor
            };

            btn.Click += (s, e) =>
            {
                SetActiveButton(btn);
                onClickAction();
            };

            _menuButtons.Add(btn);
            return btn;
        }

        private void SetActiveButton(Button button)
        {
            _activeButton = button;
            foreach (var btn in _menuButtons)
            {
                if (btn == button)
                {
                    btn.BackColor = Theme.SidebarActive;
                    btn.Font = new Font(Theme.HeaderFont.FontFamily, Theme.HeaderFont.Size, FontStyle.Bold);
                }
                else
                {
                    btn.BackColor = Theme.PrimaryColor;
                    btn.Font = Theme.HeaderFont;
                }
            }
        }

        public void ShowView(UserControl view)
        {
            _mainArea.SuspendLayout();

            while (_mainArea.Controls.Count > 0)
            {
                var ctrl = _mainArea.Controls[0];
                _mainArea.Controls.RemoveAt(0);
                ctrl.Dispose();
            }

            view.Dock = DockStyle.Fill;
            _mainArea.Controls.Add(view);
            _mainArea.ResumeLayout(true);
        }
    }
}