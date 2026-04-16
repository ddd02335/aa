namespace CompetitionApp
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        private Label  lblRole;
        private Button btnParticipants;
        private Button btnAdmin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblRole         = new Label();
            this.btnParticipants = new Button();
            this.btnAdmin        = new Button();

            this.SuspendLayout();

            this.Text          = "Главное меню";
            this.Size          = new Size(420, 280);
            this.MinimumSize   = new Size(420, 280);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load         += new EventHandler(this.FormMain_Load);

            this.lblRole.Text      = "Текущая роль: ...";
            this.lblRole.Location  = new Point(20, 20);
            this.lblRole.Size      = new Size(370, 30);
            this.lblRole.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            this.lblRole.TextAlign = ContentAlignment.MiddleCenter;
            this.lblRole.Anchor    = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.btnParticipants.Text     = "Список участников";
            this.btnParticipants.Location = new Point(60, 80);
            this.btnParticipants.Size     = new Size(290, 50);
            this.btnParticipants.Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.btnParticipants.Font     = new Font("Segoe UI", 11f);
            this.btnParticipants.TabIndex = 0;
            this.btnParticipants.Click   += new EventHandler(this.btnParticipants_Click);

            this.btnAdmin.Text     = "Панель администратора";
            this.btnAdmin.Location = new Point(60, 148);
            this.btnAdmin.Size     = new Size(290, 50);
            this.btnAdmin.Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.btnAdmin.Font     = new Font("Segoe UI", 11f);
            this.btnAdmin.TabIndex = 1;
            this.btnAdmin.Click   += new EventHandler(this.btnAdmin_Click);

            this.Controls.AddRange(new Control[]
            {
                lblRole,
                btnParticipants,
                btnAdmin
            });

            this.ResumeLayout(false);
        }
    }
}
