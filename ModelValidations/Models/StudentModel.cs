using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ModelValidations.Models
{
    public class StudentModel
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; }  
        [Required]
        [Range(18,60)]
        public int Age { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [Compare("Email")]
        public string ConfirmEmail { get; set; }    
    }
}