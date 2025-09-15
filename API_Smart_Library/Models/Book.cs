using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_Smart_Library.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required(ErrorMessage = "The Book Title is Required")]
        public string BookTitle { get; set; }

        [Range(3, 10, ErrorMessage = "Minimum 3 and Maximum 10 books can be added")]
        public int QtyAvailable { get; set; }

        [ForeignKey("Author")]
        public int AuthorId { get; set; }

        public virtual Author? Author { get; set; }
    }
}
