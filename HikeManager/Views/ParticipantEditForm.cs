using System;
using System.Drawing;
using System.Windows.Forms;
using HikeManager.Models;
using HikeManager.Services;
using HikeManager.Infrastructure;

namespace HikeManager.Views
{
    public class ParticipantEditForm : Form
    {
        private readonly ParticipantService _service;
        public Participant Participant { get; private set; }

        private TextBox _txtFullName = null!;
        private TextBox _txtPhone = null!;
        private TextBox _txtNote = null!;
        private Button _btnSave = null!;
        private Button _btnCancel = null!;

        public ParticipantEditForm(int hikeId, Participant? participant = null)
        {
            _service = new ParticipantService();
            Participant = participant ?? new Participant { HikeId = hikeId };

            SetupUI();
            LoadData();
        }

        private void SetupUI()
        {
            this.Text = Participant.Id == 0 ? "Додати учасника" : "Редагувати учасника";
            this.Size = new Size(420, 340);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.BackgroundColor;
            this.Font = Theme.RegularFont;

            _txtFullName = new TextBox();
            _txtPhone = new TextBox();
            _txtNote = new TextBox();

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
            _btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.AcceptButton = _btnSave;
            this.CancelButton = _btnCancel;

            ViewLayout.LayoutEditor(this, null, _btnSave, _btnCancel,
                ("ПІБ *", _txtFullName), ("Телефон (напр. +380501234567)", _txtPhone), ("Примітка", _txtNote));
        }

        private void LoadData()
        {
            _txtFullName.Text = Participant.FullName;
            _txtPhone.Text = Participant.Phone;
            _txtNote.Text = Participant.Note;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            Participant.FullName = _txtFullName.Text;
            Participant.Phone = _txtPhone.Text;
            Participant.Note = _txtNote.Text;

            try
            {
                _service.Save(Participant);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                ErrorHandler.Handle(ex, "Не вдалося зберегти учасника", this);
            }
        }
    }
}