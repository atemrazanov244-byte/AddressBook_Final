namespace AddressBook
{
    partial class LoginForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Метод для поддержки конструктора — не изменяйте
        /// содержимое этого метода вручную.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.cardLogin = new AddressBook.Card();
            this.txtLogin = new AddressBook.InputBox();
            this.txtPassword = new AddressBook.InputBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnLogin = new AddressBook.RoundedButton();
            this.lblHint = new System.Windows.Forms.Label();
            this.cardLogin.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.AutoSize = false;
            this.lblTitle.Location = new System.Drawing.Point(0, 134);
            this.lblTitle.Size = new System.Drawing.Size(420, 44);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(29, 29, 31);
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Text = "Адресная книга";
            this.lblTitle.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.AutoSize = false;
            this.lblSubtitle.Location = new System.Drawing.Point(0, 180);
            this.lblSubtitle.Size = new System.Drawing.Size(420, 28);
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSubtitle.Text = "Войдите, чтобы продолжить";
            this.lblSubtitle.TabIndex = 1;
            // 
            // cardLogin
            // 
            this.cardLogin.Name = "cardLogin";
            this.cardLogin.Location = new System.Drawing.Point(32, 226);
            this.cardLogin.Size = new System.Drawing.Size(356, 208);
            this.cardLogin.TabIndex = 2;
            this.cardLogin.Controls.Add(this.txtLogin);
            this.cardLogin.Controls.Add(this.txtPassword);
            this.cardLogin.Controls.Add(this.lblError);
            this.cardLogin.Controls.Add(this.btnLogin);
            // 
            // txtLogin
            // 
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Location = new System.Drawing.Point(20, 20);
            this.txtLogin.Size = new System.Drawing.Size(316, 40);
            this.txtLogin.PlaceholderText = "Логин";
            this.txtLogin.TabIndex = 0;
            // 
            // txtPassword
            // 
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Location = new System.Drawing.Point(20, 70);
            this.txtPassword.Size = new System.Drawing.Size(316, 40);
            this.txtPassword.PlaceholderText = "Пароль";
            this.txtPassword.Password = true;
            this.txtPassword.TabIndex = 1;
            // 
            // lblError
            // 
            this.lblError.Name = "lblError";
            this.lblError.AutoSize = false;
            this.lblError.Location = new System.Drawing.Point(20, 118);
            this.lblError.Size = new System.Drawing.Size(316, 20);
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(255, 59, 48);
            this.lblError.BackColor = System.Drawing.Color.White;
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblError.Text = "";
            this.lblError.TabIndex = 2;
            // 
            // btnLogin
            // 
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Location = new System.Drawing.Point(20, 148);
            this.btnLogin.Size = new System.Drawing.Size(316, 42);
            this.btnLogin.Kind = AddressBook.ButtonKind.Primary;
            this.btnLogin.Text = "Войти";
            this.btnLogin.TabIndex = 3;
            // 
            // lblHint
            // 
            this.lblHint.Name = "lblHint";
            this.lblHint.AutoSize = false;
            this.lblHint.Location = new System.Drawing.Point(0, 450);
            this.lblHint.Size = new System.Drawing.Size(420, 24);
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblHint.BackColor = System.Drawing.Color.Transparent;
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHint.Text = "Демо-доступ: admin / admin123  или  user / user123";
            this.lblHint.TabIndex = 3;
            // 
            // LoginForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AcceptButton = this.btnLogin;
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 247);
            this.ClientSize = new System.Drawing.Size(420, 500);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Адресная книга";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.cardLogin);
            this.Controls.Add(this.lblHint);
            this.Name = "LoginForm";
            this.cardLogin.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private AddressBook.Card cardLogin;
        private AddressBook.InputBox txtLogin;
        private AddressBook.InputBox txtPassword;
        private System.Windows.Forms.Label lblError;
        private AddressBook.RoundedButton btnLogin;
        private System.Windows.Forms.Label lblHint;
    }
}
