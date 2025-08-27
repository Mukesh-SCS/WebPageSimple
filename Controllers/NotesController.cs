using System.Web.Mvc;
using MvcMySqlSample.Data;
using MvcMySqlSample.Models;

namespace MvcMySqlSample.Controllers
{
    public class NotesController : Controller
    {
        private readonly NoteRepository _repo = new NoteRepository();

        // GET: /Notes
        public ActionResult Index()
        {
            var notes = _repo.GetAll();
            return View(notes);
        }

        // GET: /Notes/Create
        public ActionResult Create()
        {
            return View(new Note());
        }

        // POST: /Notes/Create
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(Note note)
        {
            if (!ModelState.IsValid)
                return View(note);

            if (string.IsNullOrWhiteSpace(note.Title) || string.IsNullOrWhiteSpace(note.Body))
            {
                ModelState.AddModelError("", "Title and Body are required.");
                return View(note);
            }

            _repo.Add(note);
            return RedirectToAction("Index");
        }
    }
}
