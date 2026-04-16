namespace CompetitionApp
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        private Label   lblLogin;
        private TextBox txtLogin;
        private Label   lblPassword;
        private TextBox txtPassword;
        private Button  btnLogin;
        private Button  btnGuest;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblLogin    = new Label();
            this.txtLogin    = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.btnLogin    = new Button();
            this.btnGuest    = new Button();

            this.SuspendLayout();

            this.Text            = "Авторизация — Система соревнований";
            this.Size            = new Size(380, 260);
            this.MinimumSize     = new Size(380, 260);
            this.MaximumSize     = new Size(380, 260);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;

            this.lblLogin.Text      = "Логин:";
            this.lblLogin.Location  = new Point(30, 30);
            this.lblLogin.Size      = new Size(60, 20);
            this.lblLogin.TextAlign = ContentAlignment.MiddleLeft;

            this.txtLogin.Location = new Point(100, 28);
            this.txtLogin.Size     = new Size(240, 24);
            this.txtLogin.Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtLogin.TabIndex = 0;

            this.lblPassword.Text      = "Пароль:";
            this.lblPassword.Location  = new Point(30, 70);
            this.lblPassword.Size      = new Size(60, 20);
            this.lblPassword.TextAlign = ContentAlignment.MiddleLeft;

            this.txtPassword.Location     = new Point(100, 68);
            this.txtPassword.Size         = new Size(240, 24);
            this.txtPassword.Anchor       = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.TabIndex     = 1;
            this.txtPassword.KeyDown     += new KeyEventHandler(this.txtPassword_KeyDown);

            this.btnLogin.Text     = "Войти";
            this.btnLogin.Location = new Point(100, 120);
            this.btnLogin.Size     = new Size(110, 36);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Click   += new EventHandler(this.btnLogin_Click);

            this.btnGuest.Text     = "Войти как гость";
            this.btnGuest.Location = new Point(220, 120);
            this.btnGuest.Size     = new Size(120, 36);
            this.btnGuest.TabIndex = 3;
            this.btnGuest.Click   += new EventHandler(this.btnGuest_Click);

            this.Controls.AddRange(new Control[]
            {
                lblLogin, txtLogin,
                lblPassword, txtPassword,
                btnLogin, btnGuest
            });

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
