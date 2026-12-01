namespace AddressBook
{
    partial class ContactEditForm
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
            this.lblLast = new System.Windows.Forms.Label();
            this.txtLast = new AddressBook.InputBox();
            this.lblFirst = new System.Windows.Forms.Label();
            this.txtFirst = new AddressBook.InputBox();
            this.lblMiddle = new System.Windows.Forms.Label();
            this.txtMiddle = new AddressBook.InputBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new AddressBook.InputBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new AddressBook.InputBox();
            this.lblGroup = new System.Windows.Forms.Label();
            this.ddGroup = new AddressBook.DropdownBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.txtCity = new AddressBook.InputBox();
            this.lblStreet = new System.Windows.Forms.Label();
            this.txtStreet = new AddressBook.InputBox();
            this.lblHouse = new System.Windows.Forms.Label();
            this.txtHouse = new AddressBook.InputBox();
            this.lblApt = new System.Windows.Forms.Label();
            this.txtApt = new AddressBook.InputBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new AddressBook.InputBox();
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
            this.lblTitle.Size = new System.Drawing.Size(552, 44);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(29, 29, 31);
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Text = "Контакт";
            this.lblTitle.TabIndex = 0;
            // 
            // cardFields
            // 
            this.cardFields.Name = "cardFields";
            this.cardFields.Location = new System.Drawing.Point(24, 76);
            this.cardFields.Size = new System.Drawing.Size(552, 496);
            this.cardFields.TabIndex = 1;
            this.cardFields.Controls.Add(this.lblLast);
            this.cardFields.Controls.Add(this.txtLast);
            this.cardFields.Controls.Add(this.lblFirst);
            this.cardFields.Controls.Add(this.txtFirst);
            this.cardFields.Controls.Add(this.lblMiddle);
            this.cardFields.Controls.Add(this.txtMiddle);
            this.cardFields.Controls.Add(this.lblPhone);
            this.cardFields.Controls.Add(this.txtPhone);
            this.cardFields.Controls.Add(this.lblEmail);
            this.cardFields.Controls.Add(this.txtEmail);
            this.cardFields.Controls.Add(this.lblGroup);
            this.cardFields.Controls.Add(this.ddGroup);
            this.cardFields.Controls.Add(this.lblCity);
            this.cardFields.Controls.Add(this.txtCity);
            this.cardFields.Controls.Add(this.lblStreet);
            this.cardFields.Controls.Add(this.txtStreet);
            this.cardFields.Controls.Add(this.lblHouse);
            this.cardFields.Controls.Add(this.txtHouse);
            this.cardFields.Controls.Add(this.lblApt);
            this.cardFields.Controls.Add(this.txtApt);
            this.cardFields.Controls.Add(this.lblNotes);
            this.cardFields.Controls.Add(this.txtNotes);
            // 
            // lblLast
            // 
            this.lblLast.Name = "lblLast";
            this.lblLast.AutoSize = true;
            this.lblLast.Location = new System.Drawing.Point(20, 18);
            this.lblLast.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLast.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblLast.BackColor = System.Drawing.Color.Transparent;
            this.lblLast.Text = "Фамилия *";
            this.lblLast.TabIndex = 0;
            // 
            // txtLast
            // 
            this.txtLast.Name = "txtLast";
            this.txtLast.Location = new System.Drawing.Point(20, 38);
            this.txtLast.Size = new System.Drawing.Size(246, 38);
            this.txtLast.MaxLength = 60;
            this.txtLast.TabIndex = 1;
            // 
            // lblFirst
            // 
            this.lblFirst.Name = "lblFirst";
            this.lblFirst.AutoSize = true;
            this.lblFirst.Location = new System.Drawing.Point(286, 18);
            this.lblFirst.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFirst.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblFirst.BackColor = System.Drawing.Color.Transparent;
            this.lblFirst.Text = "Имя *";
            this.lblFirst.TabIndex = 2;
            // 
            // txtFirst
            // 
            this.txtFirst.Name = "txtFirst";
            this.txtFirst.Location = new System.Drawing.Point(286, 38);
            this.txtFirst.Size = new System.Drawing.Size(246, 38);
            this.txtFirst.MaxLength = 60;
            this.txtFirst.TabIndex = 3;
            // 
            // lblMiddle
            // 
            this.lblMiddle.Name = "lblMiddle";
            this.lblMiddle.AutoSize = true;
            this.lblMiddle.Location = new System.Drawing.Point(20, 90);
            this.lblMiddle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMiddle.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblMiddle.BackColor = System.Drawing.Color.Transparent;
            this.lblMiddle.Text = "Отчество";
            this.lblMiddle.TabIndex = 4;
            // 
            // txtMiddle
            // 
            this.txtMiddle.Name = "txtMiddle";
            this.txtMiddle.Location = new System.Drawing.Point(20, 110);
            this.txtMiddle.Size = new System.Drawing.Size(246, 38);
            this.txtMiddle.MaxLength = 60;
            this.txtMiddle.TabIndex = 5;
            // 
            // lblPhone
            // 
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(286, 90);
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblPhone.BackColor = System.Drawing.Color.Transparent;
            this.lblPhone.Text = "Телефон";
            this.lblPhone.TabIndex = 6;
            // 
            // txtPhone
            // 
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Location = new System.Drawing.Point(286, 110);
            this.txtPhone.Size = new System.Drawing.Size(246, 38);
            this.txtPhone.MaxLength = 20;
            this.txtPhone.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(20, 162);
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Text = "Email";
            this.lblEmail.TabIndex = 8;
            // 
            // txtEmail
            // 
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Location = new System.Drawing.Point(20, 182);
            this.txtEmail.Size = new System.Drawing.Size(246, 38);
            this.txtEmail.MaxLength = 80;
            this.txtEmail.TabIndex = 9;
            // 
            // lblGroup
            // 
            this.lblGroup.Name = "lblGroup";
            this.lblGroup.AutoSize = true;
            this.lblGroup.Location = new System.Drawing.Point(286, 162);
            this.lblGroup.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGroup.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblGroup.BackColor = System.Drawing.Color.Transparent;
            this.lblGroup.Text = "Группа";
            this.lblGroup.TabIndex = 10;
            // 
            // ddGroup
            // 
            this.ddGroup.Name = "ddGroup";
            this.ddGroup.Location = new System.Drawing.Point(286, 182);
            this.ddGroup.Size = new System.Drawing.Size(246, 38);
            this.ddGroup.PlaceholderText = "Без группы";
            this.ddGroup.TabIndex = 11;
            // 
            // lblCity
            // 
            this.lblCity.Name = "lblCity";
            this.lblCity.AutoSize = true;
            this.lblCity.Location = new System.Drawing.Point(20, 234);
            this.lblCity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCity.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblCity.BackColor = System.Drawing.Color.Transparent;
            this.lblCity.Text = "Город";
            this.lblCity.TabIndex = 12;
            // 
            // txtCity
            // 
            this.txtCity.Name = "txtCity";
            this.txtCity.Location = new System.Drawing.Point(20, 254);
            this.txtCity.Size = new System.Drawing.Size(246, 38);
            this.txtCity.MaxLength = 60;
            this.txtCity.TabIndex = 13;
            // 
            // lblStreet
            // 
            this.lblStreet.Name = "lblStreet";
            this.lblStreet.AutoSize = true;
            this.lblStreet.Location = new System.Drawing.Point(286, 234);
            this.lblStreet.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStreet.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblStreet.BackColor = System.Drawing.Color.Transparent;
            this.lblStreet.Text = "Улица";
            this.lblStreet.TabIndex = 14;
            // 
            // txtStreet
            // 
            this.txtStreet.Name = "txtStreet";
            this.txtStreet.Location = new System.Drawing.Point(286, 254);
            this.txtStreet.Size = new System.Drawing.Size(246, 38);
            this.txtStreet.MaxLength = 80;
            this.txtStreet.TabIndex = 15;
            // 
            // lblHouse
            // 
            this.lblHouse.Name = "lblHouse";
            this.lblHouse.AutoSize = true;
            this.lblHouse.Location = new System.Drawing.Point(20, 306);
            this.lblHouse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHouse.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblHouse.BackColor = System.Drawing.Color.Transparent;
            this.lblHouse.Text = "Дом";
            this.lblHouse.TabIndex = 16;
            // 
            // txtHouse
            // 
            this.txtHouse.Name = "txtHouse";
            this.txtHouse.Location = new System.Drawing.Point(20, 326);
            this.txtHouse.Size = new System.Drawing.Size(246, 38);
            this.txtHouse.MaxLength = 10;
            this.txtHouse.TabIndex = 17;
            // 
            // lblApt
            // 
            this.lblApt.Name = "lblApt";
            this.lblApt.AutoSize = true;
            this.lblApt.Location = new System.Drawing.Point(286, 306);
            this.lblApt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblApt.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblApt.BackColor = System.Drawing.Color.Transparent;
            this.lblApt.Text = "Квартира";
            this.lblApt.TabIndex = 18;
            // 
            // txtApt
            // 
            this.txtApt.Name = "txtApt";
            this.txtApt.Location = new System.Drawing.Point(286, 326);
            this.txtApt.Size = new System.Drawing.Size(246, 38);
            this.txtApt.MaxLength = 10;
            this.txtApt.TabIndex = 19;
            // 
            // lblNotes
            // 
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(20, 378);
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblNotes.BackColor = System.Drawing.Color.Transparent;
            this.lblNotes.Text = "Заметки";
            this.lblNotes.TabIndex = 20;
            // 
            // txtNotes
            // 
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Location = new System.Drawing.Point(20, 398);
            this.txtNotes.Size = new System.Drawing.Size(512, 80);
            this.txtNotes.MaxLength = 500;
            this.txtNotes.Multiline = true;
            this.txtNotes.TabIndex = 21;
            // 
            // lblError
            // 
            this.lblError.Name = "lblError";
            this.lblError.AutoSize = false;
            this.lblError.Location = new System.Drawing.Point(24, 580);
            this.lblError.Size = new System.Drawing.Size(552, 22);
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
            this.btnSave.Location = new System.Drawing.Point(446, 608);
            this.btnSave.Size = new System.Drawing.Size(130, 42);
            this.btnSave.Kind = AddressBook.ButtonKind.Primary;
            this.btnSave.Text = "Сохранить";
            this.btnSave.TabIndex = 3;
            // 
            // btnCancel
            // 
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Location = new System.Drawing.Point(306, 608);
            this.btnCancel.Size = new System.Drawing.Size(130, 42);
            this.btnCancel.Kind = AddressBook.ButtonKind.Secondary;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.TabIndex = 4;
            // 
            // ContactEditForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AcceptButton = this.btnSave;
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 247);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(600, 664);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Контакт";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.cardFields);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Name = "ContactEditForm";
            this.cardFields.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private AddressBook.Card cardFields;
        private System.Windows.Forms.Label lblLast;
        private AddressBook.InputBox txtLast;
        private System.Windows.Forms.Label lblFirst;
        private AddressBook.InputBox txtFirst;
        private System.Windows.Forms.Label lblMiddle;
        private AddressBook.InputBox txtMiddle;
        private System.Windows.Forms.Label lblPhone;
        private AddressBook.InputBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private AddressBook.InputBox txtEmail;
        private System.Windows.Forms.Label lblGroup;
        private AddressBook.DropdownBox ddGroup;
        private System.Windows.Forms.Label lblCity;
        private AddressBook.InputBox txtCity;
        private System.Windows.Forms.Label lblStreet;
        private AddressBook.InputBox txtStreet;
        private System.Windows.Forms.Label lblHouse;
        private AddressBook.InputBox txtHouse;
        private System.Windows.Forms.Label lblApt;
        private AddressBook.InputBox txtApt;
        private System.Windows.Forms.Label lblNotes;
        private AddressBook.InputBox txtNotes;
        private System.Windows.Forms.Label lblError;
        private AddressBook.RoundedButton btnSave;
        private AddressBook.RoundedButton btnCancel;
    }
}
