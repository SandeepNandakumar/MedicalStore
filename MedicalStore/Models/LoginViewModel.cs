using System.ComponentModel.DataAnnotations;

namespace MedicalStore.Models
{
   
    
        public class LoginViewModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            public string Password { get; set; }
        }
    

}

