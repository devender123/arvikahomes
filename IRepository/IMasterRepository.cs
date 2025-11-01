using arvikahomes.ModelClass;
 

namespace arvikahomes.IRepository
{


    public interface IMasterRepository
    {
        Task<List<ArticleListsiteMap>> Getsitemapurl();
        Task<List<ArticelsDesriptionDetail>> GetAllArticleshortHomePage();
        Task<List<ArticleList>> GetAllArticles();
        Task<Article> GetArticleByUrl(string Url);
        Task<List<ArticelsDesriptionDetail>> GetAllArticleshort();
        Task<AdminLoginCS> AdminLogin(AdminLoginCS login);
        Task DeleteEnquiryAsync(int ID);
        Task CreateEnquiryAsync(Enquiry article);
        Task<List<Enquiry>> GetAllEnquirtAsync(string Type);
        Task DeleteContactUsAsync(int id);
        Task<List<ContactMessage>> GetAllContactEnquirtAsync();
        Task ContactMessagesInsert(ContactMessage article);
        Task<List<Article>> GetAllArticlesAsync();
        Task<Article> GetArticleByIdAsync(Guid id);
        Task CreateArticleAsync(Article article);
        Task UpdateArticleAsync(Article article);
        Task DeleteArticleAsync(Guid id);

    }

}
