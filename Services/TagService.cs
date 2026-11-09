using ContactBook.Interfaces;
using ContactBook.Models;

namespace ContactBook.Services
{
    public class TagService : ITagService
    {
        private readonly AppDbContext _context;

        public TagService(AppDbContext context)
        {
            _context = context;
        }
        
        public Tag Add(Tag tag)
        {
            var entity = new Entities.Tag();
            entity.Name = tag.Name;

            _context.Add(entity);
            _context.SaveChanges();
            
            return tag;
        }

        public bool Delete(int id)
        {   
               var entity = _context.Tags.FirstOrDefault(x => x.Id == id);
            if (entity != null)
            {
                _context.Tags.Remove(entity);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public List<Tag> GetAll()
        {
            var entityList = _context.Tags.ToList();
            var modelList = new List<Tag>();

            foreach (var entity in entityList) {
                var model = new Tag();
                model.Name = entity.Name;
                model.ContactTags = entity.ContactTags;

                modelList.Add(model);
            }
            return modelList;
        }

        public Tag GetById(int id)
        {
            var entity = _context.Tags.FirstOrDefault(e => e.Id == id);

            if (entity != null)
            {
                var model = new Tag();
                model.Id = entity.Id;
                model.Name = entity.Name;
                model.ContactTags = entity.ContactTags;
                return model;
            }

            return new Tag();
        }

        public Tag Update(Tag tag)
        {
            var entity = _context.Tags.FirstOrDefault(e => e.Id == tag.Id);
            if (entity != null) { 
                entity.Name = tag.Name;
                entity.ContactTags = tag.ContactTags;

            }
            _context.SaveChanges();
            return tag; 
        }
    }
}
