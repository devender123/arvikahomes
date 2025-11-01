using arvikahomes.IRepository;
using arvikahomes.ModelClass;
using Microsoft.AspNetCore.Mvc;

namespace arvikahomes.Controllers
{
    public class AdminloginController : Controller
    {
        private readonly IMasterRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AdminloginController(IMasterRepository repository, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _repository = repository;
        }
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Index(AdminLoginCS adminLogin)
        {

            var login = await _repository.AdminLogin(adminLogin);
            if (login == null)
            {
                ViewBag.Message = "userid & password invalid!";
                return View(adminLogin);
            }
            else
            {
                Set("AdminLoginID", "1", 1000);
                HttpContext.Session.GetString("AdminLoginID");
                HttpContext.Session.SetString("AdminLoginID", "1");
                return Redirect("/AdminDashboard/");
            }



        }
        public void Set(string key, string value, int? expireTime)
        {
            CookieOptions option = new CookieOptions();
            if (expireTime.HasValue)
                option.Expires = DateTime.Now.AddMinutes(expireTime.Value);
            else
                option.Expires = DateTime.Now.AddMinutes(1000);
            Response.Cookies.Append(key, value, option);
        }
    }
}
