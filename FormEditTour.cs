using TravelCompanyApp.Database;
using TravelCompanyApp.Models;

namespace TravelCompanyApp
{
    public partial class FormEditTour : Form
    {
        private Tour _tour;
        private DbHelper _db;
        private bool _isSaved = false;

        private NumericUpDown nudAvailableSeats;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private NumericUpDown nudDuration;
        private Button btnSave;
        private Button btnCancel;

        public FormEditTour(Tour tour, DbHelper db)
        {
            InitializeComponent();
            _tour = tour;
            _db = db;
            LoadTourData();
        }

        private void InitializeComponent()
        {
            this.Text = $"Редактирование тура #{_tour?.TourID}";
            this.Size = new Size(650, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int y = 20;
            int spacing = 35;

            // Информация о туре (только для чтения)
            AddReadOnlyLabel("Организатор:", _tour?.Organizer ?? "", ref y, spacing);
            AddReadOnlyLabel("Страна:", _tour?.Country ?? "", ref y, spacing);
            AddReadOnlyLabel("Менеджер:", _tour?.Manager ?? "", ref y, spacing);

            // Количество мест
            var lblSeats = new Label { Text = "Количество мест:", Location = new Point(20, y), Size = new Size(150, 25) };
            nudAvailableSeats = new NumericUpDown { Location = new Point(180, y), Size = new Size(200, 25), Minimum = 0, Maximum = 999 };
            Controls.Add(lblSeats);
            Controls.Add(nudAvailableSeats);
            y += spacing;

            // Дата начала бронирования
            var lblStart = new Label { Text = "Начало бронирования:", Location = new Point(20, y), Size = new Size(150, 25) };
            dtpStartDate = new DateTimePicker { Location = new Point(180, y), Size = new Size(200, 25), Format = DateTimePickerFormat.Short };
            Controls.Add(lblStart);
            Controls.Add(dtpStartDate);
            y += spacing;

            // Дата окончания бронирования
            var lblEnd = new Label { Text = "Окончание бронирования:", Location = new Point(20, y), Size = new Size(150, 25) };
            dtpEndDate = new DateTimePicker { Location = new Point(180, y), Size = new Size(200, 25), Format = DateTimePickerFormat.Short };
            Controls.Add(lblEnd);
            Controls.Add(dtpEndDate);
            y += spacing;

            // Длительность
            var lblDuration = new Label { Text = "Длительность (дни):", Location = new Point(20, y), Size = new Size(150, 25) };
            nudDuration = new NumericUpDown { Location = new Point(180, y), Size = new Size(200, 25), Minimum = 1, Maximum = 365 };
            Controls.Add(lblDuration);
            Controls.Add(nudDuration);
            y += spacing + 10;

            // Кнопки
            btnSave = new Button { Text = "Сохранить", Location = new Point(100, y), Size = new Size(100, 35), BackColor = Color.LightGreen };
            btnSave.Click += BtnSave_Click;
            btnCancel = new Button { Text = "Отмена", Location = new Point(220, y), Size = new Size(100, 35), BackColor = Color.LightGray };
            btnCancel.Click += (s, e) => { Close(); };
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
        }

        private void AddReadOnlyLabel(string caption, string value, ref int y, int spacing)
        {
            var lblCaption = new Label { Text = caption, Location = new Point(20, y), Size = new Size(150, 25), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            var lblValue = new Label { Text = value, Location = new Point(180, y), Size = new Size(200, 25), BackColor = Color.LightGray, Padding = new Padding(3, 3, 3, 3) };
            Controls.Add(lblCaption);
            Controls.Add(lblValue);
            y += spacing;
        }

        private void LoadTourData()
        {
            nudAvailableSeats.Value = _tour.AvailableSeats;
            dtpStartDate.Value = _tour.BookingStartDate;
            dtpEndDate.Value = _tour.BookingEndDate;
            nudDuration.Value = _tour.Duration;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (dtpStartDate.Value > dtpEndDate.Value)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _tour.AvailableSeats = (int)nudAvailableSeats.Value;
            _tour.BookingStartDate = dtpStartDate.Value;
            _tour.BookingEndDate = dtpEndDate.Value;
            _tour.Duration = (int)nudDuration.Value;

            if (_db.UpdateTour(_tour))
            {
                _isSaved = true;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Ошибка при сохранении тура!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}