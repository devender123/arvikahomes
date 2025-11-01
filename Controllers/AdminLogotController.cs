using Microsoft.AspNetCore.Mvc;

namespace arvikahomes.Controllers
{
    public class AdminLogotController : Controller
    {
        public IActionResult Logout()
        {
            Remove("AdminLoginID");
            return LocalRedirect("/adminlogin");
        }
        public void Remove(string key)
        {
            Response.Cookies.Delete(key);
        }
    }
}
 
