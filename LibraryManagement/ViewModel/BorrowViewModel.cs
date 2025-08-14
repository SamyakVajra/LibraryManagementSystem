using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.ViewModel
{
    public class BorrowViewModel
    {
        [Required]
        public int BookId { get; set; }

        [BindNever]
        public string? BookTitle { get; set; }

        [Required(ErrorMessage ="Your name is required")]
        [StringLength(100,ErrorMessage = "Name cannot exceed 100 characters.")]
        public string BorrowerName { get; set; }

        [Required(ErrorMessage ="Your email is required")]
        [EmailAddress(ErrorMessage ="Invalid Email Address")]
        public string BorrowerEmail { get; set; }

        [Required(ErrorMessage ="Your phone number is required")]
        [Phone(ErrorMessage ="Invalid Phone number")]
        public string Phone {  get; set; }


    

    
    }
}
