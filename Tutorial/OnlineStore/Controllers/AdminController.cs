using System.Web.Mvc;

namespace OnlineStore.Controllers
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

