using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementCFD.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
