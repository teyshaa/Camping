using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HikeManager.Models;
using HikeManager.Services;
using HikeManager.Infrastructure;

namespace HikeManager.Views
{
    public class RoutesView : UserControl
    {
        private readonly IRouteService _routeService;
        private readonly DataGridView _grid;
        private readonly Button _btnEdit;
        private readonly Button _btnDelete;

        public RoutesView(IRouteService? routeService = null)
        {
            _routeService = routeService ?? new RouteService();

            Dock = DockStyle.Fill;
            BackColor = Theme.BackgroundColor;
            Font = Theme.RegularFont;

            Panel container = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30, 25, 30, 25),
                BackColor = Theme.BackgroundColor
            };

            var lblSubtitle = new Label
            {
                Text = "Перегляд, додавання, редагування та видалення гірських маршрутів"
            };

            Button btnAdd = new Button
            {
                Text = "+ Додати маршрут",
            };
            Theme.StylePrimaryButton(btnAdd);
            btnAdd.Click += BtnAdd_Click;

            _btnEdit = new Button
            {
                Text = "Редагувати",
                Enabled = false
            };
            Theme.StyleSecondaryButton(_btnEdit);
            _btnEdit.Click += BtnEdit_Click;

            _btnDelete = new Button
            {
                Text = "Видалити",
                Enabled = false
            };
            Theme.StyleDangerButton(_btnDelete);
            _btnDelete.Click += BtnDelete_Click;

            Button btnRefresh = new Button
            {
                Text = "Оновити",
            };
            Theme.StyleSecondaryButton(btnRefresh);
            btnRefresh.Click += (s, e) => LoadRoutes();

            var topPanel = ViewLayout.Header("Каталог маршрутів",
                Theme.TitleFont, lblSubtitle, btnAdd, _btnEdit, _btnDelete, btnRefresh);

            Panel gridCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.CardBackground,
                Padding = new Padding(12)
            };

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill
            };
            Theme.StyleDataGridView(_grid);
            SetupGridColumns();
            Theme.FitColumnHeaders(_grid);

            _grid.SelectionChanged += Grid_SelectionChanged;
            _grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) BtnEdit_Click(s, e);
            };

            gridCard.Controls.Add(_grid);

            container.Controls.Add(gridCard);
            container.Controls.Add(topPanel);

            Controls.Add(container);

            LoadRoutes();
        }

        private void SetupGridColumns()
        {
            _grid.AutoGenerateColumns = false;
            _grid.Columns.Clear();

            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 60,
                Visible = false
            });

            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Назва маршруту",
                FillWeight = 35
            });

            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Location",
                HeaderText = "Локація / Регіон",
                FillWeight = 30
            });

            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Difficulty",
                HeaderText = "Складність",
                FillWeight = 15
            });

            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DurationDays",
                HeaderText = "Тривалість (днів)",
                FillWeight = 15
            });

            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LengthKm",
                HeaderText = "Довжина (км)",
                FillWeight = 15
            });
        }

        public void LoadRoutes()
        {
            try
            {
                var routes = _routeService.GetAll();
                _grid.DataSource = null;
                _grid.DataSource = routes;

                UpdateActionButtonsState();
            }
            catch (Exception ex)
            {
                ErrorHandler.Handle(ex, "Не вдалося завантажити маршрути", this);
            }
        }

        private Route? GetSelectedRoute()
        {
            if (_grid.SelectedRows.Count == 0) return null;
            return _grid.SelectedRows[0].DataBoundItem as Route;
        }

        private void Grid_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateActionButtonsState();
        }

        private void UpdateActionButtonsState()
        {
            bool hasSelection = _grid.SelectedRows.Count > 0;
            _btnEdit.Enabled = hasSelection;
            _btnDelete.Enabled = hasSelection;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using (var form = new RouteEditForm())
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    try
                    {
                        _routeService.Add(form.RouteData);
                        LoadRoutes();
                    }
                    catch (Exception ex)
                    {
                        ErrorHandler.Handle(ex, "Не вдалося додати маршрут", this);
                    }
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            var selected = GetSelectedRoute();
            if (selected == null) return;

            using (var form = new RouteEditForm(selected))
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    try
                    {
                        _routeService.Update(form.RouteData);
                        LoadRoutes();
                    }
                    catch (Exception ex)
                    {
                        ErrorHandler.Handle(ex, "Не вдалося оновити маршрут", this);
                    }
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            var selected = GetSelectedRoute();
            if (selected == null) return;

            var result = MessageBox.Show(
                $"Ви впевнені, що хочете видалити маршрут «{selected.Name}»?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _routeService.Delete(selected.Id);
                    LoadRoutes();
                }
                catch (Exception ex)
                {
                    ErrorHandler.Handle(ex, "Не вдалося видалити маршрут", this);
                }
            }
        }
    }
}
