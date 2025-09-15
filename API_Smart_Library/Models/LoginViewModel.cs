using System.ComponentModel.DataAnnotations;

namespace API_Smart_Library.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Enter the User Name")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Enter the password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
