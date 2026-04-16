namespace CompetitionApp
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            LoadClubsData();
            LoadCategoriesData();
        }

        private void LoadClubsData()
        {
            var dt = new System.Data.DataTable();
            dt.Columns.Add("ID",         typeof(int));
            dt.Columns.Add("Название",   typeof(string));
            dt.Columns.Add("Город",      typeof(string));
            dt.Columns.Add("Тренер",     typeof(string));
            dt.Columns.Add("Участников", typeof(int));

            dt.Rows.Add(1, "Динамо",     "Москва",          "Орлов А.В.",   12);
            dt.Rows.Add(2, "Спартак",    "Санкт-Петербург", "Власов К.Е.",   9);
            dt.Rows.Add(3, "Локомотив",  "Казань",          "Зайцева М.И.",  7);

            dgvClubs.DataSource = dt;
        }

        private void LoadCategoriesData()
        {
            var dt = new System.Data.DataTable();
            dt.Columns.Add("ID",            typeof(int));
            dt.Columns.Add("Категория",     typeof(string));
            dt.Columns.Add("Мин. возраст",  typeof(int));
            dt.Columns.Add("Макс. возраст", typeof(int));
            dt.Columns.Add("Пол",           typeof(string));

            dt.Rows.Add(1, "Юниоры",   14, 17, "Смешанный");
            dt.Rows.Add(2, "Взрослые", 18, 35, "Смешанный");
            dt.Rows.Add(3, "Мастера",  36, 99, "Смешанный");

            dgvCategories.DataSource = dt;
        }

        private void btnSaveClubs_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Изменения клубов сохранены (заглушка).", "Сохранено",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSaveCategories_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Изменения категорий сохранены (заглушка).", "Сохранено",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
