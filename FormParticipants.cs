namespace CompetitionApp
{
    public partial class FormParticipants : Form
    {
        public FormParticipants()
        {
            InitializeComponent();
        }

        private void FormParticipants_Load(object sender, EventArgs e)
        {
            bool isGuest = AuthService.CurrentRole == UserRole.Guest;

            btnAdd.Visible    = !isGuest;
            btnEdit.Visible   = !isGuest;
            btnDelete.Visible = !isGuest;
            dgvParticipants.ReadOnly = isGuest;

            LoadSampleData();
        }

        private void LoadSampleData()
        {
            var dt = new System.Data.DataTable();
            dt.Columns.Add("ID",          typeof(int));
            dt.Columns.Add("ФИО",         typeof(string));
            dt.Columns.Add("Клуб",        typeof(string));
            dt.Columns.Add("Категория",   typeof(string));
            dt.Columns.Add("Результат",   typeof(string));

            dt.Rows.Add(1, "Иванов Иван Иванович",    "Динамо",     "Юниоры",   "—");
            dt.Rows.Add(2, "Петрова Мария Сергеевна",  "Спартак",    "Взрослые", "—");
            dt.Rows.Add(3, "Сидоров Алексей Юрьевич", "Локомотив",  "Мастера",  "—");

            dgvParticipants.DataSource = dt;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvParticipants.DataSource is System.Data.DataTable dt)
            {
                string filter = txtSearch.Text.Trim().Replace("'", "''");
                dt.DefaultView.RowFilter = string.IsNullOrEmpty(filter)
                    ? string.Empty
                    : $"ФИО LIKE '%{filter}%'";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Открыть форму добавления участника.", "Добавить",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvParticipants.CurrentRow == null) return;
            MessageBox.Show($"Редактировать строку #{dgvParticipants.CurrentRow.Index + 1}.", "Изменить",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvParticipants.CurrentRow == null) return;
            if (MessageBox.Show("Удалить выбранного участника?", "Удалить",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvParticipants.Rows.Remove(dgvParticipants.CurrentRow);
            }
        }
    }
}
