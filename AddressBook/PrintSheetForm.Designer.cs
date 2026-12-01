namespace AddressBook
{
    partial class PrintSheetForm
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
            this.paper = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.sepTop = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblGroup = new System.Windows.Forms.Label();
            this.sepMid = new System.Windows.Forms.Label();
            this.capPhone = new System.Windows.Forms.Label();
            this.valPhone = new System.Windows.Forms.Label();
            this.capEmail = new System.Windows.Forms.Label();
            this.valEmail = new System.Windows.Forms.Label();
            this.capAddress = new System.Windows.Forms.Label();
            this.valAddress = new System.Windows.Forms.Label();
            this.capNotes = new System.Windows.Forms.Label();
            this.valNotes = new System.Windows.Forms.Label();
            this.sepBottom = new System.Windows.Forms.Label();
            this.lblPrinted = new System.Windows.Forms.Label();
            this.btnClose = new AddressBook.RoundedButton();
            this.paper.SuspendLayout();
            this.SuspendLayout();
            // 
            // paper
            // 
            this.paper.Name = "paper";
            this.paper.Location = new System.Drawing.Point(40, 24);
            this.paper.Size = new System.Drawing.Size(480, 538);
            this.paper.BackColor = System.Drawing.Color.White;
            this.paper.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.paper.TabIndex = 0;
            this.paper.Controls.Add(this.lblHeader);
            this.paper.Controls.Add(this.lblSub);
            this.paper.Controls.Add(this.sepTop);
            this.paper.Controls.Add(this.lblName);
            this.paper.Controls.Add(this.lblGroup);
            this.paper.Controls.Add(this.sepMid);
            this.paper.Controls.Add(this.capPhone);
            this.paper.Controls.Add(this.valPhone);
            this.paper.Controls.Add(this.capEmail);
            this.paper.Controls.Add(this.valEmail);
            this.paper.Controls.Add(this.capAddress);
            this.paper.Controls.Add(this.valAddress);
            this.paper.Controls.Add(this.capNotes);
            this.paper.Controls.Add(this.valNotes);
            this.paper.Controls.Add(this.sepBottom);
            this.paper.Controls.Add(this.lblPrinted);
            // 
            // lblHeader
            // 
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.AutoSize = false;
            this.lblHeader.Location = new System.Drawing.Point(24, 22);
            this.lblHeader.Size = new System.Drawing.Size(432, 28);
            this.lblHeader.Font = new System.Drawing.Font("Courier New", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.lblHeader.BackColor = System.Drawing.Color.White;
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHeader.Text = "АДРЕСНАЯ КНИГА";
            // 
            // lblSub
            // 
            this.lblSub.Name = "lblSub";
            this.lblSub.AutoSize = false;
            this.lblSub.Location = new System.Drawing.Point(24, 50);
            this.lblSub.Size = new System.Drawing.Size(432, 22);
            this.lblSub.Font = new System.Drawing.Font("Courier New", 10F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblSub.BackColor = System.Drawing.Color.White;
            this.lblSub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSub.Text = "Визитка контакта";
            // 
            // sepTop
            // 
            this.sepTop.Name = "sepTop";
            this.sepTop.AutoSize = false;
            this.sepTop.Location = new System.Drawing.Point(24, 82);
            this.sepTop.Size = new System.Drawing.Size(432, 2);
            this.sepTop.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.sepTop.Text = "";
            // 
            // lblName
            // 
            this.lblName.Name = "lblName";
            this.lblName.AutoSize = false;
            this.lblName.Location = new System.Drawing.Point(24, 98);
            this.lblName.Size = new System.Drawing.Size(432, 60);
            this.lblName.Font = new System.Drawing.Font("Courier New", 16F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.lblName.BackColor = System.Drawing.Color.White;
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblName.Text = "Фамилия Имя Отчество";
            this.lblName.AutoEllipsis = true;
            // 
            // lblGroup
            // 
            this.lblGroup.Name = "lblGroup";
            this.lblGroup.AutoSize = false;
            this.lblGroup.Location = new System.Drawing.Point(24, 162);
            this.lblGroup.Size = new System.Drawing.Size(432, 24);
            this.lblGroup.Font = new System.Drawing.Font("Courier New", 11F);
            this.lblGroup.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblGroup.BackColor = System.Drawing.Color.White;
            this.lblGroup.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblGroup.Text = "Группа: —";
            // 
            // sepMid
            // 
            this.sepMid.Name = "sepMid";
            this.sepMid.AutoSize = false;
            this.sepMid.Location = new System.Drawing.Point(24, 196);
            this.sepMid.Size = new System.Drawing.Size(432, 2);
            this.sepMid.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.sepMid.Text = "";
            // 
            // capPhone
            // 
            this.capPhone.Name = "capPhone";
            this.capPhone.AutoSize = false;
            this.capPhone.Location = new System.Drawing.Point(24, 216);
            this.capPhone.Size = new System.Drawing.Size(110, 24);
            this.capPhone.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.capPhone.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.capPhone.BackColor = System.Drawing.Color.White;
            this.capPhone.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.capPhone.Text = "Телефон:";
            // 
            // valPhone
            // 
            this.valPhone.Name = "valPhone";
            this.valPhone.AutoSize = false;
            this.valPhone.Location = new System.Drawing.Point(140, 216);
            this.valPhone.Size = new System.Drawing.Size(316, 28);
            this.valPhone.Font = new System.Drawing.Font("Courier New", 11F);
            this.valPhone.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.valPhone.BackColor = System.Drawing.Color.White;
            this.valPhone.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.valPhone.Text = "+7 (900) 000-00-00";
            // 
            // capEmail
            // 
            this.capEmail.Name = "capEmail";
            this.capEmail.AutoSize = false;
            this.capEmail.Location = new System.Drawing.Point(24, 256);
            this.capEmail.Size = new System.Drawing.Size(110, 24);
            this.capEmail.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.capEmail.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.capEmail.BackColor = System.Drawing.Color.White;
            this.capEmail.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.capEmail.Text = "Email:";
            // 
            // valEmail
            // 
            this.valEmail.Name = "valEmail";
            this.valEmail.AutoSize = false;
            this.valEmail.Location = new System.Drawing.Point(140, 256);
            this.valEmail.Size = new System.Drawing.Size(316, 28);
            this.valEmail.Font = new System.Drawing.Font("Courier New", 11F);
            this.valEmail.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.valEmail.BackColor = System.Drawing.Color.White;
            this.valEmail.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.valEmail.Text = "name@example.com";
            // 
            // capAddress
            // 
            this.capAddress.Name = "capAddress";
            this.capAddress.AutoSize = false;
            this.capAddress.Location = new System.Drawing.Point(24, 296);
            this.capAddress.Size = new System.Drawing.Size(110, 24);
            this.capAddress.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.capAddress.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.capAddress.BackColor = System.Drawing.Color.White;
            this.capAddress.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.capAddress.Text = "Адрес:";
            // 
            // valAddress
            // 
            this.valAddress.Name = "valAddress";
            this.valAddress.AutoSize = false;
            this.valAddress.Location = new System.Drawing.Point(140, 296);
            this.valAddress.Size = new System.Drawing.Size(316, 64);
            this.valAddress.Font = new System.Drawing.Font("Courier New", 11F);
            this.valAddress.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.valAddress.BackColor = System.Drawing.Color.White;
            this.valAddress.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.valAddress.Text = "Город, улица, дом, квартира";
            // 
            // capNotes
            // 
            this.capNotes.Name = "capNotes";
            this.capNotes.AutoSize = false;
            this.capNotes.Location = new System.Drawing.Point(24, 372);
            this.capNotes.Size = new System.Drawing.Size(110, 24);
            this.capNotes.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.capNotes.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.capNotes.BackColor = System.Drawing.Color.White;
            this.capNotes.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.capNotes.Text = "Заметки:";
            // 
            // valNotes
            // 
            this.valNotes.Name = "valNotes";
            this.valNotes.AutoSize = false;
            this.valNotes.Location = new System.Drawing.Point(140, 372);
            this.valNotes.Size = new System.Drawing.Size(316, 100);
            this.valNotes.Font = new System.Drawing.Font("Courier New", 11F);
            this.valNotes.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.valNotes.BackColor = System.Drawing.Color.White;
            this.valNotes.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.valNotes.Text = "—";
            // 
            // sepBottom
            // 
            this.sepBottom.Name = "sepBottom";
            this.sepBottom.AutoSize = false;
            this.sepBottom.Location = new System.Drawing.Point(24, 488);
            this.sepBottom.Size = new System.Drawing.Size(432, 2);
            this.sepBottom.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.sepBottom.Text = "";
            // 
            // lblPrinted
            // 
            this.lblPrinted.Name = "lblPrinted";
            this.lblPrinted.AutoSize = false;
            this.lblPrinted.Location = new System.Drawing.Point(24, 500);
            this.lblPrinted.Size = new System.Drawing.Size(432, 22);
            this.lblPrinted.Font = new System.Drawing.Font("Courier New", 9F);
            this.lblPrinted.ForeColor = System.Drawing.Color.FromArgb(110, 110, 110);
            this.lblPrinted.BackColor = System.Drawing.Color.White;
            this.lblPrinted.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPrinted.Text = "Распечатано: 01.01.2026 00:00";
            // 
            // btnClose
            // 
            this.btnClose.Name = "btnClose";
            this.btnClose.Location = new System.Drawing.Point(390, 582);
            this.btnClose.Size = new System.Drawing.Size(130, 42);
            this.btnClose.Kind = AddressBook.ButtonKind.Primary;
            this.btnClose.Text = "Закрыть";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.TabIndex = 1;
            // 
            // PrintSheetForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AcceptButton = this.btnClose;
            this.BackColor = System.Drawing.Color.FromArgb(225, 225, 230);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(560, 648);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Распечатка";
            this.Controls.Add(this.paper);
            this.Controls.Add(this.btnClose);
            this.Name = "PrintSheetForm";
            this.paper.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel paper;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label sepTop;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblGroup;
        private System.Windows.Forms.Label sepMid;
        private System.Windows.Forms.Label capPhone;
        private System.Windows.Forms.Label valPhone;
        private System.Windows.Forms.Label capEmail;
        private System.Windows.Forms.Label valEmail;
        private System.Windows.Forms.Label capAddress;
        private System.Windows.Forms.Label valAddress;
        private System.Windows.Forms.Label capNotes;
        private System.Windows.Forms.Label valNotes;
        private System.Windows.Forms.Label sepBottom;
        private System.Windows.Forms.Label lblPrinted;
        private AddressBook.RoundedButton btnClose;
    }
}
