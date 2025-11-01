
using arvikahomes.Data;
using arvikahomes.IRepository;
using arvikahomes.ModelClass;
using Microsoft.EntityFrameworkCore;
 

public class MasterRepository : IMasterRepository
{
    private readonly ApplicationDbContext _dbContext;

    public MasterRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<bool> AdminChangePassword(string Pass, string old_pass)
    {
        var mode = _dbContext.TblAdmin.Where(a => a.ID == 1 && a.Password == old_pass).FirstOrDefault();
        if (mode != null)
        {
            mode.Password = Pass;
            await _dbContext.SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<AdminLoginCS> AdminLogin(AdminLoginCS login)
    {
        return await _dbContext.TblAdmin.Where(a => a.UserName == login.UserName && a.Password == login.Password).FirstOrDefaultAsync();
    }
    public async Task CreateEnquiryAsync(Enquiry article)
    {

        article.SaveDate = DateTime.Now;
        _dbContext.TblEnquiry.Add(article);
        await _dbContext.SaveChangesAsync();
    }
    public async Task DeleteEnquiryAsync(int ID)
    {
        var article = await _dbContext.TblEnquiry.FindAsync(ID);
        if (article != null)
        {
            _dbContext.TblEnquiry.Remove(article);
            await _dbContext.SaveChangesAsync();
        }

    }
    public async Task<List<Enquiry>> GetAllEnquirtAsync(string Type)
    {
        return await _dbContext.TblEnquiry.Where(x => x.Type == Type).ToListAsync();
    }










    public async Task ContactMessagesInsert(ContactMessage article)
    {

        article.CreatedAt = DateTime.Now;
        _dbContext.ContactMessages.Add(article);
        await _dbContext.SaveChangesAsync();
    }
    public async Task DeleteContactUsAsync(int id)
    {
        var article = await _dbContext.ContactMessages.FindAsync(id);
        if (article != null)
        {
            _dbContext.ContactMessages.Remove(article);
            await _dbContext.SaveChangesAsync();
        }
    }












    public async Task<List<ContactMessage>> GetAllContactEnquirtAsync()
    {
        return await _dbContext.ContactMessages.ToListAsync();
    }
    public async Task<List<Article>> GetAllArticlesAsync()
    {
        return await _dbContext.TblArticles.ToListAsync();
    }

    public async Task<List<ArticleList>> GetAllArticles()
    {
        return await _dbContext.TblArticles.Select(x => new ArticleList
        {
            ObjectID = x.ObjectID,
            ArticlesTitle = x.ArticlesTitle,
            MetaDescription = x.MetaDescription,
            MetaTitle = x.MetaTitle,
            SaveDate = x.SaveDate,
            ShortDescription = x.ShortDescription,
            Url = x.Url,
        }).ToListAsync();
    }

    public async Task<List<ArticleListsiteMap>> Getsitemapurl()
    {
        return await _dbContext.TblArticles.Select(x => new ArticleListsiteMap
        { 
            Url = x.Url,
        }).ToListAsync();
    }
    public async Task<List<ArticelsDesriptionDetail>> GetAllArticleshort()
    {
        return await _dbContext.TblArticles.Select(x => new
        ArticelsDesriptionDetail
        {
            Url = x.Url,
            ShortDescription = x.ShortDescription,
            ObjectID = x.ObjectID

        }).ToListAsync();
    }

    public async Task<List<ArticelsDesriptionDetail>> GetAllArticleshortHomePage()
    {
        return await _dbContext.TblArticles.Select(x => new
        ArticelsDesriptionDetail
        {
            Url = x.Url,
            ShortDescription = x.ShortDescription,
            ObjectID = x.ObjectID

        }).Take(6).ToListAsync();
    }
    
    public async Task<Article> GetArticleByUrl(string Url)
    {
        return await _dbContext.TblArticles.FirstOrDefaultAsync(a => a.Url == Url);
    }

    public async Task<Article> GetArticleByIdAsync(Guid id)
    {
        return await _dbContext.TblArticles.FirstOrDefaultAsync(a => a.ObjectID == id);
    }



    public async Task CreateArticleAsync(Article article)
    {

        article.SaveDate = DateTime.Now;
        _dbContext.TblArticles.Add(article);
        await _dbContext.SaveChangesAsync();
    }


    public async Task UpdateArticleAsync(Article article)
    {
        _dbContext.TblArticles.Update(article);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteArticleAsync(Guid id)
    {
        var article = await _dbContext.TblArticles.FindAsync(id);
        if (article != null)
        {
            _dbContext.TblArticles.Remove(article);
            await _dbContext.SaveChangesAsync();
        }
    }
}
