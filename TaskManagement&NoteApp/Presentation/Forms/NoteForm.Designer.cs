namespace TaskManagement_NoteApp.Forms
{
    partial class NoteForm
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
            lblTask = new Label();
            dgvNotes = new DataGridView();
            btnAddNote = new Button();
            btnEditNote = new Button();
            btnDeleteNote = new Button();
            label1 = new Label();
            txtNote = new TextBox();
            btnBack = new Button();
            label2 = new Label();
            lblTaskTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvNotes).BeginInit();
            SuspendLayout();
            // 
            // lblTask
            // 
            lblTask.AutoSize = true;
            lblTask.Location = new Point(20, 20);
            lblTask.Name = "lblTask";
            lblTask.Size = new Size(59, 15);
            lblTask.TabIndex = 0;
            lblTask.Text = "Task Title:";
            // 
            // dgvNotes
            // 
            dgvNotes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNotes.Location = new Point(20, 60);
            dgvNotes.Name = "dgvNotes";
            dgvNotes.RowHeadersWidth = 51;
            dgvNotes.Size = new Size(580, 200);
            dgvNotes.TabIndex = 2;
            dgvNotes.CellClick += dgvNotes_CellClick;
            // 
            // btnAddNote
            // 
            btnAddNote.BackColor = Color.LightGreen;
            btnAddNote.Location = new Point(35, 396);
            btnAddNote.Name = "btnAddNote";
            btnAddNote.Size = new Size(90, 30);
            btnAddNote.TabIndex = 3;
            btnAddNote.Text = "Add Note";
            btnAddNote.UseVisualStyleBackColor = false;
            btnAddNote.Click += btnAddNote_Click;
            // 
            // btnEditNote
            // 
            btnEditNote.BackColor = Color.Moccasin;
            btnEditNote.Location = new Point(160, 396);
            btnEditNote.Name = "btnEditNote";
            btnEditNote.Size = new Size(90, 30);
            btnEditNote.TabIndex = 4;
            btnEditNote.Text = "Edit Note";
            btnEditNote.UseVisualStyleBackColor = false;
            btnEditNote.Click += btnEditNote_Click;
            // 
            // btnDeleteNote
            // 
            btnDeleteNote.BackColor = Color.OrangeRed;
            btnDeleteNote.Location = new Point(279, 396);
            btnDeleteNote.Name = "btnDeleteNote";
            btnDeleteNote.Size = new Size(100, 30);
            btnDeleteNote.TabIndex = 5;
            btnDeleteNote.Text = "Delete Note";
            btnDeleteNote.UseVisualStyleBackColor = false;
            btnDeleteNote.Click += btnDeleteNote_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(20, 290);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 6;
            label1.Text = "Note Content :";
            // 
            // txtNote
            // 
            txtNote.Location = new Point(148, 290);
            txtNote.Multiline = true;
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(255, 84);
            txtNote.TabIndex = 7;
            txtNote.TextChanged += txtNote_TextChanged;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(424, 396);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 30);
            btnBack.TabIndex = 8;
            btnBack.Text = "Back To Task";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // label2
            // 
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 0;
            // 
            // lblTaskTitle
            // 
            lblTaskTitle.AutoSize = true;
            lblTaskTitle.Location = new Point(111, 20);
            lblTaskTitle.Name = "lblTaskTitle";
            lblTaskTitle.Size = new Size(38, 15);
            lblTaskTitle.TabIndex = 9;
            lblTaskTitle.Text = "label3";
            // 
            // NoteForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(617, 444);
            Controls.Add(lblTaskTitle);
            Controls.Add(label2);
            Controls.Add(btnBack);
            Controls.Add(txtNote);
            Controls.Add(label1);
            Controls.Add(lblTask);
            Controls.Add(dgvNotes);
            Controls.Add(btnAddNote);
            Controls.Add(btnEditNote);
            Controls.Add(btnDeleteNote);
            Name = "NoteForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Notes";
            Load += NoteForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvNotes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTask;
        private DataGridView dgvNotes;
        private Button btnAddNote;
        private Button btnEditNote;
        private Button btnDeleteNote;
        private Label label1;
        private TextBox txtNote;
        private Button btnBack;
        private Label label2;
        private Label lblTaskTitle;
    }
}
