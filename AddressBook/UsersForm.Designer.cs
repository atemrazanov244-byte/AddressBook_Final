namespace AddressBook
{
    partial class UsersForm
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
            this.cardUsers = new AddressBook.Card();
            this.grid = new System.Windows.Forms.DataGridView();
            this.btnAdd = new AddressBook.RoundedButton();
            this.btnPassword = new AddressBook.RoundedButton();
            this.btnRole = new AddressBook.RoundedButton();
            this.btnDelete = new AddressBook.RoundedButton();
            this.btnClose = new AddressBook.RoundedButton();
            this.colLogin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.cardUsers.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.AutoSize = false;
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Size = new System.Drawing.Size(632, 44);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(29, 29, 31);
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Text = "Пользователи";
            this.lblTitle.TabIndex = 0;
            // 
            // cardUsers
            // 
            this.cardUsers.Name = "cardUsers";
            this.cardUsers.Location = new System.Drawing.Point(24, 76);
            this.cardUsers.Size = new System.Drawing.Size(632, 344);
            this.cardUsers.Padding = new System.Windows.Forms.Padding(10, 10, 10, 10);
            this.cardUsers.TabIndex = 1;
            this.cardUsers.Controls.Add(this.grid);
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.TabIndex = 0;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colLogin, this.colRole });
            // 
            // colLogin
            // 
            this.colLogin.FillWeight = 55F;
            this.colLogin.HeaderText = "ЛОГИН";
            this.colLogin.Name = "colLogin";
            // 
            // colRole
            // 
            this.colRole.FillWeight = 45F;
            this.colRole.HeaderText = "РОЛЬ";
            this.colRole.Name = "colRole";
            // 
            // btnAdd
            // 
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Location = new System.Drawing.Point(24, 440);
            this.btnAdd.Size = new System.Drawing.Size(110, 42);
            this.btnAdd.Kind = AddressBook.ButtonKind.Primary;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.TabIndex = 2;
            // 
            // btnPassword
            // 
            this.btnPassword.Name = "btnPassword";
            this.btnPassword.Location = new System.Drawing.Point(144, 440);
            this.btnPassword.Size = new System.Drawing.Size(100, 42);
            this.btnPassword.Kind = AddressBook.ButtonKind.Secondary;
            this.btnPassword.Text = "Пароль";
            this.btnPassword.TabIndex = 3;
            // 
            // btnRole
            // 
            this.btnRole.Name = "btnRole";
            this.btnRole.Location = new System.Drawing.Point(254, 440);
            this.btnRole.Size = new System.Drawing.Size(140, 42);
            this.btnRole.Kind = AddressBook.ButtonKind.Secondary;
            this.btnRole.Text = "Сменить роль";
            this.btnRole.TabIndex = 4;
            // 
            // btnDelete
            // 
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Location = new System.Drawing.Point(404, 440);
            this.btnDelete.Size = new System.Drawing.Size(100, 42);
            this.btnDelete.Kind = AddressBook.ButtonKind.Danger;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.TabIndex = 5;
            // 
            // btnClose
            // 
            this.btnClose.Name = "btnClose";
            this.btnClose.Location = new System.Drawing.Point(546, 440);
            this.btnClose.Size = new System.Drawing.Size(110, 42);
            this.btnClose.Kind = AddressBook.ButtonKind.Plain;
            this.btnClose.Text = "Закрыть";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.TabIndex = 6;
            // 
            // UsersForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 247);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(680, 520);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Пользователи";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.cardUsers);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnPassword);
            this.Controls.Add(this.btnRole);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClose);
            this.Name = "UsersForm";
            this.cardUsers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private AddressBook.Card cardUsers;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLogin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private AddressBook.RoundedButton btnAdd;
        private AddressBook.RoundedButton btnPassword;
        private AddressBook.RoundedButton btnRole;
        private AddressBook.RoundedButton btnDelete;
        private AddressBook.RoundedButton btnClose;
    }
}
