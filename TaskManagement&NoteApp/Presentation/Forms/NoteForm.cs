using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskManagement_NoteApp.Application.Services;
using TaskManagement_NoteApp.Domain.Entities;

namespace TaskManagement_NoteApp.Forms
{
    public partial class NoteForm : Form
    {
        private readonly INoteService _noteService;
        private readonly int _taskId;
        private int? _selectedNoteId = null;
        private readonly string _taskTitle;


        // Designer constructor
        public NoteForm()
        {
            InitializeComponent();
        }


        // Application constructor
        public NoteForm(int taskId, INoteService noteService, string taskTitle  )
        {
            InitializeComponent();
            _taskId = taskId;
            _noteService = noteService;
            _taskTitle = taskTitle;
            InitializeDataGridView();
        }



        private async void NoteForm_Load(object sender, EventArgs e)
        {
            lblTaskTitle.Text = _taskTitle;
            await LoadNotesAsync();
        }



        private async Task LoadNotesAsync()
        {
            var notes = await _noteService.GetNotesByTaskIdAsync(_taskId);

            dgvNotes.DataSource = notes.ToList();
        }



        private void dgvNotes_CellClick(object sender,DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)return;

            var row = dgvNotes.Rows[e.RowIndex];
            _selectedNoteId =Convert.ToInt32(row.Cells["Id"].Value);
            txtNote.Text =row.Cells["Content"].Value?.ToString();
        }



        private async void btnAddNote_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNote.Text))
            {
                MessageBox.Show("Please enter note content");
                return;
            }

            var note = new Note
            {
                TaskItemId = _taskId,
                Content = txtNote.Text,
                CreatedDate = DateTime.Now
            };


            await _noteService.AddNoteAsync(note);
            await LoadNotesAsync();
            txtNote.Clear();
            MessageBox.Show("Note added successfully");
        }



        private async void btnEditNote_Click(object sender, EventArgs e)
        {
            if (_selectedNoteId == null)
            {
                MessageBox.Show("Please select a note");
                return;
            }

            var note = new Note
            {
                Id = _selectedNoteId.Value,
                TaskItemId = _taskId,
                Content = txtNote.Text
            };

            await _noteService.UpdateNoteAsync(note);
            await LoadNotesAsync();
            MessageBox.Show("Note updated successfully");
        }



        private async void btnDeleteNote_Click(object sender, EventArgs e)
        {
            if (_selectedNoteId == null)
            {
                MessageBox.Show("Please select a note");
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this note?","Confirm Delete",MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                await _noteService.DeleteNoteAsync(_selectedNoteId.Value);

                await LoadNotesAsync();
                txtNote.Clear();
                _selectedNoteId = null;
                MessageBox.Show("Note deleted successfully");
            }
        }

        private void txtTaskTitle_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtNote_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void InitializeDataGridView()
        {
            dgvNotes.AutoGenerateColumns = false;
            dgvNotes.Columns.Clear();
            dgvNotes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvNotes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                Visible = false
            });

            dgvNotes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Content",
                HeaderText = "Content",
                DataPropertyName = "Content"
            });

            dgvNotes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedDate",
                HeaderText = "Created Date",
                DataPropertyName = "CreatedDate"
            });
        }
    }
}