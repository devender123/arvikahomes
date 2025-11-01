using arvikahomes.IRepository;
using Microsoft.AspNetCore.Mvc; 

namespace arvikahomes.Controllers
{
    public class AdminPanalController : Controller
    {
        private readonly IMasterRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ISession _session;


        public AdminPanalController(IMasterRepository repository, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _session = _httpContextAccessor.HttpContext.Session;
            _repository = repository;

        }
        public async Task<IActionResult> ContactUsList()
        {

            if (_session.GetString("AdminLoginID") == null)
            {
                return LocalRedirect("~/Admin/");
            }
            var articles = await _repository.GetAllContactEnquirtAsync();
            return View(articles);

        }

        [HttpPost]
        public async Task<IActionResult> ContactUsList(int id)
        {
            await _repository.DeleteContactUsAsync(id);
            ViewBag.msg = "Record deleted successfully.";
            var articles = await _repository.GetAllContactEnquirtAsync();
            return View(articles);

        }
        public async Task<IActionResult> AppoinmentEnqyiryList()
        {
            var articles = await _repository.GetAllEnquirtAsync("Appoinment");
            return View(articles);

        }

        [HttpPost]
        public async Task<IActionResult> AppoinmentEnqyiryList(int id)
        {
            await _repository.DeleteEnquiryAsync(id);
            ViewBag.msg = "Record deleted successfully.";
            var articles = await _repository.GetAllEnquirtAsync("Appoinment");
            return View(articles);

        }

        public async Task<IActionResult> ConsultantEnqyiryList()
        {
            var articles = await _repository.GetAllContactEnquirtAsync();
            return View(articles);

        }

        [HttpPost]
        public async Task<IActionResult> ConsultantEnqyiryList(int id)
        {
            await _repository.DeleteContactUsAsync(id);
            ViewBag.msg = "Record deleted successfully.";
            var articles = await _repository.GetAllContactEnquirtAsync();
            return View(articles);

        }
    }
}
