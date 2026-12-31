using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Admission_Portal.Models
{
    public class PrincipalDecision
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        [ForeignKey("ApplicationId")]
        public AdmissionApplication? Application { get; set; }

        [Required]
        [StringLength(30)]
        public string ApplicationNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string StudentName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string StudentEmail { get; set; } = string.Empty;

        [StringLength(20)]
        public string StudentPhone { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string CourseName { get; set; } = string.Empty;

        [StringLength(100)]
        public string Specialization { get; set; } = string.Empty;

        public double TwelfthPercentage { get; set; }
        public double TenthPercentage { get; set; }

        [Required]
        public ApplicationStatus Decision { get; set; } // Selected (Approved) or Rejected

        public string? PrincipalRemarks { get; set; }

        [StringLength(50)]
        public string? MeritRank { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? AdmissionFee { get; set; }

        public DateTime? ReportingDate { get; set; }

        public DateTime DecidedAt { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string DecidedBy { get; set; } = "Dr. Arthur Vance (Principal)";
    }
}
