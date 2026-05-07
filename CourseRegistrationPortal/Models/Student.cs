using System.ComponentModel.DataAnnotations;

namespace CourseRegistrationPortal.Models
{
    public class Student
    {
        [Required(ErrorMessage = "Student name is required")]
        public string StudentName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Phone number must be 10 digits")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Please select a course")]
        public string CourseName { get; set; }
    }
}
