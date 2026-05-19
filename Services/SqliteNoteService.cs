using Notes.Data;
using Notes.Data.Entities;
using Notes.Models;

namespace Notes.Services
{
    public class SqliteNoteService : INoteService
    {
        private AppDbContext _context;

        public SqliteNoteService(AppDbContext context) => _context = context;

        public void Add(EditableNote editable)
        {
            var order = !_context.Notes.Any()
             ? 0
             : _context.Notes.Max(note => note.SortingOrder) + 1;

            _context.Notes.Add(new NoteEntity(editable)
            {
                SortingOrder = order
            });
            _context.SaveChanges();
        }

        public List<Note> GetAll()
        {
            return [.. _context.Notes
                .OrderBy(entity => entity.SortingOrder)
                .Select(entity => entity.ToNote())];
        }

        public void Remove(int id)
        {
            var note = _context.Notes.FirstOrDefault(note => note.Id == id) ?? throw new IndexOutOfRangeException();
            _context.Remove(note);
            _context.SaveChanges();
        }

        public void Reorder(List<int> ids)
        {
            var reordering = _context.Notes.ToDictionary(note => note.Id);
            for (int order = 0; order < ids.Count; order++)
                reordering[ids[order]].SortingOrder = order;
            _context.SaveChanges();
        }

        public void ToggleImportance(int id)
        {
            var note = _context.Notes.FirstOrDefault(note => note.Id == id) ?? throw new IndexOutOfRangeException();
            note.ToggleImportance();
            _context.SaveChanges();
        }

        public void Update(int id, EditableNote editable)
        {
            var note = _context.Notes.FirstOrDefault(note => note.Id == id) ?? throw new IndexOutOfRangeException();
            note.Update(editable);
            _context.SaveChanges();
        }
    }
}
