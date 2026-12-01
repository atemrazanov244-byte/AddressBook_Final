namespace AddressBook
{
    partial class UserEditForm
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
            this.cardFields = new AddressBook.Card();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new AddressBook.InputBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new AddressBook.InputBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.ddRole = new AddressBook.DropdownBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnSave = new AddressBook.RoundedButton();
            this.btnCancel = new AddressBook.RoundedButton();
            this.cardFields.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.AutoSize = false;
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Size = new System.Drawing.Size(392, 44);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(29, 29, 31);
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Text = "Новый пользователь";
            this.lblTitle.TabIndex = 0;
            // 
            // cardFields
            // 
            this.cardFields.Name = "cardFields";
            this.cardFields.Location = new System.Drawing.Point(24, 76);
            this.cardFields.Size = new System.Drawing.Size(392, 234);
            this.cardFields.TabIndex = 1;
            this.cardFields.Controls.Add(this.lblLogin);
            this.cardFields.Controls.Add(this.txtLogin);
            this.cardFields.Controls.Add(this.lblPassword);
            this.cardFields.Controls.Add(this.txtPassword);
            this.cardFields.Controls.Add(this.lblRole);
            this.cardFields.Controls.Add(this.ddRole);
            // 
            // lblLogin
            // 
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(20, 18);
            this.lblLogin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblLogin.BackColor = System.Drawing.Color.Transparent;
            this.lblLogin.Text = "Логин";
            this.lblLogin.TabIndex = 0;
            // 
            // txtLogin
            // 
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Location = new System.Drawing.Point(20, 38);
            this.txtLogin.Size = new System.Drawing.Size(352, 38);
            this.txtLogin.PlaceholderText = "Латиница, цифры, . _ -";
            this.txtLogin.MaxLength = 32;
            this.txtLogin.TabIndex = 1;
            // 
            // lblPassword
            // 
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 90);
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Text = "Пароль";
            this.lblPassword.TabIndex = 2;
            // 
            // txtPassword
            // 
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Location = new System.Drawing.Point(20, 110);
            this.txtPassword.Size = new System.Drawing.Size(352, 38);
            this.txtPassword.PlaceholderText = "Минимум 6 символов";
            this.txtPassword.MaxLength = 64;
            this.txtPassword.Password = true;
            this.txtPassword.TabIndex = 3;
            // 
            // lblRole
            // 
            this.lblRole.Name = "lblRole";
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(20, 162);
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblRole.BackColor = System.Drawing.Color.Transparent;
            this.lblRole.Text = "Роль";
            this.lblRole.TabIndex = 4;
            // 
            // ddRole
            // 
            this.ddRole.Name = "ddRole";
            this.ddRole.Location = new System.Drawing.Point(20, 182);
            this.ddRole.Size = new System.Drawing.Size(352, 38);
            this.ddRole.PlaceholderText = "Роль";
            this.ddRole.TabIndex = 5;
            // 
            // lblError
            // 
            this.lblError.Name = "lblError";
            this.lblError.AutoSize = false;
            this.lblError.Location = new System.Drawing.Point(24, 318);
            this.lblError.Size = new System.Drawing.Size(392, 22);
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(255, 59, 48);
            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblError.Text = "";
            this.lblError.TabIndex = 2;
            // 
            // btnSave
            // 
            this.btnSave.Name = "btnSave";
            this.btnSave.Location = new System.Drawing.Point(286, 346);
            this.btnSave.Size = new System.Drawing.Size(130, 42);
            this.btnSave.Kind = AddressBook.ButtonKind.Primary;
            this.btnSave.Text = "Сохранить";
            this.btnSave.TabIndex = 3;
            // 
            // btnCancel
            // 
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Location = new System.Drawing.Point(146, 346);
            this.btnCancel.Size = new System.Drawing.Size(130, 42);
            this.btnCancel.Kind = AddressBook.ButtonKind.Secondary;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.TabIndex = 4;
            // 
            // UserEditForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AcceptButton = this.btnSave;
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 247);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(440, 400);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Новый пользователь";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.cardFields);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Name = "UserEditForm";
            this.cardFields.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private AddressBook.Card cardFields;
        private System.Windows.Forms.Label lblLogin;
        private AddressBook.InputBox txtLogin;
        private System.Windows.Forms.Label lblPassword;
        private AddressBook.InputBox txtPassword;
        private System.Windows.Forms.Label lblRole;
        private AddressBook.DropdownBox ddRole;
        private System.Windows.Forms.Label lblError;
        private AddressBook.RoundedButton btnSave;
        private AddressBook.RoundedButton btnCancel;
    }
}
