using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement_NoteApp.Domain.Entities;

namespace TaskManagement_NoteApp.Application.Services
{
    public interface INoteService
    {
        Task<IEnumerable<Note>> GetNotesByTaskIdAsync(int taskId);
        Task AddNoteAsync(Note note);
        Task UpdateNoteAsync(Note note);
        Task DeleteNoteAsync(int id);
    }
}
