namespace CompetitionApp
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            lblRole.Text = $"Текущая роль: {AuthService.RoleDisplayName}  ({AuthService.CurrentUser})";
            btnAdmin.Visible = AuthService.CurrentRole == UserRole.Admin;
        }

        private void btnParticipants_Click(object sender, EventArgs e)
        {
            var form = new FormParticipants();
            form.ShowDialog(this);
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            var form = new FormAdmin();
            form.ShowDialog(this);
        }
    }
}
