using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement_NoteApp.Domain.Entities;
using TaskManagement_NoteApp.Domain.Interfaces;
using TaskManagement_NoteApp.Infrastructure.Repositories;

namespace TaskManagement_NoteApp.Application.Services
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _repository;

        public NoteService(INoteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Note>> GetNotesByTaskIdAsync(int taskId)
        {
            return await _repository.GetByTaskIdAsync(taskId);
        }

        public async Task AddNoteAsync(Note note)
        {
            await _repository.AddAsync(note);
        }

        public async Task UpdateNoteAsync(Note note)
        {
            var existingNote = await _repository.GetByIdAsync(note.Id);

            if (existingNote == null)
            {
                throw new Exception("Note not found");
            }

            existingNote.Content = note.Content;
            await _repository.UpdateAsync(existingNote);
        }

        public async Task DeleteNoteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
