namespace VPLab1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.EmpLabel = new System.Windows.Forms.Label();
            this.EmpId = new System.Windows.Forms.Label();
            this.EmpName = new System.Windows.Forms.Label();
            this.EmpCNIC = new System.Windows.Forms.Label();
            this.EmpMs = new System.Windows.Forms.Label();
            this.EmpAge = new System.Windows.Forms.Label();
            this.EmpGender = new System.Windows.Forms.Label();
            this.TxtId = new System.Windows.Forms.TextBox();
            this.TxtName = new System.Windows.Forms.TextBox();
            this.TxtCNIC = new System.Windows.Forms.TextBox();
            this.TxtMs = new System.Windows.Forms.TextBox();
            this.TxtAge = new System.Windows.Forms.TextBox();
            this.TxtGender = new System.Windows.Forms.TextBox();
            this.SaveBtn = new System.Windows.Forms.Button();
            this.UpdateBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.SearchBtn = new System.Windows.Forms.Button();
            this.ClearBtn = new System.Windows.Forms.Button();
            this.COSearch = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // EmpLabel
            // 
            this.EmpLabel.AutoSize = true;
            this.EmpLabel.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.EmpLabel.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmpLabel.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.EmpLabel.Location = new System.Drawing.Point(294, 51);
            this.EmpLabel.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.EmpLabel.Name = "EmpLabel";
            this.EmpLabel.Size = new System.Drawing.Size(157, 25);
            this.EmpLabel.TabIndex = 0;
            this.EmpLabel.Text = "Employee Info";
            // 
            // EmpId
            // 
            this.EmpId.AutoSize = true;
            this.EmpId.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmpId.Location = new System.Drawing.Point(89, 139);
            this.EmpId.Name = "EmpId";
            this.EmpId.Size = new System.Drawing.Size(104, 19);
            this.EmpId.TabIndex = 1;
            this.EmpId.Text = "Employee ID";
            // 
            // EmpName
            // 
            this.EmpName.AutoSize = true;
            this.EmpName.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmpName.Location = new System.Drawing.Point(89, 179);
            this.EmpName.Name = "EmpName";
            this.EmpName.Size = new System.Drawing.Size(128, 19);
            this.EmpName.TabIndex = 2;
            this.EmpName.Text = "Employee Name";
            // 
            // EmpCNIC
            // 
            this.EmpCNIC.AutoSize = true;
            this.EmpCNIC.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmpCNIC.Location = new System.Drawing.Point(89, 216);
            this.EmpCNIC.Name = "EmpCNIC";
            this.EmpCNIC.Size = new System.Drawing.Size(128, 19);
            this.EmpCNIC.TabIndex = 3;
            this.EmpCNIC.Text = "Employee CNIC";
            // 
            // EmpMs
            // 
            this.EmpMs.AutoSize = true;
            this.EmpMs.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmpMs.Location = new System.Drawing.Point(89, 257);
            this.EmpMs.Name = "EmpMs";
            this.EmpMs.Size = new System.Drawing.Size(193, 19);
            this.EmpMs.TabIndex = 4;
            this.EmpMs.Text = "Employee Martial Status";
            // 
            // EmpAge
            // 
            this.EmpAge.AutoSize = true;
            this.EmpAge.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmpAge.Location = new System.Drawing.Point(89, 296);
            this.EmpAge.Name = "EmpAge";
            this.EmpAge.Size = new System.Drawing.Size(113, 19);
            this.EmpAge.TabIndex = 5;
            this.EmpAge.Text = "Employee Age";
            // 
            // EmpGender
            // 
            this.EmpGender.AutoSize = true;
            this.EmpGender.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmpGender.Location = new System.Drawing.Point(89, 333);
            this.EmpGender.Name = "EmpGender";
            this.EmpGender.Size = new System.Drawing.Size(142, 19);
            this.EmpGender.TabIndex = 6;
            this.EmpGender.Text = "Employee Gender";
            // 
            // TxtId
            // 
            this.TxtId.Location = new System.Drawing.Point(299, 139);
            this.TxtId.Name = "TxtId";
            this.TxtId.Size = new System.Drawing.Size(221, 22);
            this.TxtId.TabIndex = 7;
            // 
            // TxtName
            // 
            this.TxtName.Location = new System.Drawing.Point(299, 182);
            this.TxtName.Name = "TxtName";
            this.TxtName.Size = new System.Drawing.Size(221, 22);
            this.TxtName.TabIndex = 8;
            // 
            // TxtCNIC
            // 
            this.TxtCNIC.Location = new System.Drawing.Point(299, 216);
            this.TxtCNIC.Name = "TxtCNIC";
            this.TxtCNIC.Size = new System.Drawing.Size(221, 22);
            this.TxtCNIC.TabIndex = 9;
            // 
            // TxtMs
            // 
            this.TxtMs.Location = new System.Drawing.Point(299, 255);
            this.TxtMs.Name = "TxtMs";
            this.TxtMs.Size = new System.Drawing.Size(221, 22);
            this.TxtMs.TabIndex = 10;
            // 
            // TxtAge
            // 
            this.TxtAge.Location = new System.Drawing.Point(299, 290);
            this.TxtAge.Name = "TxtAge";
            this.TxtAge.Size = new System.Drawing.Size(221, 22);
            this.TxtAge.TabIndex = 11;
            // 
            // TxtGender
            // 
            this.TxtGender.Location = new System.Drawing.Point(299, 327);
            this.TxtGender.Name = "TxtGender";
            this.TxtGender.Size = new System.Drawing.Size(221, 22);
            this.TxtGender.TabIndex = 12;
            // 
            // SaveBtn
            // 
            this.SaveBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SaveBtn.Location = new System.Drawing.Point(580, 268);
            this.SaveBtn.Name = "SaveBtn";
            this.SaveBtn.Size = new System.Drawing.Size(104, 44);
            this.SaveBtn.TabIndex = 13;
            this.SaveBtn.Text = "Save";
            this.SaveBtn.UseVisualStyleBackColor = true;
            this.SaveBtn.Click += new System.EventHandler(this.SaveBtn_Click);
            // 
            // UpdateBtn
            // 
            this.UpdateBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateBtn.Location = new System.Drawing.Point(580, 225);
            this.UpdateBtn.Name = "UpdateBtn";
            this.UpdateBtn.Size = new System.Drawing.Size(104, 37);
            this.UpdateBtn.TabIndex = 14;
            this.UpdateBtn.Text = "Update";
            this.UpdateBtn.UseVisualStyleBackColor = true;
            this.UpdateBtn.Click += new System.EventHandler(this.UpdateBtn_Click);
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteBtn.Location = new System.Drawing.Point(580, 182);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Size = new System.Drawing.Size(104, 37);
            this.DeleteBtn.TabIndex = 15;
            this.DeleteBtn.Text = "Delete";
            this.DeleteBtn.UseVisualStyleBackColor = true;
            this.DeleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click);
            // 
            // SearchBtn
            // 
            this.SearchBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchBtn.Location = new System.Drawing.Point(580, 135);
            this.SearchBtn.Name = "SearchBtn";
            this.SearchBtn.Size = new System.Drawing.Size(104, 41);
            this.SearchBtn.TabIndex = 16;
            this.SearchBtn.Text = "CLSearch";
            this.SearchBtn.UseVisualStyleBackColor = true;
            this.SearchBtn.Click += new System.EventHandler(this.SearchBtn_Click);
            // 
            // ClearBtn
            // 
            this.ClearBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClearBtn.Location = new System.Drawing.Point(580, 319);
            this.ClearBtn.Name = "ClearBtn";
            this.ClearBtn.Size = new System.Drawing.Size(104, 33);
            this.ClearBtn.TabIndex = 17;
            this.ClearBtn.Text = "Clear";
            this.ClearBtn.UseVisualStyleBackColor = true;
            this.ClearBtn.Click += new System.EventHandler(this.ClearBtn_Click);
            // 
            // COSearch
            // 
            this.COSearch.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.COSearch.Location = new System.Drawing.Point(703, 135);
            this.COSearch.Name = "COSearch";
            this.COSearch.Size = new System.Drawing.Size(118, 41);
            this.COSearch.TabIndex = 18;
            this.COSearch.Text = "COSearch";
            this.COSearch.UseVisualStyleBackColor = true;
            this.COSearch.Click += new System.EventHandler(this.COSearch_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(919, 532);
            this.Controls.Add(this.COSearch);
            this.Controls.Add(this.ClearBtn);
            this.Controls.Add(this.SearchBtn);
            this.Controls.Add(this.DeleteBtn);
            this.Controls.Add(this.UpdateBtn);
            this.Controls.Add(this.SaveBtn);
            this.Controls.Add(this.TxtGender);
            this.Controls.Add(this.TxtAge);
            this.Controls.Add(this.TxtMs);
            this.Controls.Add(this.TxtCNIC);
            this.Controls.Add(this.TxtName);
            this.Controls.Add(this.TxtId);
            this.Controls.Add(this.EmpGender);
            this.Controls.Add(this.EmpAge);
            this.Controls.Add(this.EmpMs);
            this.Controls.Add(this.EmpCNIC);
            this.Controls.Add(this.EmpName);
            this.Controls.Add(this.EmpId);
            this.Controls.Add(this.EmpLabel);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label EmpLabel;
        private System.Windows.Forms.Label EmpId;
        private System.Windows.Forms.Label EmpName;
        private System.Windows.Forms.Label EmpCNIC;
        private System.Windows.Forms.Label EmpMs;
        private System.Windows.Forms.Label EmpAge;
        private System.Windows.Forms.Label EmpGender;
        private System.Windows.Forms.TextBox TxtId;
        private System.Windows.Forms.TextBox TxtName;
        private System.Windows.Forms.TextBox TxtCNIC;
        private System.Windows.Forms.TextBox TxtMs;
        private System.Windows.Forms.TextBox TxtAge;
        private System.Windows.Forms.TextBox TxtGender;
        private System.Windows.Forms.Button SaveBtn;
        private System.Windows.Forms.Button UpdateBtn;
        private System.Windows.Forms.Button DeleteBtn;
        private System.Windows.Forms.Button SearchBtn;
        private System.Windows.Forms.Button ClearBtn;
        private System.Windows.Forms.Button COSearch;
    }
}

