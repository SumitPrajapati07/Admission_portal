using System.ComponentModel.DataAnnotations;
using Admission_Portal.Models;

namespace Admission_Portal.Models.ViewModels
{
    public class PrincipalActionViewModel
    {
        public int ApplicationId { get; set; }
        public string ApplicationNumber { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;

        [Required]
        public ApplicationStatus Decision { get; set; }

        [Display(Name = "Principal Remarks / Offer Note")]
        public string? Remarks { get; set; }

        [Display(Name = "Merit Ranking / Score")]
        public string? MeritRank { get; set; }

        [Display(Name = "First Semester Admission Fee (USD/INR)")]
        public decimal? AdmissionFee { get; set; }

        [Display(Name = "Campus Reporting & Document Verification Deadline")]
        [DataType(DataType.Date)]
        public DateTime? ReportingDate { get; set; }
    }
}
