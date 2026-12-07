using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HikeManager.Models;
using HikeManager.Services;
using HikeManager.Infrastructure;

namespace HikeManager.Views
{
    public class HikeEditForm : Form
    {
        private readonly IHikeService  _hikeService;
        private readonly IRouteService _routeService;
        private readonly Hike          _hike;
        private readonly bool          _isEditMode;

        private readonly TextBox        _txtName;
        private readonly DateTimePicker _dtpStartDate;
        private readonly ComboBox       _cboRoute;
        private readonly Button         _btnSave;
        private readonly ErrorProvider  _errorProvider;

        public HikeEditForm(Hike?          existingHike = null,
                            IHikeService?  hikeService  = null,
                            IRouteService? routeService = null)
        {
            _hikeService  = hikeService  ?? new HikeService();
            _routeService = routeService ?? new RouteService();
            _isEditMode   = existingHike != null;

            _hike = _isEditMode
                ? new Hike
                  {
                      Id        = existingHike!.Id,
                      Name      = existingHike.Name,
                      StartDate = existingHike.StartDate,
                      IsDeleted = existingHike.IsDeleted,
                      RouteId   = existingHike.RouteId
                  }
                : new Hike { StartDate = DateTime.Today };

            _errorProvider = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };

            Text            = _isEditMode ? "Редагування походу" : "Новий похід";
            Size            = new Size(500, 360);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            MinimizeBox     = false;
            BackColor       = Color.FromArgb(235, 245, 235);
            Font            = new Font("Segoe UI", 10f, FontStyle.Regular);

            _txtName = new TextBox { Text = _hike.Name };
            _dtpStartDate = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy",
                Value = _hike.StartDate
            };
            _cboRoute = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Name", ValueMember = "Id"
            };
            _btnSave = new Button { Text = "Зберегти" };
            Theme.StylePrimaryButton(_btnSave);
            _btnSave.Click += BtnSave_Click;
            var btnCancel = new Button { Text = "Скасувати", DialogResult = DialogResult.Cancel };
            Theme.StyleSecondaryButton(btnCancel);

            ViewLayout.LayoutEditor(this, Text, _btnSave, btnCancel,
                ("Назва походу *:", _txtName), ("Дата початку *:", _dtpStartDate), ("Маршрут *:", _cboRoute));
            AcceptButton = _btnSave;
            CancelButton = btnCancel;

            LoadRoutes();
        }

        private void LoadRoutes()
        {
            try
            {
                List<Route> routes = _routeService.GetAll();

                if (_isEditMode && !routes.Exists(route => route.Id == _hike.RouteId))
                {
                    var original = _routeService.GetById(_hike.RouteId);
                    if (original != null) routes.Add(original);
                }

                if (routes.Count == 0)
                {
                    _btnSave.Enabled = false;
                    _cboRoute.Enabled = false;

                    MessageBox.Show(
                        "Спочатку додайте маршрут у розділі «Маршрути», а потім створюйте похід.",
                        "Маршрути відсутні",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                _cboRoute.DataSource    = null;
                _cboRoute.DataSource    = routes;
                _cboRoute.DisplayMember = "Name";
                _cboRoute.ValueMember   = "Id";

                if (_isEditMode && _hike.RouteId > 0)
                {
                    _cboRoute.SelectedValue = _hike.RouteId;

                    if (_cboRoute.SelectedValue == null ||
                        (int)_cboRoute.SelectedValue != _hike.RouteId)
                    {
                        _cboRoute.SelectedIndex = -1;
                    }
                }
                else if (_cboRoute.Items.Count > 0)
                {
                    _cboRoute.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.Handle(ex, "Не вдалося завантажити маршрути", this);
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            _errorProvider.Clear();

            bool hasError = false;

            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                _errorProvider.SetError(_txtName, "Введіть назву походу");
                hasError = true;
            }

            if (_cboRoute.SelectedValue == null)
            {
                _errorProvider.SetError(_cboRoute, "Оберіть маршрут");
                hasError = true;
            }

            if (hasError) return;

            _hike.Name      = _txtName.Text.Trim();
            _hike.StartDate = _dtpStartDate.Value.Date;
            _hike.RouteId   = (int)_cboRoute.SelectedValue!;

            try
            {
                if (_isEditMode)
                    _hikeService.Update(_hike);
                else
                    _hikeService.Create(_hike);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ErrorHandler.Handle(ex, "Не вдалося зберегти похід", this);
            }
        }
    }
}
