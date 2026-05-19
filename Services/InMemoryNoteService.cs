using Microsoft.EntityFrameworkCore.Metadata;
using Notes.Models;

namespace Notes.Services
{
    public class InMemoryNoteService : INoteService
    {
        private static int _idCounter = 0;

        private static readonly List<Note> _notes = [];

        public InMemoryNoteService()
        {
            Add(new EditableNote
            {
                Title = "Заметка один",
                ImageUrl = "https://img.magnific.com/free-vector/tropical-leaves-background_52683-37826.jpg?semt=ais_hybrid&w=740&q=80"
            });
            Add(new EditableNote
            {
                Title = "Заметка два",
                Description = "Описание два",
            });
        }

        public void Add(EditableNote editable)
        {
            var order = _notes.Count == 0
                ? 0
                : _notes.Max(note => note.SortingOrder) + 1;

            _notes.Add(new Note(editable)
            {
                Id = _idCounter++,
                SortingOrder = order
            });
        }

        public List<Note> GetAll()
        {
            return [.. _notes.OrderBy(note => note.SortingOrder)];
        }

        public void Update(int id, EditableNote editable)
        {
            var note = _notes.FirstOrDefault(note => note.Id == id) ?? throw new IndexOutOfRangeException();
            note.Update(editable);
        }

        public void Remove(int id)
        {
            var idx = _notes.FindIndex(note => note.Id == id);
            if (idx == -1) throw new IndexOutOfRangeException();
            _notes.RemoveAt(idx);
        }

        public void ToggleImportance(int id)
        {
            var note = _notes.FirstOrDefault(note => note.Id == id) ?? throw new IndexOutOfRangeException();
            note.ToggleImportance();
        }

        public void Reorder(List<int> ids)
        {
            var reordering = _notes.ToDictionary(note => note.Id);
            for (int order = 0; order < ids.Count; order++)
                reordering[ids[order]].SortingOrder = order;
        }
    }
}
