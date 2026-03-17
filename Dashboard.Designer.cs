namespace WinFormsApp23
{
    partial class Dashboard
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
            btn1_regis = new Button();
            btn2_list = new Button();
            SuspendLayout();
            // 
            // btn1_regis
            // 
            btn1_regis.BackColor = SystemColors.ButtonFace;
            btn1_regis.Location = new Point(151, 109);
            btn1_regis.Name = "btn1_regis";
            btn1_regis.Size = new Size(191, 59);
            btn1_regis.TabIndex = 0;
            btn1_regis.Text = "REGISTER STUDENT";
            btn1_regis.UseVisualStyleBackColor = false;
            btn1_regis.Click += btn1_regis_Click;
            // 
            // btn2_list
            // 
            btn2_list.BackColor = SystemColors.ButtonFace;
            btn2_list.Location = new Point(389, 109);
            btn2_list.Name = "btn2_list";
            btn2_list.Size = new Size(215, 59);
            btn2_list.TabIndex = 1;
            btn2_list.Text = "STUDENT LIST";
            btn2_list.UseVisualStyleBackColor = false;
            btn2_list.Click += btn2_list_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(728, 302);
            Controls.Add(btn2_list);
            Controls.Add(btn1_regis);
            Name = "Dashboard";
            Text = "Dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btn1_regis;
        private Button btn2_list;
    }
}