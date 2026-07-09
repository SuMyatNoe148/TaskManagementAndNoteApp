using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement_NoteApp.Domain.Entities
{
    public class Note
    {
        public int Id { get; set; }

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int TaskItemId { get; set; }

        public TaskItem? TaskItem { get; set; }
    }
}
