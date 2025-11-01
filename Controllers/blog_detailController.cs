using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using arvikahomes.IRepository;
using arvikahomes.ModelClass;

namespace arvikahomes.Controllers
{
    public class blog_detailController : Controller
    {
        private readonly IMasterRepository _repository;

        public blog_detailController(IMasterRepository repository)
        {
            _repository = repository;
        }
        [Route("news-articles")]
        public async Task<IActionResult> Index()
        {
            return View(await _repository.GetAllArticleshort());
        }
        [Route("blogs/{Url}")]
        public async Task<IActionResult> Detail(string Url)
        {
            ArtDetail obj = new ArtDetail
            {
                Getbyid = await _repository.GetArticleByUrl(Url),
                shortlist = await _repository.GetAllArticleshort()
            };
            return View(obj);
        }

        public class ArtDetail
        {
            public Article Getbyid { get; set; }
            public List<ArticelsDesriptionDetail> shortlist { get; set; }
        }
    }
}
