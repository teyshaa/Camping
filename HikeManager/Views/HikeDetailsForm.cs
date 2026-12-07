using System;
using System.Drawing;
using System.Windows.Forms;
using HikeManager.Models;
using HikeManager.Services;
using HikeManager.Infrastructure;

namespace HikeManager.Views
{
    public class HikeDetailsForm : Form
    {
        private readonly Hike          _hike;
        private readonly IRouteService _routeService;
        public HikeDetailsForm(Hike hike, IRouteService? routeService = null)
        {
            _hike         = hike ?? throw new ArgumentNullException(nameof(hike));
            _routeService = routeService ?? new RouteService();

            Text            = $"Деталі: {_hike.Name}";
            Size            = new Size(760, 600);
            MinimumSize     = new Size(680, 520);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox     = true;
            MinimizeBox     = false;
            BackColor       = Theme.BackgroundColor;
            Font            = Theme.RegularFont;

            Panel outer = new Panel
            {
                Dock      = DockStyle.Fill,
                Padding   = new Padding(12, 8, 12, 8),
                BackColor = Theme.BackgroundColor
            };

            Panel headerCard = BuildHeaderCard();
            TabControl tabs = BuildTabControl();

            Button btnClose = new Button { Text = "Закрити", Width = 110, Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            Theme.StyleSecondaryButton(btnClose);
            btnClose.Click += (s, e) => Close();

            var closeRow = ViewLayout.Actions(btnClose);
            closeRow.FlowDirection = FlowDirection.RightToLeft;
            closeRow.Dock = DockStyle.Bottom;

            outer.Controls.Add(tabs);          
            outer.Controls.Add(headerCard);    
            outer.Controls.Add(closeRow);

            Controls.Add(outer);
        }

        private Panel BuildHeaderCard()
        {
            Route? route = null;
            try
            {
                route = _routeService.GetById(_hike.RouteId);
            }
            catch (Exception ex)
            {
                AppLogger.Warning($"Не вдалося завантажити маршрут RouteId={_hike.RouteId} для картки походу", ex);
            }

            string difficulty = route?.Difficulty ?? "—";
            var card = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2, BackColor = Theme.CardBackground, Padding = new Padding(12, 6, 12, 6)
            };
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            var name = new Label
            {
                Text = _hike.Name, AutoSize = true, Dock = DockStyle.Fill,
                Font = Theme.SubtitleFont, ForeColor = Theme.PrimaryColor
            };
            card.Controls.Add(name, 0, 0);
            card.SetColumnSpan(name, 2);
            AddDetail(card, 0, 1, $"Дата: {_hike.StartDate:dd.MM.yyyy} — {_hike.EndDate:dd.MM.yyyy}");
            AddDetail(card, 1, 1, $"Складність: {difficulty}");
            AddDetail(card, 0, 2, $"Маршрут: {_hike.RouteName ?? "—"}");
            AddDetail(card, 1, 2, $"Тривалість: {_hike.DurationDays} дн.");

            return card;
        }

        private TabControl BuildTabControl()
        {
            var tabs = new TabControl
            {
                Dock      = DockStyle.Fill,
                Font      = Theme.HeaderFont,
                Padding   = new Point(10, 4)
            };

            tabs.Controls.Add(BuildParticipantsTab());
            tabs.Controls.Add(BuildEquipmentTab());
            tabs.Controls.Add(BuildFinancesTab(tabs));

            return tabs;
        }

        private TabPage BuildParticipantsTab()
        {
            var page = new TabPage("👥  Учасники") { BackColor = Theme.BackgroundColor };
            var view = new ParticipantsView();
            view.LoadHike(_hike.Id);
            page.Controls.Add(view);
            return page;
        }

        private TabPage BuildEquipmentTab()
        {
            var page = new TabPage("🎒  Спорядження") { BackColor = Theme.BackgroundColor };
            var view = new EquipmentView();
            view.LoadHike(_hike.Id);
            page.Controls.Add(view);
            return page;
        }

        private TabPage BuildFinancesTab(TabControl tabs)
        {
            var page = new TabPage("💰  Фінанси") { BackColor = Theme.BackgroundColor };
            var expensesView = new ExpensesView();
            expensesView.SetHikeProvider(id => id == _hike.Id ? _hike : null);
            tabs.Selected += (_, e) =>
            {
                if (e.TabPage == page)
                    expensesView.LoadHike(_hike.Id);
            };
            page.Controls.Add(expensesView);
            return page;
        }

        private static void AddDetail(TableLayoutPanel card, int column, int row, string text)
        {
            card.Controls.Add(new Label
            {
                Text = text, AutoSize = true, Dock = DockStyle.Fill,
                Font = Theme.RegularFont, ForeColor = Theme.TextPrimary
            }, column, row);
        }
    }
}
