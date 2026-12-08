using System;
using System.Drawing;
using System.Windows.Forms;
using HikeManager.Models;
using HikeManager.Services;
using HikeManager.Infrastructure;

namespace HikeManager.Views
{
    public class HikesView : UserControl
    {
        public bool ShowHistory { get; }
        private readonly IHikeService _hikeService;
        private DataGridView _grid = null!;
        private Label _lblSubtitle = null!;
        private Button _btnCreate = null!;
        private Button _btnDetails = null!;
        private Button _btnEdit = null!;
        private Button _btnDelete = null!;

        public HikesView(bool showHistory = false, IHikeService? hikeService = null)
        {
            ShowHistory = showHistory;
            _hikeService = hikeService ?? new HikeService();

            SetupUI();
            LoadData();
        }

        private void SetupUI()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.BackgroundColor;
            Font = Theme.RegularFont;

            Panel container = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 20, 25, 20),
                BackColor = Theme.BackgroundColor
            };

            _lblSubtitle = new Label
            {
                Text = ShowHistory
                    ? "Завершені за датою та архівовані вручну походи"
                    : "Поточні походи: керування групами, спорядженням та розрахунком витрат"
            };

            _btnCreate = new Button { Text = "+ Новий похід" };
            Theme.StylePrimaryButton(_btnCreate);
            _btnCreate.Click += BtnCreate_Click;

            _btnDetails = new Button { Text = "Деталі (вкладки)", Enabled = false };
            Theme.StyleSecondaryButton(_btnDetails);
            _btnDetails.Click += BtnDetails_Click;

            _btnEdit = new Button { Text = "Редагувати", Enabled = false };
            Theme.StyleSecondaryButton(_btnEdit);
            _btnEdit.Click += BtnEdit_Click;

            _btnDelete = new Button { Text = ShowHistory ? "Відновити" : "До архіву", Enabled = false };
            Theme.StyleDangerButton(_btnDelete);
            _btnDelete.Click += BtnDelete_Click;

            var actions = ShowHistory ? new[] { _btnDetails, _btnEdit, _btnDelete } : new[] { _btnCreate, _btnDetails, _btnEdit, _btnDelete };
            var topPanel = ViewLayout.Header(ShowHistory ? "Історія проведених походів" : "Активні та заплановані походи",
                Theme.TitleFont, _lblSubtitle, actions);

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill
            };
            Theme.StyleDataGridView(_grid);

            _grid.SelectionChanged += (s, e) => UpdateButtonsState();
            _grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) BtnDetails_Click(s, e);
            };

            container.Controls.Add(_grid);
            container.Controls.Add(topPanel);
            Controls.Add(container);
        }

        private void UpdateButtonsState()
        {
            bool hasSelection = _grid.SelectedRows.Count > 0;
            _btnDetails.Enabled = hasSelection;
            _btnEdit.Enabled = hasSelection;
            _btnDelete.Enabled = hasSelection && (!ShowHistory || _grid.SelectedRows[0].DataBoundItem is Hike { IsDeleted: true });
        }

        public void LoadData()
        {
            var data = ShowHistory ? _hikeService.GetHistory() : _hikeService.GetActive();
            _grid.DataSource = null;
            _grid.DataSource = data;

            if (_grid.Columns["Id"] != null) _grid.Columns["Id"].Visible = false;
            if (_grid.Columns["IsDeleted"] != null) _grid.Columns["IsDeleted"].Visible = false;
            if (_grid.Columns["RouteId"] != null) _grid.Columns["RouteId"].Visible = false;

            if (_grid.Columns["Name"] != null)
            {
                _grid.Columns["Name"].HeaderText = "Назва походу";
                _grid.Columns["Name"].FillWeight = 30;
            }
            if (_grid.Columns["RouteName"] != null)
            {
                _grid.Columns["RouteName"].HeaderText = "Маршрут";
                _grid.Columns["RouteName"].FillWeight = 30;
            }
            if (_grid.Columns["StartDate"] != null)
            {
                _grid.Columns["StartDate"].HeaderText = "Дата початку";
                _grid.Columns["StartDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                _grid.Columns["StartDate"].FillWeight = 15;
            }
            if (_grid.Columns["DurationDays"] != null)
            {
                _grid.Columns["DurationDays"].HeaderText = "Тривалість (дн.)";
                _grid.Columns["DurationDays"].FillWeight = 12;
                _grid.Columns["DurationDays"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (_grid.Columns["EndDate"] != null)
            {
                _grid.Columns["EndDate"].HeaderText = "Завершення";
                _grid.Columns["EndDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                _grid.Columns["EndDate"].FillWeight = 15;
            }

            Theme.FitColumnHeaders(_grid);
            UpdateButtonsState();
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            using (var form = new HikeEditForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void BtnDetails_Click(object? sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0) return;

            var selected = (Hike)_grid.SelectedRows[0].DataBoundItem;
            using (var form = new HikeDetailsForm(selected))
            {
                form.ShowDialog(this);
                LoadData();
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0) return;

            var selected = (Hike)_grid.SelectedRows[0].DataBoundItem;
            using (var form = new HikeEditForm(selected))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0) return;

            var selected = (Hike)_grid.SelectedRows[0].DataBoundItem;
            var result = MessageBox.Show(
                ShowHistory ? $"Зняти позначку архіву з походу «{selected.Name}»? Завершені за датою походи залишаються в історії."
                            : $"Перенести похід «{selected.Name}» до історії? Учасники, спорядження та витрати збережуться.",
                ShowHistory ? "Відновлення походу" : "Архівування походу",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (ShowHistory)
                    ErrorHandler.TryRun(() => _hikeService.RestoreHike(selected.Id), "Не вдалося відновити похід", this);
                else
                    ErrorHandler.TryRun(() => _hikeService.Delete(selected.Id), "Не вдалося архівувати похід", this);
                LoadData();
            }
        }
    }
}