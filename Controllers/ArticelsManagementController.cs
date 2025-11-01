using Microsoft.AspNetCore.Mvc;
using arvikahomes.IRepository;
using arvikahomes.ModelClass;


namespace arvikahomes.Controllers
{

    public class ArticlesManagementController : Controller
    {
        private readonly IMasterRepository _repository;

        public ArticlesManagementController(IMasterRepository repository)
        {
            _repository = repository;
        }
        public async Task<IActionResult> Index()
        {
            var articles = await _repository.GetAllArticles();
            TempData["Success"] = TempData["Success"] ?? "";
            return View(articles);
        }

        [HttpPost]
        public async Task<IActionResult> Index(Guid ObjectID)
        {
            await _repository.DeleteArticleAsync(ObjectID);
            ViewBag.msg = "Article deleted successfully.";
            return View();
        }

        public async Task<IActionResult> Details(string Url)
        {
            if (Url == null) return NotFound();

            var article = await _repository.GetArticleByUrl(Url);
            if (article == null) return NotFound();

            return View(article);
        }


        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Article article)
        {
            if (ModelState.IsValid)
            {

                Guid obj = Guid.NewGuid();
                article.ObjectID = obj; 
                await _repository.CreateArticleAsync(article);
                if (article.Articlesimg != null && article.Articlesimg.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Articlesimg");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var fileName = $"{obj}.jpg";
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await article.Articlesimg.CopyToAsync(stream);
                    }
                }
                ViewBag.msg = "Article created successfully.";
                return View();
            }
            ViewBag.msg = "Failed to create article. Please check inputs.";
            return View();
        }


        public async Task<IActionResult> Edit(Guid ObjectId)
        {
            var article = await _repository.GetArticleByIdAsync(ObjectId);
            if (article == null) return NotFound();

            return View(article);
        }


        [HttpPost]

        public async Task<IActionResult> Edit(Article article)
        {
            if (ModelState.IsValid)
            {
                await _repository.UpdateArticleAsync(article); 
                if (article.Articlesimg != null && article.Articlesimg.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Articlesimg");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var fileName = $"{article.ObjectID}.jpg";
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await article.Articlesimg.CopyToAsync(stream);
                    }
                }
                ViewBag.msg = "Article updated successfully.";
                return View();
            }

            return View();
        }



    }
}
