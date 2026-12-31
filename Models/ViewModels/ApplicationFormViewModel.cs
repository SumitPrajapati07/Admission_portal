using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Admission_Portal.Models.ViewModels
{
    public class ApplicationFormViewModel
    {
        public int Id { get; set; }

        // Personal Information
        [Required(ErrorMessage = "Full Name is required")]
        [Display(Name = "Candidate Full Name")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone]
        [Display(Name = "Contact Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; } = new DateTime(2006, 1, 1);

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; } = "Male";

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; } = "General";

        [Display(Name = "Blood Group")]
        public string BloodGroup { get; set; } = "O+";

        [Required(ErrorMessage = "Father's name is required")]
        [Display(Name = "Father's Full Name")]
        public string FatherName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mother's name is required")]
        [Display(Name = "Mother's Full Name")]
        public string MotherName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Residential Address is required")]
        [Display(Name = "Full Residential Address")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "State is required")]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pincode is required")]
        [Display(Name = "Postal / Pincode")]
        public string Pincode { get; set; } = string.Empty;

        // Academic - 10th
        [Required(ErrorMessage = "10th Board is required")]
        [Display(Name = "10th / Secondary Board Name")]
        public string TenthBoard { get; set; } = "CBSE";

        [Required(ErrorMessage = "10th School Name is required")]
        [Display(Name = "10th School / Institute Name")]
        public string TenthSchool { get; set; } = string.Empty;

        [Required(ErrorMessage = "10th Passing Year is required")]
        [Display(Name = "10th Year of Passing")]
        public int TenthYear { get; set; } = 2022;

        [Required(ErrorMessage = "10th Percentage/CGPA is required")]
        [Range(35.0, 100.0, ErrorMessage = "Percentage must be between 35 and 100")]
        [Display(Name = "10th Percentage / CGPA")]
        public double TenthPercentage { get; set; }

        [Required(ErrorMessage = "10th Roll Number is required")]
        [Display(Name = "10th Roll Number / Registration No")]
        public string TenthRollNo { get; set; } = string.Empty;

        // Academic - 12th
        [Required(ErrorMessage = "12th Board is required")]
        [Display(Name = "12th / Senior Secondary Board")]
        public string TwelfthBoard { get; set; } = "CBSE";

        [Required(ErrorMessage = "12th School / College is required")]
        [Display(Name = "12th School / College Name")]
        public string TwelfthSchool { get; set; } = string.Empty;

        [Required(ErrorMessage = "12th Passing Year is required")]
        [Display(Name = "12th Year of Passing")]
        public int TwelfthYear { get; set; } = 2024;

        [Required(ErrorMessage = "12th Percentage is required")]
        [Range(35.0, 100.0, ErrorMessage = "Percentage must be between 35 and 100")]
        [Display(Name = "12th Percentage / CGPA")]
        public double TwelfthPercentage { get; set; }

        [Required(ErrorMessage = "12th Roll Number is required")]
        [Display(Name = "12th Roll Number / Registration No")]
        public string TwelfthRollNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "12th Stream is required")]
        [Display(Name = "12th Stream / Subject Discipline")]
        public string TwelfthStream { get; set; } = "Science (PCM)";

        // Course Selection
        [Required(ErrorMessage = "Program Type is required")]
        [Display(Name = "Program Level")]
        public string ProgramType { get; set; } = "Undergraduate (UG)";

        [Required(ErrorMessage = "Please select a course")]
        [Display(Name = "Course / Degree Program")]
        public string CourseName { get; set; } = string.Empty;

        [Display(Name = "Branch / Specialization")]
        public string Specialization { get; set; } = "Artificial Intelligence & Data Science";

        // File Uploads
        [Display(Name = "Passport Size Photograph")]
        public IFormFile? PhotoFile { get; set; }

        [Display(Name = "10th Marksheet (PDF/Image)")]
        public IFormFile? TenthMarksheetFile { get; set; }

        [Display(Name = "12th Marksheet (PDF/Image)")]
        public IFormFile? TwelfthMarksheetFile { get; set; }

        [Display(Name = "Identity Proof (Govt ID / Aadhaar / Passport)")]
        public IFormFile? IdProofFile { get; set; }

        // Existing file paths if editing/viewing
        public string? ExistingPhotoPath { get; set; }
        public string? ExistingTenthMarksheetPath { get; set; }
        public string? ExistingTwelfthMarksheetPath { get; set; }
        public string? ExistingIdProofPath { get; set; }
    }
}
