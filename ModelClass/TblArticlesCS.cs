using System.ComponentModel.DataAnnotations;

namespace arvikahomes.ModelClass
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Article
    {
        [Key]
        public Guid ObjectID { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Meta Title is required")]
       
        public string MetaTitle { get; set; }

        [Required(ErrorMessage = "Meta Description is required")]
        
        public string MetaDescription { get; set; }

        [Required(ErrorMessage = "Article Title is required")]
       
        public string ArticlesTitle { get; set; }

        [Required(ErrorMessage = "URL is required")]
        
        public string Url { get; set; }

        [Required(ErrorMessage = "Short Description is required")]
       
        public string ShortDescription { get; set; }

        [Required(ErrorMessage = "Article Description is required")]
        public string ArticlesDescription { get; set; }

        public DateTime SaveDate { get; set; } = DateTime.Now;

        [NotMapped] 
        public IFormFile Articlesimg { get; set; } 





    }
    public class ArticleList
    {
        
        public Guid ObjectID { get; set; } = Guid.NewGuid(); 
        public string MetaTitle { get; set; } 
        public string MetaDescription { get; set; } 
        public string ArticlesTitle { get; set; }  
        public string Url { get; set; } 
        public string ShortDescription { get; set; }   
        public DateTime SaveDate { get; set; } = DateTime.Now; 

    }

    public class ArticleListsiteMap
    {
              
        public string Url { get; set; } 
        public DateTime LastModified { get; set; }

    }

    public class ArticelsDesriptionDetail
    {
        public string Url { get; set; }
        public Guid ObjectID { get; set; } = Guid.NewGuid(); 
        public string ShortDescription { get; set; }
    }

}

