namespace DoublyLinkedList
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
            SongLbl = new Label();
            SongTxtb = new TextBox();
            Artist = new Label();
            CurrentLbl = new Label();
            textBox1 = new TextBox();
            AddBtn = new Button();
            PrevBtn = new Button();
            NextBtn = new Button();
            ListBox = new ListBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // SongLbl
            // 
            SongLbl.AutoSize = true;
            SongLbl.Location = new Point(20, 24);
            SongLbl.Name = "SongLbl";
            SongLbl.Size = new Size(34, 15);
            SongLbl.TabIndex = 0;
            SongLbl.Text = "Song";
            SongLbl.Click += SongLbl_Click;
            // 
            // SongTxtb
            // 
            SongTxtb.Location = new Point(20, 59);
            SongTxtb.Name = "SongTxtb";
            SongTxtb.Size = new Size(395, 23);
            SongTxtb.TabIndex = 1;
            SongTxtb.TextChanged += SongTxtb_TextChanged;
            // 
            // Artist
            // 
            Artist.AutoSize = true;
            Artist.Location = new Point(26, 103);
            Artist.Name = "Artist";
            Artist.Size = new Size(38, 15);
            Artist.TabIndex = 2;
            Artist.Text = "Artist ";
            // 
            // CurrentLbl
            // 
            CurrentLbl.AutoSize = true;
            CurrentLbl.Location = new Point(165, 242);
            CurrentLbl.Name = "CurrentLbl";
            CurrentLbl.Size = new Size(0, 15);
            CurrentLbl.TabIndex = 3;
            CurrentLbl.Click += CurrentLbl_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(26, 131);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(389, 23);
            textBox1.TabIndex = 4;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // AddBtn
            // 
            AddBtn.Location = new Point(26, 180);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(389, 23);
            AddBtn.TabIndex = 5;
            AddBtn.Text = "+";
            AddBtn.UseVisualStyleBackColor = true;
            AddBtn.Click += AddBtn_Click;
            // 
            // PrevBtn
            // 
            PrevBtn.Location = new Point(26, 364);
            PrevBtn.Name = "PrevBtn";
            PrevBtn.Size = new Size(117, 41);
            PrevBtn.TabIndex = 6;
            PrevBtn.Text = "Previous <";
            PrevBtn.UseVisualStyleBackColor = true;
            PrevBtn.Click += PrevBtn_Click;
            // 
            // NextBtn
            // 
            NextBtn.Location = new Point(298, 364);
            NextBtn.Name = "NextBtn";
            NextBtn.Size = new Size(117, 41);
            NextBtn.TabIndex = 7;
            NextBtn.Text = ">Next ";
            NextBtn.UseVisualStyleBackColor = true;
            NextBtn.Click += NextBtn_Click;
            // 
            // ListBox
            // 
            ListBox.FormattingEnabled = true;
            ListBox.Location = new Point(460, 37);
            ListBox.Name = "ListBox";
            ListBox.Size = new Size(314, 319);
            ListBox.TabIndex = 8;
            ListBox.SelectedIndexChanged += ListBox_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.Location = new Point(165, 364);
            button1.Name = "button1";
            button1.Size = new Size(117, 41);
            button1.TabIndex = 9;
            button1.Text = "Play";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(ListBox);
            Controls.Add(NextBtn);
            Controls.Add(PrevBtn);
            Controls.Add(AddBtn);
            Controls.Add(textBox1);
            Controls.Add(CurrentLbl);
            Controls.Add(Artist);
            Controls.Add(SongTxtb);
            Controls.Add(SongLbl);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label SongLbl;
        private TextBox SongTxtb;
        private Label Artist;
        private Label CurrentLbl;
        private TextBox textBox1;
        private Button AddBtn;
        private Button PrevBtn;
        private Button NextBtn;
        private ListBox ListBox;
        private Button button1;
    }
}
