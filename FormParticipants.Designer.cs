namespace CompetitionApp
{
    partial class FormParticipants
    {
        private System.ComponentModel.IContainer components = null;

        private Panel        pnlTop;
        private Label        lblSearch;
        private TextBox      txtSearch;
        private Button       btnAdd;
        private Button       btnEdit;
        private Button       btnDelete;
        private DataGridView dgvParticipants;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop          = new Panel();
            this.lblSearch       = new Label();
            this.txtSearch       = new TextBox();
            this.btnAdd          = new Button();
            this.btnEdit         = new Button();
            this.btnDelete       = new Button();
            this.dgvParticipants = new DataGridView();

            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvParticipants).BeginInit();
            this.SuspendLayout();

            this.Text          = "Список участников";
            this.Size          = new Size(860, 540);
            this.MinimumSize   = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Load         += new EventHandler(this.FormParticipants_Load);

            this.pnlTop.Dock    = DockStyle.Top;
            this.pnlTop.Height  = 52;
            this.pnlTop.Padding = new Padding(8, 8, 8, 0);

            this.lblSearch.Text      = "Поиск:";
            this.lblSearch.Location  = new Point(8, 14);
            this.lblSearch.Size      = new Size(52, 24);
            this.lblSearch.TextAlign = ContentAlignment.MiddleLeft;

            this.txtSearch.Location        = new Point(64, 11);
            this.txtSearch.Size            = new Size(220, 24);
            this.txtSearch.PlaceholderText = "Фамилия участника...";
            this.txtSearch.TextChanged    += new EventHandler(this.txtSearch_TextChanged);

            this.btnAdd.Text     = "Добавить";
            this.btnAdd.Location = new Point(310, 9);
            this.btnAdd.Size     = new Size(100, 30);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Click   += new EventHandler(this.btnAdd_Click);

            this.btnEdit.Text     = "Изменить";
            this.btnEdit.Location = new Point(418, 9);
            this.btnEdit.Size     = new Size(100, 30);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Click   += new EventHandler(this.btnEdit_Click);

            this.btnDelete.Text     = "Удалить";
            this.btnDelete.Location = new Point(526, 9);
            this.btnDelete.Size     = new Size(100, 30);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Click   += new EventHandler(this.btnDelete_Click);

            this.pnlTop.Controls.AddRange(new Control[]
            {
                lblSearch, txtSearch,
                btnAdd, btnEdit, btnDelete
            });

            this.dgvParticipants.Dock                  = DockStyle.Fill;
            this.dgvParticipants.AllowUserToAddRows    = false;
            this.dgvParticipants.AllowUserToDeleteRows = false;
            this.dgvParticipants.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvParticipants.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            this.dgvParticipants.MultiSelect           = false;
            this.dgvParticipants.RowHeadersVisible     = false;
            this.dgvParticipants.TabIndex              = 3;

            this.Controls.Add(this.dgvParticipants);
            this.Controls.Add(this.pnlTop);

            ((System.ComponentModel.ISupportInitialize)this.dgvParticipants).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
