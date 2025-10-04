using System;
using System.ComponentModel.DataAnnotations;

namespace Assignment_19_CrudUsing_EntityFramework.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }   // ✅ Must exist for EF Core

        [Required(ErrorMessage = "Name is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name must contain only alphabets and spaces")]
        [MinLength(10, ErrorMessage = "Name must be at least 15 characters long")]
        public string Name { get; set; } = string.Empty;  // ✅ Fixes CS8618

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfJoining { get; set; }

        [Range(12000, 60000, ErrorMessage = "Salary must be between 12000 and 60000")]
        public decimal? Salary { get; set; }

        [Required]
        [RegularExpression(@"^(HR|Accts|IT)$", ErrorMessage = "Dept must be HR, Accts, or IT")]
        public string Department { get; set; } = string.Empty;  // ✅ Fixes CS8618

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;   // ✅ Fixes CS8618

        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string RetypePassword { get; set; } = string.Empty;  // ✅ Fixes CS8618
    }
}
