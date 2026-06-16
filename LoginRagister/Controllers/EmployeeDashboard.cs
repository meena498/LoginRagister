using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoginRagister.Controllers
{
    public class EmployeeDashboard : Controller
    {
        [Authorize(Roles = "Admin")]
        public IActionResult Employee()
        {
            return View();
        }
    }
}
