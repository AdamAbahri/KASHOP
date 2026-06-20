using KASHOP.DAL;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.PL.Controllers
{
    public class UsersController : Controller
    {
        ApplicationDbContext _context;
        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return Content("Hello, World!");
        }
    }
}
