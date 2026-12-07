using System;
using System.Drawing;
using System.Windows.Forms;
using HikeManager.Models;
using HikeManager.Services;
using HikeManager.Infrastructure;

namespace HikeManager.Views
{
    public class EquipmentEditForm : Form
    {
        private readonly EquipmentService _service;
        public EquipmentItem Item { get; private set; }

        private TextBox _txtName = null!;
        private NumericUpDown _numQuantity = null!;
        private Button _btnSave = null!;
        private Button _btnCancel = null!;

        public EquipmentEditForm(int hikeId, EquipmentItem? item = null)
        {
            _service = new EquipmentService();
            Item = item != null
                ? new EquipmentItem { Id = item.Id, HikeId = item.HikeId, Name = item.Name, Quantity = item.Quantity }
                : new EquipmentItem { HikeId = hikeId, Quantity = 1 };

            SetupUI();
            LoadData();
        }

        private void SetupUI()
        {
            Text = Item.Id == 0 ? "Додати спорядження" : "Редагувати спорядження";
            Size = new Size(380, 250);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Theme.BackgroundColor;
            Font = Theme.RegularFont;

            _txtName = new TextBox();
            _numQuantity = new NumericUpDown { Minimum = 1, Maximum = Math.Max(EquipmentService.MaxQuantity, Item.Quantity) };

            _btnSave = new Button
            {
                Text = "Зберегти",
                DialogResult = DialogResult.None
            };
            Theme.StylePrimaryButton(_btnSave);
            _btnSave.Click += BtnSave_Click;

            _btnCancel = new Button
            {
                Text = "Скасувати",
                DialogResult = DialogResult.Cancel
            };
            Theme.StyleSecondaryButton(_btnCancel);
            _btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

            AcceptButton = _btnSave;
            CancelButton = _btnCancel;

            ViewLayout.LayoutEditor(this, null, _btnSave, _btnCancel,
                ("Назва спорядження *", _txtName), ("Кількість *", _numQuantity));
        }

        private void LoadData()
        {
            _txtName.Text = Item.Name;
            _numQuantity.Value = Item.Quantity >= 1 ? Item.Quantity : 1;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            Item.Name = _txtName.Text.Trim();
            Item.Quantity = (int)_numQuantity.Value;

            try
            {
                _service.Save(Item);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ErrorHandler.Handle(ex, "Не вдалося зберегти спорядження", this);
            }
        }
    }
}
