using ContactBook.Interfaces;
using ContactBook.Models;
using SQLitePCL;

namespace ContactBook.Services
{
    public class NoteService : INoteService
    {
        private readonly AppDbContext _context;

        public NoteService(AppDbContext context)
        {
            _context = context;
        }
        
        public Note Create(Note note)
        {
            var entity = new Entities.Note();
            entity.Text = note.Text;
            _context.Add(entity);
            _context.SaveChanges();

            _context.Add(entity);
            _context.SaveChanges();

            return note;
        }

        public bool Delete(int contactId)
        {
            var entity = _context.Notes.FirstOrDefault(x => x.ContactId == contactId);
            if (entity != null)
            {
                _context.Notes.Remove(entity);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public List<Note> GetAllByContactId(int contactId)
        {
            var entityList = _context.Notes.Where(x => x.ContactId == contactId).ToList();
            var modelList = new List<Note>();
            foreach (var entity in entityList) { 
                var model = new Note();
                model.Id = entity.Id;
                model.Text = entity.Text;
                model.ContactId = entity.ContactId;
                model.Contact = entity.Contact;
                modelList.Add(model);
            }

            return modelList;
        }

        public Note Update(Note note)
        {
            var entity = _context.Notes.FirstOrDefault(e => e.Id == note.Id);
            if (entity != null) { 
                entity.Text = note.Text;
                entity.Contact = note.Contact;
                entity.ContactId = note.ContactId;
            }
            _context.SaveChanges();
            return note;
        }
    }
}
