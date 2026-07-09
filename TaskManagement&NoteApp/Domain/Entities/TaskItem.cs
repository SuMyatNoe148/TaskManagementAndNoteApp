using System;
using System.Collections.Generic;

namespace TaskManagement_NoteApp.Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime DueDate { get; set; }

        public bool IsCompleted { get; set; }

        public ICollection<Note> Notes { get; set; }
            = new List<Note>();
    }
}