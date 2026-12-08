using System;
using System.Drawing;
using System.Windows.Forms;
using HikeManager.Models;
using HikeManager.Services;

namespace HikeManager.Views
{
    public class RouteEditForm : Form
    {
        private readonly TextBox _txtName;
        private readonly TextBox _txtLocation;
        private readonly ComboBox _cboDifficulty;
        private readonly NumericUpDown _numDurationDays;
        private readonly NumericUpDown _numLengthKm;
        private readonly ErrorProvider _errorProvider;

        public Route RouteData { get; private set; }

        public RouteEditForm(Route? existingRoute = null)
        {
            RouteData = existingRoute != null
                ? new Route
                {
                    Id = existingRoute.Id,
                    Name = existingRoute.Name,
                    Location = existingRoute.Location,
                    Difficulty = existingRoute.Difficulty,
                    DurationDays = existingRoute.DurationDays,
                    LengthKm = existingRoute.LengthKm
                }
                : new Route
                {
                    Difficulty = "Легкий",
                    DurationDays = 1
                };

            _errorProvider = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };

            Text = existingRoute == null ? "Додавання нового маршруту" : "Редагування маршруту";
            Size = new Size(520, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Theme.BackgroundColor;
            Font = Theme.RegularFont;

            _txtName = new TextBox { Text = RouteData.Name };
            _txtLocation = new TextBox { Text = RouteData.Location ?? string.Empty };
            _cboDifficulty = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cboDifficulty.Items.AddRange(new object[] { "Легкий", "Середній", "Складний" });
            _cboDifficulty.SelectedItem = string.IsNullOrWhiteSpace(RouteData.Difficulty) ? "Легкий" : RouteData.Difficulty;
            _numDurationDays = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 365,
                Value = Math.Max(1, RouteData.DurationDays)
            };
            _numLengthKm = new NumericUpDown
            {
                Minimum = 0,
                Maximum = Math.Max((decimal)RouteService.MaxLengthKm, (decimal)(RouteData.LengthKm ?? 0)),
                DecimalPlaces = 1,
                Increment = 0.5m,
                Value = RouteData.LengthKm.HasValue ? (decimal)RouteData.LengthKm.Value : 0
            };
            Button btnSave = new Button
            {
                Text = "Зберегти",
                DialogResult = DialogResult.None
            };
            Theme.StylePrimaryButton(btnSave);
            btnSave.Click += BtnSave_Click;

            Button btnCancel = new Button
            {
                Text = "Скасувати",
                DialogResult = DialogResult.Cancel
            };
            Theme.StyleSecondaryButton(btnCancel);

            ViewLayout.LayoutEditor(this, Text, btnSave, btnCancel,
                ("Назва маршруту *:", _txtName), ("Локація / Регіон:", _txtLocation),
                ("Складність *:", _cboDifficulty), ("Тривалість (днів) *:", _numDurationDays),
                ("Довжина (км):", _numLengthKm));

            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            _errorProvider.Clear();
            bool hasError = false;

            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                _errorProvider.SetError(_txtName, "Будь ласка, введіть назву маршруту");
                hasError = true;
            }

            if (_cboDifficulty.SelectedIndex < 0)
            {
                _errorProvider.SetError(_cboDifficulty, "Оберіть рівень складності");
                hasError = true;
            }

            if (_numDurationDays.Value < 1)
            {
                _errorProvider.SetError(_numDurationDays, "Тривалість повинна бути не менше 1 дня");
                hasError = true;
            }

            if (hasError)
            {
                return;
            }

            RouteData.Name = _txtName.Text.Trim();
            RouteData.Location = string.IsNullOrWhiteSpace(_txtLocation.Text) ? null : _txtLocation.Text.Trim();
            RouteData.Difficulty = _cboDifficulty.SelectedItem?.ToString() ?? "Легкий";
            RouteData.DurationDays = (int)_numDurationDays.Value;
            RouteData.LengthKm = _numLengthKm.Value > 0 ? (double)_numLengthKm.Value : null;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
