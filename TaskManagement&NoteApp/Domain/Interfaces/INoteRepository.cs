using TaskManagement_NoteApp.Domain.Entities;

namespace TaskManagement_NoteApp.Domain.Interfaces
{
    public interface INoteRepository
    {
        Task<List<Note>> GetByTaskIdAsync(int taskId);

        Task<Note?> GetByIdAsync(int id);

        Task AddAsync(Note note);

        Task UpdateAsync(Note note);

        Task DeleteAsync(int id);
    }
}