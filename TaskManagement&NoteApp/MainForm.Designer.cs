
namespace TaskManagement_NoteApp
{
    partial class MainForm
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
            lblMain = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblHeader = new Label();
            dgvTasks = new DataGridView();
            Title = new DataGridViewTextBoxColumn();
            DueDate = new DataGridViewTextBoxColumn();
            Completed = new DataGridViewTextBoxColumn();
            grpTaskDetails = new GroupBox();
            btnDeleteTask = new Button();
            btnExit = new Button();
            btnEditTask = new Button();
            dtDuedate = new DateTimePicker();
            btnAddTask = new Button();
            btnViewNotes = new Button();
            chkIsCompleted = new CheckBox();
            txtDescription = new TextBox();
            txtTitle = new TextBox();
            lblCompleted = new Label();
            lblDueDate = new Label();
            lblDescription = new Label();
            lblTitle = new Label();
            lblMain.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            grpTaskDetails.SuspendLayout();
            SuspendLayout();
            // 
            // lblMain
            // 
            lblMain.ColumnCount = 1;
            lblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            lblMain.Controls.Add(pnlHeader, 0, 0);
            lblMain.Controls.Add(dgvTasks, 0, 1);
            lblMain.Controls.Add(grpTaskDetails, 0, 3);
            lblMain.Dock = DockStyle.Fill;
            lblMain.Location = new Point(0, 0);
            lblMain.Name = "lblMain";
            lblMain.RowCount = 4;
            lblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            lblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            lblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 200F));
            lblMain.Size = new Size(595, 411);
            lblMain.TabIndex = 0;
            lblMain.Paint += lblMain_Paint;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(3, 3);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(589, 54);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHeader.Location = new Point(156, 6);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(221, 32);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Task Management";
            // 
            // dgvTasks
            // 
            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTasks.Columns.AddRange(new DataGridViewColumn[] { Title, DueDate, Completed });
            dgvTasks.Dock = DockStyle.Fill;
            dgvTasks.Location = new Point(3, 63);
            dgvTasks.Name = "dgvTasks";
            dgvTasks.ReadOnly = true;
            dgvTasks.RowHeadersVisible = false;
            dgvTasks.Size = new Size(589, 145);
            dgvTasks.TabIndex = 1;
            dgvTasks.CellClick += dgvTasks_CellClick;
            // 
            // Title
            // 
            Title.HeaderText = "Title";
            Title.Name = "Title";
            Title.ReadOnly = true;
            // 
            // DueDate
            // 
            DueDate.HeaderText = "Due Date";
            DueDate.Name = "DueDate";
            DueDate.ReadOnly = true;
            // 
            // Completed
            // 
            Completed.HeaderText = "Completed";
            Completed.Name = "Completed";
            Completed.ReadOnly = true;
            // 
            // grpTaskDetails
            // 
            grpTaskDetails.Controls.Add(btnDeleteTask);
            grpTaskDetails.Controls.Add(btnExit);
            grpTaskDetails.Controls.Add(btnEditTask);
            grpTaskDetails.Controls.Add(dtDuedate);
            grpTaskDetails.Controls.Add(btnAddTask);
            grpTaskDetails.Controls.Add(btnViewNotes);
            grpTaskDetails.Controls.Add(chkIsCompleted);
            grpTaskDetails.Controls.Add(txtDescription);
            grpTaskDetails.Controls.Add(txtTitle);
            grpTaskDetails.Controls.Add(lblCompleted);
            grpTaskDetails.Controls.Add(lblDueDate);
            grpTaskDetails.Controls.Add(lblDescription);
            grpTaskDetails.Controls.Add(lblTitle);
            grpTaskDetails.Dock = DockStyle.Fill;
            grpTaskDetails.Location = new Point(3, 214);
            grpTaskDetails.Name = "grpTaskDetails";
            grpTaskDetails.Size = new Size(589, 194);
            grpTaskDetails.TabIndex = 3;
            grpTaskDetails.TabStop = false;
            grpTaskDetails.Text = "Task Details";
            // 
            // btnDeleteTask
            // 
            btnDeleteTask.BackColor = Color.OrangeRed;
            btnDeleteTask.ForeColor = SystemColors.ControlText;
            btnDeleteTask.Location = new Point(505, 125);
            btnDeleteTask.Name = "btnDeleteTask";
            btnDeleteTask.Size = new Size(75, 23);
            btnDeleteTask.TabIndex = 3;
            btnDeleteTask.Text = "Delete";
            btnDeleteTask.UseVisualStyleBackColor = false;
            btnDeleteTask.Click += btnDeleteTask_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(326, 162);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 9;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnEditTask
            // 
            btnEditTask.BackColor = Color.Moccasin;
            btnEditTask.Location = new Point(505, 77);
            btnEditTask.Name = "btnEditTask";
            btnEditTask.Size = new Size(75, 23);
            btnEditTask.TabIndex = 2;
            btnEditTask.Text = "Edit";
            btnEditTask.UseVisualStyleBackColor = false;
            btnEditTask.Click += btnEditTask_Click;
            // 
            // dtDuedate
            // 
            dtDuedate.Format = DateTimePickerFormat.Short;
            dtDuedate.Location = new Point(132, 119);
            dtDuedate.Name = "dtDuedate";
            dtDuedate.Size = new Size(200, 23);
            dtDuedate.TabIndex = 8;
            // 
            // btnAddTask
            // 
            btnAddTask.BackColor = Color.LightGreen;
            btnAddTask.Location = new Point(505, 35);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(75, 23);
            btnAddTask.TabIndex = 1;
            btnAddTask.Text = "Add Task";
            btnAddTask.UseVisualStyleBackColor = false;
            btnAddTask.Click += btnAddTask_Click_1;
            // 
            // btnViewNotes
            // 
            btnViewNotes.BackColor = Color.DarkGray;
            btnViewNotes.Location = new Point(193, 159);
            btnViewNotes.Name = "btnViewNotes";
            btnViewNotes.Size = new Size(100, 25);
            btnViewNotes.TabIndex = 0;
            btnViewNotes.Text = "View Notes";
            btnViewNotes.UseVisualStyleBackColor = false;
            btnViewNotes.Click += btnViewNotes_Click;
            // 
            // chkIsCompleted
            // 
            chkIsCompleted.AutoSize = true;
            chkIsCompleted.Location = new Point(132, 159);
            chkIsCompleted.Name = "chkIsCompleted";
            chkIsCompleted.Size = new Size(15, 14);
            chkIsCompleted.TabIndex = 7;
            chkIsCompleted.UseVisualStyleBackColor = true;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(132, 53);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(350, 60);
            txtDescription.TabIndex = 5;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(132, 19);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(350, 23);
            txtTitle.TabIndex = 4;
            // 
            // lblCompleted
            // 
            lblCompleted.AutoSize = true;
            lblCompleted.Location = new Point(20, 159);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(69, 15);
            lblCompleted.TabIndex = 3;
            lblCompleted.Text = "Completed:";
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Location = new Point(20, 125);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(58, 15);
            lblDueDate.TabIndex = 2;
            lblDueDate.Text = "Due Date:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(20, 53);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(70, 15);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Description:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(33, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title:";
            // 
            // MainForm
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(595, 411);
            Controls.Add(lblMain);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Task Management & Note App";
            Load += MainForm_Load;
            lblMain.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            grpTaskDetails.ResumeLayout(false);
            grpTaskDetails.PerformLayout();
            ResumeLayout(false);

        }

        #endregion


        private TableLayoutPanel lblMain;
        private Panel pnlHeader;
        private Label lblHeader;
        private Button btnDeleteTask;
        private Button btnEditTask;
        private Button btnAddTask;
        private DataGridView dgvTasks;
        private Button btnViewNotes;
        private GroupBox grpTaskDetails;
        private Label lblTitle;
        private Label lblCompleted;
        private Label lblDueDate;
        private Label lblDescription;
        private TextBox txtTitle;
        private TextBox txtDescription;
        private CheckBox chkIsCompleted;
        private DataGridViewTextBoxColumn Title;
        private DataGridViewTextBoxColumn DueDate;
        private DataGridViewTextBoxColumn Completed;
        private DateTimePicker dtDuedate;
        private Button btnExit;
    }
}