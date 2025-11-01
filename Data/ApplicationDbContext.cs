
using Microsoft.EntityFrameworkCore;
using arvikahomes.ModelClass; 

namespace arvikahomes.Data
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options)
		{
		}  
        public DbSet<Article> TblArticles { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Enquiry> TblEnquiry { get; set; }
        public DbSet<AdminLoginCS> TblAdmin { get; set; }
    }
}
