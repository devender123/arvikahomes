using System.ComponentModel.DataAnnotations;

namespace arvikahomes.ModelClass
{
    public class AdminLoginCS
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
