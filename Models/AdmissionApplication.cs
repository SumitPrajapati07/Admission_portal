using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Admission_Portal.Models
{
    public enum ApplicationStatus
    {
        Submitted,
        UnderReview,
        Selected,   // Approved / Selected by Principal -> Enables PDF Admission Letter Download
        Rejected
    }

    public class AdmissionApplication
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string ApplicationNumber { get; set; } = string.Empty;

        // User relationship
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        // Personal Information
        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone Number is required")]
        [Phone]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [StringLength(20)]
        public string Gender { get; set; } = "Male";

        [Required(ErrorMessage = "Category is required")]
        [StringLength(30)]
        public string Category { get; set; } = "General";

        [StringLength(10)]
        public string BloodGroup { get; set; } = "O+";

        [Required(ErrorMessage = "Father's Name is required")]
        [StringLength(100)]
        public string FatherName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mother's Name is required")]
        [StringLength(100)]
        public string MotherName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        [StringLength(300)]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "State is required")]
        [StringLength(100)]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pincode is required")]
        [StringLength(10)]
        public string Pincode { get; set; } = string.Empty;

        // Academic Information - 10th Standard
        [Required(ErrorMessage = "10th Board Name is required")]
        [StringLength(100)]
        public string TenthBoard { get; set; } = string.Empty;

        [Required(ErrorMessage = "10th School/Institute Name is required")]
        [StringLength(150)]
        public string TenthSchool { get; set; } = string.Empty;

        [Required(ErrorMessage = "10th Passing Year is required")]
        public int TenthYear { get; set; }

        [Required(ErrorMessage = "10th Percentage/CGPA is required")]
        [Range(30.0, 100.0, ErrorMessage = "Percentage must be between 30 and 100")]
        public double TenthPercentage { get; set; }

        [StringLength(50)]
        public string TenthRollNo { get; set; } = string.Empty;

        // Academic Information - 12th Standard
        [Required(ErrorMessage = "12th Board Name is required")]
        [StringLength(100)]
        public string TwelfthBoard { get; set; } = string.Empty;

        [Required(ErrorMessage = "12th School/College Name is required")]
        [StringLength(150)]
        public string TwelfthSchool { get; set; } = string.Empty;

        [Required(ErrorMessage = "12th Passing Year is required")]
        public int TwelfthYear { get; set; }

        [Required(ErrorMessage = "12th Percentage/CGPA is required")]
        [Range(30.0, 100.0, ErrorMessage = "Percentage must be between 30 and 100")]
        public double TwelfthPercentage { get; set; }

        [StringLength(50)]
        public string TwelfthRollNo { get; set; } = string.Empty;

        [StringLength(50)]
        public string TwelfthStream { get; set; } = "Science";

        // Program / Course Selection
        [Required(ErrorMessage = "Program Type is required")]
        [StringLength(50)]
        public string ProgramType { get; set; } = "Undergraduate (UG)";

        [Required(ErrorMessage = "Course Name is required")]
        [StringLength(150)]
        public string CourseName { get; set; } = string.Empty;

        [StringLength(100)]
        public string Specialization { get; set; } = "Core";

        [StringLength(50)]
        public string AcademicSession { get; set; } = "2026 - 2027";

        // Uploaded Document File Paths
        public string? PhotoPath { get; set; }
        public string? TenthMarksheetPath { get; set; }
        public string? TwelfthMarksheetPath { get; set; }
        public string? IdProofPath { get; set; }

        // Application Tracking & Status
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReviewedAt { get; set; }

        // Principal Decision & Admission Details
        public string? PrincipalRemarks { get; set; }

        [StringLength(50)]
        public string? MeritRank { get; set; }

        public decimal? AdmissionFee { get; set; }

        public DateTime? ReportingDate { get; set; }

        public string? ReviewedBy { get; set; }
    }
}
