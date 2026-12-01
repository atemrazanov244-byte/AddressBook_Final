namespace AddressBook
{
    partial class MainForm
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
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnLogout = new AddressBook.RoundedButton();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.txtSearch = new AddressBook.InputBox();
            this.ddGroup = new AddressBook.DropdownBox();
            this.btnProfile = new AddressBook.RoundedButton();
            this.btnAdd = new AddressBook.RoundedButton();
            this.btnEdit = new AddressBook.RoundedButton();
            this.btnDelete = new AddressBook.RoundedButton();
            this.btnUsers = new AddressBook.RoundedButton();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.cardGrid = new AddressBook.Card();
            this.grid = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.layout.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            this.cardGrid.SuspendLayout();
            this.SuspendLayout();
            // 
            // layout
            // 
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.layout.BackColor = System.Drawing.Color.FromArgb(245, 245, 247);
            this.layout.ColumnCount = 1;
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.layout.RowCount = 4;
            this.layout.TabIndex = 0;
            this.layout.Controls.Add(this.pnlHeader, 0, 0);
            this.layout.Controls.Add(this.pnlToolbar, 0, 1);
            this.layout.Controls.Add(this.pnlGrid, 0, 2);
            this.layout.Controls.Add(this.lblStatus, 0, 3);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(245, 245, 247);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblUser);
            this.pnlHeader.Controls.Add(this.btnLogout);
            // 
            // lblTitle
            // 
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.AutoSize = false;
            this.lblTitle.Location = new System.Drawing.Point(28, 14);
            this.lblTitle.Size = new System.Drawing.Size(360, 56);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(29, 29, 31);
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Text = "Контакты";
            this.lblTitle.TabIndex = 0;
            // 
            // lblUser
            // 
            this.lblUser.Name = "lblUser";
            this.lblUser.AutoSize = false;
            this.lblUser.Location = new System.Drawing.Point(770, 20);
            this.lblUser.Size = new System.Drawing.Size(200, 44);
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblUser.Text = "admin\nАдминистратор";
            this.lblUser.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Location = new System.Drawing.Point(982, 22);
            this.btnLogout.Size = new System.Drawing.Size(90, 40);
            this.btnLogout.Kind = AddressBook.ButtonKind.Plain;
            this.btnLogout.Text = "Выйти";
            this.btnLogout.TabIndex = 2;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(245, 245, 247);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlToolbar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.TabIndex = 1;
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Controls.Add(this.ddGroup);
            this.pnlToolbar.Controls.Add(this.btnProfile);
            this.pnlToolbar.Controls.Add(this.btnAdd);
            this.pnlToolbar.Controls.Add(this.btnEdit);
            this.pnlToolbar.Controls.Add(this.btnDelete);
            this.pnlToolbar.Controls.Add(this.btnUsers);
            // 
            // txtSearch
            // 
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Location = new System.Drawing.Point(28, 12);
            this.txtSearch.Size = new System.Drawing.Size(254, 40);
            this.txtSearch.PlaceholderText = "Поиск контактов";
            this.txtSearch.TabIndex = 0;
            // 
            // ddGroup
            // 
            this.ddGroup.Name = "ddGroup";
            this.ddGroup.Location = new System.Drawing.Point(292, 12);
            this.ddGroup.Size = new System.Drawing.Size(180, 40);
            this.ddGroup.PlaceholderText = "Все группы";
            this.ddGroup.TabIndex = 1;
            // 
            // btnProfile
            // 
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Location = new System.Drawing.Point(482, 12);
            this.btnProfile.Size = new System.Drawing.Size(100, 40);
            this.btnProfile.Kind = AddressBook.ButtonKind.Secondary;
            this.btnProfile.Text = "Визитка";
            this.btnProfile.TabIndex = 2;
            // 
            // btnAdd
            // 
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Location = new System.Drawing.Point(592, 12);
            this.btnAdd.Size = new System.Drawing.Size(110, 40);
            this.btnAdd.Kind = AddressBook.ButtonKind.Primary;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.TabIndex = 3;
            // 
            // btnEdit
            // 
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Location = new System.Drawing.Point(712, 12);
            this.btnEdit.Size = new System.Drawing.Size(110, 40);
            this.btnEdit.Kind = AddressBook.ButtonKind.Secondary;
            this.btnEdit.Text = "Изменить";
            this.btnEdit.TabIndex = 4;
            // 
            // btnDelete
            // 
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Location = new System.Drawing.Point(832, 12);
            this.btnDelete.Size = new System.Drawing.Size(100, 40);
            this.btnDelete.Kind = AddressBook.ButtonKind.Danger;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.TabIndex = 5;
            // 
            // btnUsers
            // 
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Location = new System.Drawing.Point(942, 12);
            this.btnUsers.Size = new System.Drawing.Size(130, 40);
            this.btnUsers.Kind = AddressBook.ButtonKind.Plain;
            this.btnUsers.Text = "Пользователи";
            this.btnUsers.TabIndex = 6;
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.FromArgb(245, 245, 247);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(28, 0, 28, 0);
            this.pnlGrid.TabIndex = 2;
            this.pnlGrid.Controls.Add(this.cardGrid);
            // 
            // cardGrid
            // 
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Padding = new System.Windows.Forms.Padding(10, 10, 10, 10);
            this.cardGrid.TabIndex = 0;
            this.cardGrid.Controls.Add(this.grid);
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
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colName, this.colPhone, this.colEmail, this.colAddress, this.colGroup });
            // 
            // colName
            // 
            this.colName.FillWeight = 28F;
            this.colName.HeaderText = "ФИО";
            this.colName.Name = "colName";
            // 
            // colPhone
            // 
            this.colPhone.FillWeight = 17F;
            this.colPhone.HeaderText = "Телефон";
            this.colPhone.Name = "colPhone";
            // 
            // colEmail
            // 
            this.colEmail.FillWeight = 22F;
            this.colEmail.HeaderText = "Email";
            this.colEmail.Name = "colEmail";
            // 
            // colAddress
            // 
            this.colAddress.FillWeight = 24F;
            this.colAddress.HeaderText = "Адрес";
            this.colAddress.Name = "colAddress";
            // 
            // colGroup
            // 
            this.colGroup.FillWeight = 9F;
            this.colGroup.HeaderText = "Группа";
            this.colGroup.Name = "colGroup";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = false;
            this.lblStatus.BackColor = System.Drawing.Color.FromArgb(245, 245, 247);
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(28, 0, 0, 0);
            this.lblStatus.Text = "Контактов: 0";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.TabIndex = 3;
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 247);
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1040, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Адресная книга";
            this.Controls.Add(this.layout);
            this.Name = "MainForm";
            this.layout.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlGrid.ResumeLayout(false);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
        private AddressBook.RoundedButton btnLogout;
        private System.Windows.Forms.Panel pnlToolbar;
        private AddressBook.InputBox txtSearch;
        private AddressBook.DropdownBox ddGroup;
        private AddressBook.RoundedButton btnProfile;
        private AddressBook.RoundedButton btnAdd;
        private AddressBook.RoundedButton btnEdit;
        private AddressBook.RoundedButton btnDelete;
        private AddressBook.RoundedButton btnUsers;
        private System.Windows.Forms.Panel pnlGrid;
        private AddressBook.Card cardGrid;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGroup;
        private System.Windows.Forms.Label lblStatus;
    }
}
