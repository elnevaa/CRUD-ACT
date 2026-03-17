namespace WinFormsApp23
{
    partial class Studentlist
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
            dgv1 = new DataGridView();
            label1 = new Label();
            btnSearch = new Button();
            txtsearch = new TextBox();
            btnrefresh = new Button();
            txtAge = new TextBox();
            txtlname = new TextBox();
            txtfname = new TextBox();
            cmbcourse = new ComboBox();
            lblAge = new Label();
            lblsec = new Label();
            lblCourse = new Label();
            lblLname = new Label();
            lblfname = new Label();
            lbl = new Label();
            lblId = new Label();
            txtid = new TextBox();
            btnSave = new Button();
            btndelte = new Button();
            cmbsec = new ComboBox();
            btnUp = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv1).BeginInit();
            SuspendLayout();
            // 
            // dgv1
            // 
            dgv1.BackgroundColor = Color.DarkGray;
            dgv1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv1.Location = new Point(25, 117);
            dgv1.Name = "dgv1";
            dgv1.Size = new Size(538, 415);
            dgv1.TabIndex = 0;
            dgv1.CellContentClick += dgv1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 21);
            label1.Name = "label1";
            label1.Size = new Size(152, 17);
            label1.TabIndex = 1;
            label1.Text = "STUDENT MASTER LIST";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ButtonFace;
            btnSearch.Location = new Point(336, 60);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(104, 38);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtsearch
            // 
            txtsearch.Location = new Point(25, 69);
            txtsearch.Name = "txtsearch";
            txtsearch.Size = new Size(292, 23);
            txtsearch.TabIndex = 3;
            // 
            // btnrefresh
            // 
            btnrefresh.BackColor = Color.Green;
            btnrefresh.ForeColor = SystemColors.ButtonFace;
            btnrefresh.Location = new Point(459, 60);
            btnrefresh.Name = "btnrefresh";
            btnrefresh.Size = new Size(104, 38);
            btnrefresh.TabIndex = 4;
            btnrefresh.Text = "Refresh";
            btnrefresh.UseVisualStyleBackColor = false;
            btnrefresh.Click += btnrefresh_Click;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(696, 394);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(261, 23);
            txtAge.TabIndex = 21;
            // 
            // txtlname
            // 
            txtlname.Location = new Point(696, 221);
            txtlname.Name = "txtlname";
            txtlname.Size = new Size(261, 23);
            txtlname.TabIndex = 19;
            // 
            // txtfname
            // 
            txtfname.Location = new Point(696, 169);
            txtfname.Name = "txtfname";
            txtfname.Size = new Size(261, 23);
            txtfname.TabIndex = 18;
            // 
            // cmbcourse
            // 
            cmbcourse.FormattingEnabled = true;
            cmbcourse.Items.AddRange(new object[] { "HM", "BSOA", "ACT" });
            cmbcourse.Location = new Point(696, 281);
            cmbcourse.Name = "cmbcourse";
            cmbcourse.Size = new Size(261, 23);
            cmbcourse.TabIndex = 17;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAge.Location = new Point(590, 400);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(36, 17);
            lblAge.TabIndex = 16;
            lblAge.Text = "Age:";
            // 
            // lblsec
            // 
            lblsec.AutoSize = true;
            lblsec.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblsec.Location = new Point(590, 343);
            lblsec.Name = "lblsec";
            lblsec.Size = new Size(57, 17);
            lblsec.TabIndex = 15;
            lblsec.Text = "Section:";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse.Location = new Point(590, 287);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(54, 17);
            lblCourse.TabIndex = 14;
            lblCourse.Text = "Course:";
            // 
            // lblLname
            // 
            lblLname.AutoSize = true;
            lblLname.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLname.Location = new Point(590, 227);
            lblLname.Name = "lblLname";
            lblLname.Size = new Size(77, 17);
            lblLname.TabIndex = 13;
            lblLname.Text = "Last Name:";
            // 
            // lblfname
            // 
            lblfname.AutoSize = true;
            lblfname.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblfname.Location = new Point(590, 175);
            lblfname.Name = "lblfname";
            lblfname.Size = new Size(79, 17);
            lblfname.TabIndex = 12;
            lblfname.Text = "First Name:";
            lblfname.Click += lblfname_Click;
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl.Location = new Point(719, 69);
            lbl.Name = "lbl";
            lbl.Size = new Size(216, 17);
            lbl.TabIndex = 11;
            lbl.Text = "UPDATE STUDENT INFROMATION";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblId.Location = new Point(588, 117);
            lblId.Name = "lblId";
            lblId.Size = new Size(26, 17);
            lblId.TabIndex = 22;
            lblId.Text = "ID:";
            // 
            // txtid
            // 
            txtid.BackColor = SystemColors.InactiveBorder;
            txtid.ForeColor = SystemColors.InactiveCaptionText;
            txtid.Location = new Point(696, 111);
            txtid.Name = "txtid";
            txtid.Size = new Size(261, 23);
            txtid.TabIndex = 23;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.ButtonFace;
            btnSave.Location = new Point(742, 441);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(141, 38);
            btnSave.TabIndex = 24;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btndelte
            // 
            btndelte.BackColor = SystemColors.ButtonFace;
            btndelte.Location = new Point(742, 494);
            btndelte.Name = "btndelte";
            btndelte.Size = new Size(141, 38);
            btndelte.TabIndex = 25;
            btndelte.Text = "DELETE RECORD";
            btndelte.UseVisualStyleBackColor = false;
            btndelte.Click += btndelte_Click;
            // 
            // cmbsec
            // 
            cmbsec.FormattingEnabled = true;
            cmbsec.Items.AddRange(new object[] { "1A", "1B", "1C", "1D" });
            cmbsec.Location = new Point(696, 342);
            cmbsec.Name = "cmbsec";
            cmbsec.Size = new Size(261, 23);
            cmbsec.TabIndex = 26;
            // 
            // btnUp
            // 
          //  btnUp.Location = new Point(742, 552);
           // btnUp.Name = "btnUp";
           // btnUp.Size = new Size(141, 41);
           // btnUp.TabIndex = 27;
           // btnUp.Text = "UPDATE RECORD";
           // btnUp.UseVisualStyleBackColor = true;
           // btnUp.Click += this.btnUp_Click;
            // 
            // Studentlist
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(993, 645);
           // Controls.Add(btnUp);
            Controls.Add(cmbsec);
            Controls.Add(btndelte);
            Controls.Add(btnSave);
            Controls.Add(txtid);
            Controls.Add(lblId);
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
            Controls.Add(btnrefresh);
            Controls.Add(txtsearch);
            Controls.Add(btnSearch);
            Controls.Add(label1);
            Controls.Add(dgv1);
            Name = "Studentlist";
            Text = "Studentlist";
            Load += Studentlist_Load;
            ((System.ComponentModel.ISupportInitialize)dgv1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv1;
        private Label label1;
        private Button btnSearch;
        private TextBox txtsearch;
        private Button btnrefresh;
        private TextBox txtAge;
        private TextBox txtlname;
        private TextBox txtfname;
        private ComboBox cmbcourse;
        private Label lblAge;
        private Label lblsec;
        private Label lblCourse;
        private Label lblLname;
        private Label lblfname;
        private Label lbl;
        private Label lblId;
        private TextBox txtid;
        private Button btnSave;
        private Button btndelte;
        private ComboBox cmbsec;
        private Button btnUp;
     //  private Button btnUp;
    }
}