using TravelCompanyApp.Models;

namespace TravelCompanyApp
{
    public partial class FormViewClients : Form
    {
        private DataGridView dgvClients;
        private Button btnClose;
        private Label lblTitle;

        public FormViewClients(string tourName, List<Client> clients)
        {
            InitializeComponent();
            lblTitle.Text = $"Клиенты по туру: {tourName}";
            LoadClients(clients);
        }

        private void InitializeComponent()
        {
            this.Text = "Просмотр клиентов тура";
            this.Size = new Size(900, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            lblTitle = new Label
            {
                Location = new Point(20, 20),
                Size = new Size(850, 30),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Text = "Клиенты по туру:"
            };

            dgvClients = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(850, 350),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            btnClose = new Button
            {
                Text = "Закрыть",
                Location = new Point(380, 430),
                Size = new Size(100, 35),
                BackColor = Color.LightGray
            };
            btnClose.Click += (s, e) => Close();

            Controls.Add(lblTitle);
            Controls.Add(dgvClients);
            Controls.Add(btnClose);

            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            dgvClients.Columns.Clear();
            dgvClients.Columns.Add("ClientID", "ID клиента");
            dgvClients.Columns.Add("FullName", "ФИО");
            dgvClients.Columns.Add("Age", "Возраст");
            dgvClients.Columns.Add("PassportData", "Паспортные данные");
            dgvClients.Columns.Add("ForeignPassportData", "Загранпаспорт");

            dgvClients.Columns["ClientID"].Width = 80;
            dgvClients.Columns["FullName"].Width = 250;
            dgvClients.Columns["Age"].Width = 70;
            dgvClients.Columns["PassportData"].Width = 150;
            dgvClients.Columns["ForeignPassportData"].Width = 150;
        }

        private void LoadClients(List<Client> clients)
        {
            dgvClients.Rows.Clear();

            if (clients.Count == 0)
            {
                dgvClients.Rows.Add("Нет клиентов", "", "", "", "");
                return;
            }

            foreach (var client in clients)
            {
                dgvClients.Rows.Add(
                    client.ClientID,
                    client.FullName,
                    client.Age,
                    client.PassportData,
                    client.ForeignPassportData
                );
            }
        }
    }
}