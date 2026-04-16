namespace CompetitionApp
{
    partial class FormAdmin
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl   tabControl;
        private TabPage      tabClubs;
        private DataGridView dgvClubs;
        private Button       btnSaveClubs;
        private TabPage      tabCategories;
        private DataGridView dgvCategories;
        private Button       btnSaveCategories;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl        = new TabControl();
            this.tabClubs          = new TabPage();
            this.dgvClubs          = new DataGridView();
            this.btnSaveClubs      = new Button();
            this.tabCategories     = new TabPage();
            this.dgvCategories     = new DataGridView();
            this.btnSaveCategories = new Button();

            this.tabControl.SuspendLayout();
            this.tabClubs.SuspendLayout();
            this.tabCategories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvClubs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.dgvCategories).BeginInit();
            this.SuspendLayout();

            this.Text          = "Панель администратора";
            this.Size          = new Size(900, 580);
            this.MinimumSize   = new Size(700, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Load         += new EventHandler(this.FormAdmin_Load);

            this.tabControl.Dock     = DockStyle.Fill;
            this.tabControl.TabIndex = 0;
            this.tabControl.TabPages.AddRange(new TabPage[] { this.tabClubs, this.tabCategories });

            this.tabClubs.Text    = "Клубы";
            this.tabClubs.Padding = new Padding(6);

            this.dgvClubs.Dock                  = DockStyle.Fill;
            this.dgvClubs.AllowUserToAddRows    = true;
            this.dgvClubs.AllowUserToDeleteRows = true;
            this.dgvClubs.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClubs.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            this.dgvClubs.RowHeadersVisible     = false;
            this.dgvClubs.TabIndex              = 0;

            this.btnSaveClubs.Text     = "Сохранить изменения";
            this.btnSaveClubs.Dock     = DockStyle.Bottom;
            this.btnSaveClubs.Height   = 36;
            this.btnSaveClubs.TabIndex = 1;
            this.btnSaveClubs.Click   += new EventHandler(this.btnSaveClubs_Click);

            this.tabClubs.Controls.Add(this.dgvClubs);
            this.tabClubs.Controls.Add(this.btnSaveClubs);

            this.tabCategories.Text    = "Категории";
            this.tabCategories.Padding = new Padding(6);

            this.dgvCategories.Dock                  = DockStyle.Fill;
            this.dgvCategories.AllowUserToAddRows    = true;
            this.dgvCategories.AllowUserToDeleteRows = true;
            this.dgvCategories.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategories.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategories.RowHeadersVisible     = false;
            this.dgvCategories.TabIndex              = 0;

            this.btnSaveCategories.Text     = "Сохранить изменения";
            this.btnSaveCategories.Dock     = DockStyle.Bottom;
            this.btnSaveCategories.Height   = 36;
            this.btnSaveCategories.TabIndex = 1;
            this.btnSaveCategories.Click   += new EventHandler(this.btnSaveCategories_Click);

            this.tabCategories.Controls.Add(this.dgvCategories);
            this.tabCategories.Controls.Add(this.btnSaveCategories);

            this.Controls.Add(this.tabControl);

            ((System.ComponentModel.ISupportInitialize)this.dgvClubs).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.dgvCategories).EndInit();
            this.tabClubs.ResumeLayout(false);
            this.tabCategories.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
