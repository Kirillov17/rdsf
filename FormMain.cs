using System.Text;
using TravelCompanyApp.Database;
using TravelCompanyApp.Models;

namespace TravelCompanyApp
{
    public partial class FormMain : Form
    {
        private DbHelper _db;
        private List<Tour> _currentTours;

        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Button btnSearch;
        private DataGridView dgvTours;
        private Button btnEditTour;
        private Button btnViewClients;
        private Button btnExportClients;
        private SaveFileDialog saveFileDialog;

        public FormMain()
        {
            InitializeComponent();
            _db = new DbHelper();

            if (!_db.TestConnection())
            {
                MessageBox.Show("Не удалось подключиться к базе данных!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Туристическая компания - Управление турами";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Дата начала
            var lblStart = new Label { Text = "Дата начала периода:", Location = new Point(20, 20), Size = new Size(150, 25) };
            dtpStartDate = new DateTimePicker { Location = new Point(180, 20), Size = new Size(150, 25), Format = DateTimePickerFormat.Short };

            // Дата окончания
            var lblEnd = new Label { Text = "Дата окончания периода:", Location = new Point(360, 20), Size = new Size(150, 25) };
            dtpEndDate = new DateTimePicker { Location = new Point(520, 20), Size = new Size(150, 25), Format = DateTimePickerFormat.Short };

            // Кнопка поиска
            btnSearch = new Button { Text = "Показать туры", Location = new Point(700, 18), Size = new Size(150, 30), BackColor = Color.LightBlue };
            btnSearch.Click += BtnSearch_Click;

            // Таблица туров
            dgvTours = new DataGridView
            {
                Location = new Point(20, 70),
                Size = new Size(1140, 400),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            dgvTours.SelectionChanged += DgvTours_SelectionChanged;

            // Кнопка редактирования тура
            btnEditTour = new Button
            {
                Text = "✏ Редактировать выбранный тур",
                Location = new Point(20, 490),
                Size = new Size(200, 40),
                BackColor = Color.Gold,
                Enabled = false
            };
            btnEditTour.Click += BtnEditTour_Click;

            // Кнопка просмотра клиентов
            btnViewClients = new Button
            {
                Text = "👥 Просмотреть клиентов тура",
                Location = new Point(240, 490),
                Size = new Size(200, 40),
                BackColor = Color.LightGreen,
                Enabled = false
            };
            btnViewClients.Click += BtnViewClients_Click;

            // Кнопка экспорта клиентов в файл
            btnExportClients = new Button
            {
                Text = "💾 Вывести клиентов в файл",
                Location = new Point(460, 490),
                Size = new Size(200, 40),
                BackColor = Color.LightCoral,
                Enabled = false
            };
            btnExportClients.Click += BtnExportClients_Click;

            saveFileDialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                DefaultExt = "txt",
                FileName = "clients_list.txt"
            };

            Controls.Add(lblStart);
            Controls.Add(dtpStartDate);
            Controls.Add(lblEnd);
            Controls.Add(dtpEndDate);
            Controls.Add(btnSearch);
            Controls.Add(dgvTours);
            Controls.Add(btnEditTour);
            Controls.Add(btnViewClients);
            Controls.Add(btnExportClients);

            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            dgvTours.Columns.Clear();
            dgvTours.Columns.Add("TourID", "ID тура");
            dgvTours.Columns.Add("Organizer", "Организатор");
            dgvTours.Columns.Add("Country", "Страна");
            dgvTours.Columns.Add("Manager", "Менеджер");
            dgvTours.Columns.Add("AvailableSeats", "Свободно мест");
            dgvTours.Columns.Add("BookingStartDate", "Начало бронирования");
            dgvTours.Columns.Add("BookingEndDate", "Окончание бронирования");
            dgvTours.Columns.Add("Duration", "Длительность (дни)");

            foreach (DataGridViewColumn col in dgvTours.Columns)
            {
                col.ReadOnly = true;
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            var startDate = dtpStartDate.Value.Date;
            var endDate = dtpEndDate.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _currentTours = _db.GetToursByDateRange(startDate, endDate);
                dgvTours.Rows.Clear();

                if (_currentTours.Count == 0)
                {
                    MessageBox.Show("За указанный период туры не найдены.", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnEditTour.Enabled = false;
                    btnViewClients.Enabled = false;
                    btnExportClients.Enabled = false;
                    return;
                }

                foreach (var tour in _currentTours)
                {
                    dgvTours.Rows.Add(
                        tour.TourID, tour.Organizer, tour.Country, tour.Manager,
                        tour.AvailableSeats,
                        tour.BookingStartDate.ToShortDateString(),
                        tour.BookingEndDate.ToShortDateString(),
                        tour.Duration
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvTours_SelectionChanged(object? sender, EventArgs e)
        {
            bool hasSelection = dgvTours.SelectedRows.Count > 0;
            btnEditTour.Enabled = hasSelection;
            btnViewClients.Enabled = hasSelection;
            btnExportClients.Enabled = hasSelection;
        }

        private void BtnEditTour_Click(object? sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0) return;

            var selectedRow = dgvTours.SelectedRows[0];
            int tourId = Convert.ToInt32(selectedRow.Cells["TourID"].Value);
            var tour = _currentTours.First(t => t.TourID == tourId);

            var editForm = new FormEditTour(tour, _db);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                BtnSearch_Click(null, EventArgs.Empty); // Обновить список
                MessageBox.Show("Тур успешно обновлён!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnViewClients_Click(object? sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0) return;

            var selectedRow = dgvTours.SelectedRows[0];
            int tourId = Convert.ToInt32(selectedRow.Cells["TourID"].Value);
            string tourName = $"{selectedRow.Cells["Country"].Value} (ID:{tourId})";

            var clients = _db.GetClientsByTourId(tourId);

            var viewForm = new FormViewClients(tourName, clients);
            viewForm.ShowDialog();
        }

        private void BtnExportClients_Click(object? sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0) return;

            var selectedRow = dgvTours.SelectedRows[0];
            int tourId = Convert.ToInt32(selectedRow.Cells["TourID"].Value);
            string tourName = $"{selectedRow.Cells["Country"].Value} (ID:{tourId})";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var clients = _db.GetClientsByTourId(tourId);

                    using (var writer = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                    {
                        writer.WriteLine($"Список клиентов по туру: {tourName}");
                        writer.WriteLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                        writer.WriteLine(new string('=', 80));
                        writer.WriteLine();

                        if (clients.Count == 0)
                        {
                            writer.WriteLine("По данному туру нет заявок от клиентов.");
                        }
                        else
                        {
                            writer.WriteLine($"{"ID",-6}|{"ФИО",-35}|{"Возраст",-8}|{"Паспорт",-15}|{"Загранпаспорт",-15}|");
                            writer.WriteLine(new string('-', 88));

                            foreach (var client in clients)
                            {
                                writer.WriteLine($"|{client.ClientID,-6}|{client.FullName,-35}|{client.Age,-8}|{client.PassportData,-15}|{client.ForeignPassportData,-15}|");
                            }
                        }
                    }

                    MessageBox.Show($"Список клиентов сохранён в файл:\n{saveFileDialog.FileName}",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}