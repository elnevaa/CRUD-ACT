namespace WinFormsApp23
{
    partial class RegisterStudent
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
            lbl = new Label();
            lblfname = new Label();
            lblLname = new Label();
            lblCourse = new Label();
            lblsec = new Label();
            lblAge = new Label();
            cmbcourse = new ComboBox();
            txtfname = new TextBox();
            txtlname = new TextBox();
            txtAge = new TextBox();
            btnSave = new Button();
            cmbsec = new ComboBox();
            SuspendLayout();
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl.Location = new Point(181, 41);
            lbl.Name = "lbl";
            lbl.Size = new Size(224, 17);
            lbl.TabIndex = 0;
            lbl.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lblfname
            // 
            lblfname.AutoSize = true;
            lblfname.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblfname.Location = new Point(55, 96);
            lblfname.Name = "lblfname";
            lblfname.Size = new Size(79, 17);
            lblfname.TabIndex = 1;
            lblfname.Text = "First Name:";
            // 
            // lblLname
            // 
            lblLname.AutoSize = true;
            lblLname.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLname.Location = new Point(55, 148);
            lblLname.Name = "lblLname";
            lblLname.Size = new Size(77, 17);
            lblLname.TabIndex = 2;
            lblLname.Text = "Last Name:";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse.Location = new Point(55, 208);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(54, 17);
            lblCourse.TabIndex = 3;
            lblCourse.Text = "Course:";
            // 
            // lblsec
            // 
            lblsec.AutoSize = true;
            lblsec.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblsec.Location = new Point(55, 264);
            lblsec.Name = "lblsec";
            lblsec.Size = new Size(57, 17);
            lblsec.TabIndex = 4;
            lblsec.Text = "Section:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAge.Location = new Point(55, 321);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(36, 17);
            lblAge.TabIndex = 5;
            lblAge.Text = "Age:";
            // 
            // cmbcourse
            // 
            cmbcourse.FormattingEnabled = true;
            cmbcourse.Items.AddRange(new object[] { "ACT", "BSOA", "HM" });
            cmbcourse.Location = new Point(161, 202);
            cmbcourse.Name = "cmbcourse";
            cmbcourse.Size = new Size(261, 23);
            cmbcourse.TabIndex = 6;
            // 
            // txtfname
            // 
            txtfname.Location = new Point(161, 90);
            txtfname.Name = "txtfname";
            txtfname.Size = new Size(261, 23);
            txtfname.TabIndex = 7;
            // 
            // txtlname
            // 
            txtlname.Location = new Point(161, 142);
            txtlname.Name = "txtlname";
            txtlname.Size = new Size(261, 23);
            txtlname.TabIndex = 8;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(161, 315);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(261, 23);
            txtAge.TabIndex = 10;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.ButtonFace;
            btnSave.Location = new Point(213, 361);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(141, 38);
            btnSave.TabIndex = 25;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // cmbsec
            // 
            cmbsec.FormattingEnabled = true;
            cmbsec.Items.AddRange(new object[] { "1A", "1B", "1C", "1D" });
            cmbsec.Location = new Point(161, 258);
            cmbsec.Name = "cmbsec";
            cmbsec.Size = new Size(261, 23);
            cmbsec.TabIndex = 26;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(498, 450);
            Controls.Add(cmbsec);
            Controls.Add(btnSave);
            Controls.Add(txtAge);
            Controls.Add(txtlname);
            Controls.Add(txtfname);
            Controls.Add(cmbcourse);
            Controls.Add(lblAge);
            Controls.Add(lblsec);
            Controls.Add(lblCourse);
            Controls.Add(lblLname);
            Controls.Add(lblfname);
            Controls.Add(lbl);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl;
        private Label lblfname;
        private Label lblLname;
        private Label lblCourse;
        private Label lblsec;
        private Label lblAge;
        private ComboBox cmbcourse;
        private TextBox txtfname;
        private TextBox txtlname;
        private TextBox txtAge;
        private Button btnSave;
        private ComboBox cmbsec;
    }
}