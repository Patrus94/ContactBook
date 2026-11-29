using System.Diagnostics;
using ContactBook.Interfaces;
using ContactBook.Models;
using ContactBook.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContactBook.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IContactService _contactService;
        private readonly INoteService _noteService;
        

        public HomeController(ILogger<HomeController> logger, IContactService contactService, INoteService noteService)
        {
            _logger = logger;
            _contactService = contactService;
            _noteService = noteService;
        }

        public IActionResult Index()
        {
            var contacts = _contactService.GetAll();
            return View(contacts);
        }

        public IActionResult ContactDetail(int id)
        {
            var contact = _contactService.GetById(id);
            contact.Notes = _noteService.GetAllByContactId(id);

            return View(contact);
        }
        [HttpPost] 
        public IActionResult ContactDetail(Contact contact)
        {
            _contactService.Update(contact);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult ContactDelete(int id)
        {
            _contactService.Delete(id);
            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult AddNote(Note note)
        {
            _noteService.Create(note);
            return RedirectToAction("ContactDetail", new { id = note.ContactId });
        }

        [HttpPost]
        public IActionResult DeleteNote(int id, int contactId)
        {
            _noteService.Delete(id);
            return RedirectToAction("ContactDetail", new { id = contactId });
        }

        [HttpPost]
        public IActionResult UpdateNote(Note note)
        {
            _noteService.Update(note);
            return RedirectToAction("ContactDetail", new { id = note.ContactId });
        }

        public IActionResult AddContact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddContact(Contact contact)
        {
            _contactService.Add(contact);
            return RedirectToAction("Index");
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
