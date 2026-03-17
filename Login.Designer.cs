namespace WinFormsApp23
{
    partial class Login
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
            lblusern = new Label();
            lblpass = new Label();
            txtUser = new TextBox();
            txtpass = new TextBox();
            btnlogin = new Button();
            SuspendLayout();
            // 
            // lblusern
            // 
            lblusern.AutoSize = true;
            lblusern.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblusern.Location = new Point(61, 66);
            lblusern.Name = "lblusern";
            lblusern.Size = new Size(85, 17);
            lblusern.TabIndex = 0;
            lblusern.Text = "USERNAME: ";
            lblusern.Click += label1_Click;
            // 
            // lblpass
            // 
            lblpass.AutoSize = true;
            lblpass.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblpass.Location = new Point(61, 122);
            lblpass.Name = "lblpass";
            lblpass.Size = new Size(83, 17);
            lblpass.TabIndex = 1;
            lblpass.Text = "PASSWORD:";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(152, 60);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(184, 23);
            txtUser.TabIndex = 3;
            // 
            // txtpass
            // 
            txtpass.Location = new Point(152, 116);
            txtpass.Name = "txtpass";
            txtpass.PasswordChar = '*';
            txtpass.Size = new Size(184, 23);
            txtpass.TabIndex = 4;
            // 
            // btnlogin
            // 
            btnlogin.BackColor = SystemColors.ButtonFace;
            btnlogin.Location = new Point(188, 161);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(103, 35);
            btnlogin.TabIndex = 5;
            btnlogin.Text = "LOG IN";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += btnlogin_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(448, 261);
            Controls.Add(btnlogin);
            Controls.Add(txtpass);
            Controls.Add(txtUser);
            Controls.Add(lblpass);
            Controls.Add(lblusern);
            Name = "Login";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblusern;
        private Label lblpass;
        private TextBox txtUser;
        private TextBox txtpass;
        private Button btnlogin;
    }
}