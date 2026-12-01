namespace AddressBook
{
    partial class ProfileForm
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
            this.avatar = new AddressBook.Avatar();
            this.lblName = new System.Windows.Forms.Label();
            this.lblGroup = new System.Windows.Forms.Label();
            this.cardInfo = new AddressBook.Card();
            this.capPhone = new System.Windows.Forms.Label();
            this.valPhone = new System.Windows.Forms.Label();
            this.sepPhone = new System.Windows.Forms.Label();
            this.capEmail = new System.Windows.Forms.Label();
            this.valEmail = new System.Windows.Forms.Label();
            this.sepEmail = new System.Windows.Forms.Label();
            this.capAddress = new System.Windows.Forms.Label();
            this.valAddress = new System.Windows.Forms.Label();
            this.sepAddress = new System.Windows.Forms.Label();
            this.capNotes = new System.Windows.Forms.Label();
            this.valNotes = new System.Windows.Forms.Label();
            this.btnPrint = new AddressBook.RoundedButton();
            this.btnClose = new AddressBook.RoundedButton();
            this.cardInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // avatar
            // 
            this.avatar.Name = "avatar";
            this.avatar.Location = new System.Drawing.Point(198, 24);
            this.avatar.Size = new System.Drawing.Size(84, 84);
            this.avatar.Initials = "ФИ";
            this.avatar.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.Name = "lblName";
            this.lblName.AutoSize = false;
            this.lblName.Location = new System.Drawing.Point(24, 118);
            this.lblName.Size = new System.Drawing.Size(432, 36);
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(29, 29, 31);
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblName.Text = "Фамилия Имя Отчество";
            this.lblName.AutoEllipsis = true;
            this.lblName.TabIndex = 1;
            // 
            // lblGroup
            // 
            this.lblGroup.Name = "lblGroup";
            this.lblGroup.AutoSize = false;
            this.lblGroup.Location = new System.Drawing.Point(24, 156);
            this.lblGroup.Size = new System.Drawing.Size(432, 22);
            this.lblGroup.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblGroup.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.lblGroup.BackColor = System.Drawing.Color.Transparent;
            this.lblGroup.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblGroup.Text = "Группа";
            this.lblGroup.TabIndex = 2;
            // 
            // cardInfo
            // 
            this.cardInfo.Name = "cardInfo";
            this.cardInfo.Location = new System.Drawing.Point(24, 196);
            this.cardInfo.Size = new System.Drawing.Size(432, 320);
            this.cardInfo.TabIndex = 3;
            this.cardInfo.Controls.Add(this.capPhone);
            this.cardInfo.Controls.Add(this.valPhone);
            this.cardInfo.Controls.Add(this.sepPhone);
            this.cardInfo.Controls.Add(this.capEmail);
            this.cardInfo.Controls.Add(this.valEmail);
            this.cardInfo.Controls.Add(this.sepEmail);
            this.cardInfo.Controls.Add(this.capAddress);
            this.cardInfo.Controls.Add(this.valAddress);
            this.cardInfo.Controls.Add(this.sepAddress);
            this.cardInfo.Controls.Add(this.capNotes);
            this.cardInfo.Controls.Add(this.valNotes);
            // 
            // capPhone
            // 
            this.capPhone.Name = "capPhone";
            this.capPhone.AutoSize = true;
            this.capPhone.Location = new System.Drawing.Point(20, 16);
            this.capPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.capPhone.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.capPhone.BackColor = System.Drawing.Color.White;
            this.capPhone.Text = "Телефон";
            this.capPhone.TabIndex = 0;
            // 
            // valPhone
            // 
            this.valPhone.Name = "valPhone";
            this.valPhone.AutoSize = false;
            this.valPhone.Location = new System.Drawing.Point(20, 36);
            this.valPhone.Size = new System.Drawing.Size(392, 26);
            this.valPhone.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.valPhone.ForeColor = System.Drawing.Color.FromArgb(29, 29, 31);
            this.valPhone.BackColor = System.Drawing.Color.White;
            this.valPhone.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.valPhone.Text = "+7 (900) 000-00-00";
            this.valPhone.TabIndex = 1;
            // 
            // sepPhone
            // 
            this.sepPhone.Name = "sepPhone";
            this.sepPhone.AutoSize = false;
            this.sepPhone.Location = new System.Drawing.Point(20, 68);
            this.sepPhone.Size = new System.Drawing.Size(392, 1);
            this.sepPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.sepPhone.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.sepPhone.BackColor = System.Drawing.Color.FromArgb(235, 235, 240);
            this.sepPhone.Text = "";
            this.sepPhone.TabIndex = 2;
            // 
            // capEmail
            // 
            this.capEmail.Name = "capEmail";
            this.capEmail.AutoSize = true;
            this.capEmail.Location = new System.Drawing.Point(20, 76);
            this.capEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.capEmail.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.capEmail.BackColor = System.Drawing.Color.White;
            this.capEmail.Text = "Email";
            this.capEmail.TabIndex = 3;
            // 
            // valEmail
            // 
            this.valEmail.Name = "valEmail";
            this.valEmail.AutoSize = false;
            this.valEmail.Location = new System.Drawing.Point(20, 96);
            this.valEmail.Size = new System.Drawing.Size(392, 26);
            this.valEmail.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.valEmail.ForeColor = System.Drawing.Color.FromArgb(29, 29, 31);
            this.valEmail.BackColor = System.Drawing.Color.White;
            this.valEmail.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.valEmail.Text = "name@example.com";
            this.valEmail.TabIndex = 4;
            // 
            // sepEmail
            // 
            this.sepEmail.Name = "sepEmail";
            this.sepEmail.AutoSize = false;
            this.sepEmail.Location = new System.Drawing.Point(20, 128);
            this.sepEmail.Size = new System.Drawing.Size(392, 1);
            this.sepEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.sepEmail.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.sepEmail.BackColor = System.Drawing.Color.FromArgb(235, 235, 240);
            this.sepEmail.Text = "";
            this.sepEmail.TabIndex = 5;
            // 
            // capAddress
            // 
            this.capAddress.Name = "capAddress";
            this.capAddress.AutoSize = true;
            this.capAddress.Location = new System.Drawing.Point(20, 136);
            this.capAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.capAddress.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.capAddress.BackColor = System.Drawing.Color.White;
            this.capAddress.Text = "Адрес";
            this.capAddress.TabIndex = 6;
            // 
            // valAddress
            // 
            this.valAddress.Name = "valAddress";
            this.valAddress.AutoSize = false;
            this.valAddress.Location = new System.Drawing.Point(20, 156);
            this.valAddress.Size = new System.Drawing.Size(392, 46);
            this.valAddress.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.valAddress.ForeColor = System.Drawing.Color.FromArgb(29, 29, 31);
            this.valAddress.BackColor = System.Drawing.Color.White;
            this.valAddress.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.valAddress.Text = "Город, улица, дом, квартира";
            this.valAddress.TabIndex = 7;
            // 
            // sepAddress
            // 
            this.sepAddress.Name = "sepAddress";
            this.sepAddress.AutoSize = false;
            this.sepAddress.Location = new System.Drawing.Point(20, 206);
            this.sepAddress.Size = new System.Drawing.Size(392, 1);
            this.sepAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.sepAddress.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.sepAddress.BackColor = System.Drawing.Color.FromArgb(235, 235, 240);
            this.sepAddress.Text = "";
            this.sepAddress.TabIndex = 8;
            // 
            // capNotes
            // 
            this.capNotes.Name = "capNotes";
            this.capNotes.AutoSize = true;
            this.capNotes.Location = new System.Drawing.Point(20, 214);
            this.capNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.capNotes.ForeColor = System.Drawing.Color.FromArgb(110, 110, 115);
            this.capNotes.BackColor = System.Drawing.Color.White;
            this.capNotes.Text = "Заметки";
            this.capNotes.TabIndex = 9;
            // 
            // valNotes
            // 
            this.valNotes.Name = "valNotes";
            this.valNotes.AutoSize = false;
            this.valNotes.Location = new System.Drawing.Point(20, 234);
            this.valNotes.Size = new System.Drawing.Size(392, 70);
            this.valNotes.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.valNotes.ForeColor = System.Drawing.Color.FromArgb(29, 29, 31);
            this.valNotes.BackColor = System.Drawing.Color.White;
            this.valNotes.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.valNotes.Text = "—";
            this.valNotes.TabIndex = 10;
            // 
            // btnPrint
            // 
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Location = new System.Drawing.Point(180, 536);
            this.btnPrint.Size = new System.Drawing.Size(130, 42);
            this.btnPrint.Kind = AddressBook.ButtonKind.Secondary;
            this.btnPrint.Text = "Распечатать";
            this.btnPrint.TabIndex = 5;
            // 
            // btnClose
            // 
            this.btnClose.Name = "btnClose";
            this.btnClose.Location = new System.Drawing.Point(326, 536);
            this.btnClose.Size = new System.Drawing.Size(130, 42);
            this.btnClose.Kind = AddressBook.ButtonKind.Primary;
            this.btnClose.Text = "Закрыть";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.TabIndex = 4;
            // 
            // ProfileForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AcceptButton = this.btnClose;
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 247);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(480, 604);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Визитка";
            this.Controls.Add(this.avatar);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblGroup);
            this.Controls.Add(this.cardInfo);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnClose);
            this.Name = "ProfileForm";
            this.cardInfo.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private AddressBook.Avatar avatar;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblGroup;
        private AddressBook.Card cardInfo;
        private System.Windows.Forms.Label capPhone;
        private System.Windows.Forms.Label valPhone;
        private System.Windows.Forms.Label sepPhone;
        private System.Windows.Forms.Label capEmail;
        private System.Windows.Forms.Label valEmail;
        private System.Windows.Forms.Label sepEmail;
        private System.Windows.Forms.Label capAddress;
        private System.Windows.Forms.Label valAddress;
        private System.Windows.Forms.Label sepAddress;
        private System.Windows.Forms.Label capNotes;
        private System.Windows.Forms.Label valNotes;
        private AddressBook.RoundedButton btnPrint;
        private AddressBook.RoundedButton btnClose;
    }
}
