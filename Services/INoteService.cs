using Notes.Models;

namespace Notes.Services
{
    public interface INoteService
    {
        public List<Note> GetAll();
        public void Add(EditableNote editable);
        public void Update(int id, EditableNote editable);
        public void ToggleImportance(int id);
        public void Remove(int id);
        public void Reorder(List<int> ids);
    }
}
