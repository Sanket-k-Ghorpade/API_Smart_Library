using System.ComponentModel.DataAnnotations;

namespace API_Smart_Library.Models
{
    public class Author
    {
        [Key]
        public int AuthorId { get; set; }

        [Required(ErrorMessage = "Author Name is Required")]
        public string AuthorName { get; set; }

        [RegularExpression("^[0-9]{3}-[0-9]{3}$", ErrorMessage = "The Phone number must be in the format: xxx-xxx")]

        public string AuthorPhone { get; set; }

        [Required(ErrorMessage = "Author Email is Required")]
        [EmailAddress(ErrorMessage = "Email not in proper format")]
        public string AuthorEmail { get; set; }

        public virtual ICollection<Book>? Book { get; set; }
    }
}
