namespace ArraysForm
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstSongs = new ListBox();
            process1 = new System.Diagnostics.Process();
            lblName = new Label();
            txtName = new TextBox();
            lblArtist = new Label();
            textBox2 = new TextBox();
            btnAdd = new Button();
            btnPrev = new Button();
            button3 = new Button();
            lblCurrent = new Label();
            SuspendLayout();
            // 
            // lstSongs
            // 
            lstSongs.FormattingEnabled = true;
            lstSongs.Location = new Point(543, 27);
            lstSongs.Name = "lstSongs";
            lstSongs.Size = new Size(236, 394);
            lstSongs.TabIndex = 0;
            lstSongs.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // process1
            // 
            process1.StartInfo.Domain = "";
            process1.StartInfo.LoadUserProfile = false;
            process1.StartInfo.Password = null;
            process1.StartInfo.StandardErrorEncoding = null;
            process1.StartInfo.StandardInputEncoding = null;
            process1.StartInfo.StandardOutputEncoding = null;
            process1.StartInfo.UseCredentialsForNetworkingOnly = false;
            process1.StartInfo.UserName = "";
            process1.SynchronizingObject = this;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(12, 27);
            lblName.Name = "lblName";
            lblName.Size = new Size(72, 15);
            lblName.TabIndex = 1;
            lblName.Text = "Song Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 56);
            txtName.Name = "txtName";
            txtName.Size = new Size(430, 23);
            txtName.TabIndex = 2;
            // 
            // lblArtist
            // 
            lblArtist.AutoSize = true;
            lblArtist.Location = new Point(12, 95);
            lblArtist.Name = "lblArtist";
            lblArtist.Size = new Size(35, 15);
            lblArtist.TabIndex = 3;
            lblArtist.Text = "Artist";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(12, 126);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(430, 23);
            textBox2.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(453, 91);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnPrev
            // 
            btnPrev.Location = new Point(33, 359);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(75, 23);
            btnPrev.TabIndex = 6;
            btnPrev.Text = "Next";
            btnPrev.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(367, 359);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 7;
            button3.Text = "Prev";
            button3.UseVisualStyleBackColor = true;
            // 
            // lblCurrent
            // 
            lblCurrent.AutoSize = true;
            lblCurrent.Location = new Point(212, 237);
            lblCurrent.Name = "lblCurrent";
            lblCurrent.Size = new Size(77, 15);
            lblCurrent.TabIndex = 8;
            lblCurrent.Text = "Current Song";
            lblCurrent.Click += label3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblCurrent);
            Controls.Add(button3);
            Controls.Add(btnPrev);
            Controls.Add(btnAdd);
            Controls.Add(textBox2);
            Controls.Add(lblArtist);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(lstSongs);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstSongs;
        private System.Diagnostics.Process process1;
        private Button btnPrev;
        private Button btnAdd;
        private TextBox textBox2;
        private Label lblArtist;
        private TextBox txtName;
        private Label lblName;
        private Label lblCurrent;
        private Button button3;
    }
}
