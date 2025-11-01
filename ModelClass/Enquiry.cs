using System.ComponentModel.DataAnnotations;

namespace arvikahomes.ModelClass
{
    public class Enquiry
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName  { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        
        public string Subject { get; set; }
        public string message { get; set; }
        public DateTime SaveDate { get; set; } = DateTime.Now;
        public string   Type { get; set; }
    }
}
