using System.Web.Mvc;

namespace CampusApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        // GET: /Admin
        public ActionResult Index()
        {
            return View();
        }
    }
}
