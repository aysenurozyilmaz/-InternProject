using InternApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternApp.Controllers
{
    public class ListController : Controller
    {
        private readonly RepositoryContext _context;

        public ListController(RepositoryContext context)
        {
            _context = context;
        }

        public IActionResult Index()

        {
            var model = _context.Lists.ToList();
            return View(model);
        }

        public IActionResult Get(int id)
        {
            List list = _context.Lists.First(l => l.ListId.Equals(id));
            return View(list); 
        }
    }
}