using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskManagement_NoteApp.Application.Services;
using TaskManagement_NoteApp.Domain.Entities;
using TaskManagement_NoteApp.Forms;
using System.Windows.Forms;

namespace TaskManagement_NoteApp
{
    public partial class MainForm : Form
    {
        private readonly ITaskService _taskService;
        private readonly INoteService _noteService;
        private int? _selectedTaskId = null;


        public MainForm(ITaskService taskService,INoteService noteService)
        {
            InitializeComponent();
            _taskService = taskService;
            _noteService = noteService;
            InitializeDataGridViews();
        }


        private void InitializeDataGridViews()
        {
            dgvTasks.AutoGenerateColumns = false;
            dgvTasks.Columns.Clear();

            DataGridViewTextBoxColumn idColumn = new DataGridViewTextBoxColumn();
            idColumn.Name = "Id";
            idColumn.DataPropertyName = "Id";
            idColumn.Visible = false;
            dgvTasks.Columns.Add(idColumn);

            DataGridViewTextBoxColumn titleColumn = new DataGridViewTextBoxColumn();
            titleColumn.Name = "Title";
            titleColumn.HeaderText = "Title";
            titleColumn.DataPropertyName = "Title";
            dgvTasks.Columns.Add(titleColumn);

            DataGridViewTextBoxColumn descriptionColumn = new DataGridViewTextBoxColumn();
            descriptionColumn.Name = "Description";
            descriptionColumn.HeaderText = "Description";
            descriptionColumn.DataPropertyName = "Description";
            dgvTasks.Columns.Add(descriptionColumn);

            DataGridViewTextBoxColumn startDateColumn =new DataGridViewTextBoxColumn();
            startDateColumn.Name = "StartDate";
            startDateColumn.HeaderText = "Start Date";
            startDateColumn.DataPropertyName = "StartDate";

            dgvTasks.Columns.Add(startDateColumn);
            DataGridViewTextBoxColumn dueDateColumn = new DataGridViewTextBoxColumn();
            dueDateColumn.Name = "DueDate";
            dueDateColumn.HeaderText = "Due Date";
            dueDateColumn.DataPropertyName = "DueDate";
            dgvTasks.Columns.Add(dueDateColumn);

            DataGridViewCheckBoxColumn completedColumn = new DataGridViewCheckBoxColumn();
            completedColumn.Name = "IsCompleted";
            completedColumn.HeaderText = "Completed";
            completedColumn.DataPropertyName = "IsCompleted";
            dgvTasks.Columns.Add(completedColumn);
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await LoadTasksAsync();
        }

        private async Task LoadTasksAsync()
        {
            var tasks = await _taskService.GetAllTasksAsync();

            dgvTasks.DataSource = tasks.ToList();
        }

        private async void btnAddTask_Click_1(object sender, EventArgs e)
        {
            var task = new TaskItem
            {
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                StartDate = DateTime.Now,
                DueDate = dtDuedate.Value,
                IsCompleted = chkIsCompleted.Checked
            };


            await _taskService.AddTaskAsync(task);
            ClearFields();
            await LoadTasksAsync();
            MessageBox.Show("Task added successfully");
        }




        private async void btnEditTask_Click(object sender, EventArgs e)
        {
            if (_selectedTaskId == null)
            {
                MessageBox.Show("Please select a task");
                return;
            }
            var task = new TaskItem
            {
                Id = _selectedTaskId.Value,
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                DueDate = dtDuedate.Value,
                IsCompleted = chkIsCompleted.Checked
            };


            await _taskService.UpdateTaskAsync(task);
            await LoadTasksAsync();
            MessageBox.Show("Task updated successfully");
        }





        private async void btnDeleteTask_Click(object sender, EventArgs e)
        {
            if (_selectedTaskId == null)
            {
                MessageBox.Show("Please select a task");
                return;
            }
            await _taskService.DeleteTaskAsync(_selectedTaskId.Value);

            ClearFields();
            await LoadTasksAsync();
            MessageBox.Show("Task deleted successfully");
        }


        private void dgvTasks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedTaskId = Convert.ToInt32(dgvTasks.Rows[e.RowIndex].Cells["Id"].Value );
            }

            var row = dgvTasks.Rows[e.RowIndex];
            _selectedTaskId =Convert.ToInt32(row.Cells["Id"].Value);

            txtTitle.Text =row.Cells["Title"].Value?.ToString();

            txtDescription.Text =row.Cells["Description"].Value?.ToString();


            if (row.Cells["DueDate"].Value != null)
            {
                dtDuedate.Value =Convert.ToDateTime(row.Cells["DueDate"].Value);
            }
            chkIsCompleted.Checked =Convert.ToBoolean(row.Cells["IsCompleted"].Value);
        }






        private void ClearFields()
        {
            _selectedTaskId = null;
            txtTitle.Clear();
            txtDescription.Clear();
            dtDuedate.Value = DateTime.Now;
            chkIsCompleted.Checked = false;
        }

        private async void btnViewNotes_Click(object sender, EventArgs e)
        {
            if (_selectedTaskId == null)
            {
                MessageBox.Show("Please select a task first");
                return;
            }

            var notes =await _noteService.GetNotesByTaskIdAsync(_selectedTaskId.Value);

            var noteForm = new NoteForm(_selectedTaskId.Value, _noteService,txtTitle.Text);

            noteForm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }

        private void lblMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}