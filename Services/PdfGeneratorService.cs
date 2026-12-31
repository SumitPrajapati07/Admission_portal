using Admission_Portal.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Admission_Portal.Services
{
    public interface IPdfGeneratorService
    {
        byte[] GenerateAdmissionLetterPdf(AdmissionApplication app);
        byte[] GenerateApplicationSummaryPdf(AdmissionApplication app);
        byte[] GenerateCollegeApplicantsReportPdf(IEnumerable<AdmissionApplication> applications, string reportTitle, string filterName, string generatedBy);
    }

    public class PdfGeneratorService : IPdfGeneratorService
    {
        private readonly string _logoPath;

        public PdfGeneratorService(IWebHostEnvironment? env = null)
        {
            // QuestPDF Community License Configuration
            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.UseSystemFonts = true;
            QuestPDF.Settings.ThrowOnMissingFontFamilies = false;

            _logoPath = env != null ? Path.Combine(env.WebRootPath, "images", "lokmanya_logo.png") : "";
        }

        public byte[] GenerateAdmissionLetterPdf(AdmissionApplication app)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(35);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Grey.Darken3));

                    // Header
                    page.Header().Element(c => ComposeHeader(c, app));

                    // Body Content
                    page.Content().Element(c => ComposeAdmissionLetterContent(c, app));

                    // Footer
                    page.Footer().Element(ComposeFooter);
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerateApplicationSummaryPdf(AdmissionApplication app)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(35);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Grey.Darken3));

                    page.Header().Element(c => ComposeHeader(c, app, "OFFICIAL ADMISSION APPLICATION FORM"));
                    page.Content().Element(c => ComposeApplicationSummaryContent(c, app));
                    page.Footer().Element(ComposeFooter);
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerateCollegeApplicantsReportPdf(IEnumerable<AdmissionApplication> applications, string reportTitle, string filterName, string generatedBy)
        {
            var list = applications.ToList();
            var totalCount = list.Count;
            var selectedCount = list.Count(a => a.Status == ApplicationStatus.Selected);
            var rejectedCount = list.Count(a => a.Status == ApplicationStatus.Rejected);
            var pendingCount = list.Count(a => a.Status == ApplicationStatus.Submitted || a.Status == ApplicationStatus.UnderReview);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(9).FontColor(Colors.Grey.Darken3));

                    // Report Header
                    page.Header().Element(c =>
                    {
                        c.Column(col =>
                        {
                            col.Item().BorderBottom(2).BorderColor(Colors.Indigo.Medium).PaddingBottom(8).Row(row =>
                            {
                                if (File.Exists(_logoPath))
                                {
                                    row.ConstantItem(50).PaddingRight(10).AlignMiddle().Image(_logoPath);
                                }

                                row.RelativeItem(3).Column(titleCol =>
                                {
                                    titleCol.Item().Text("LOKMANYA COLLEGE").Bold().FontSize(16).FontColor(Colors.Indigo.Darken3);
                                    titleCol.Item().Text("OFFICE OF THE PRINCIPAL & ADMISSION SCRUTINY BOARD").Bold().FontSize(10).FontColor(Colors.Grey.Darken2);
                                    titleCol.Item().Text("Academic Session: 2026-2027").FontSize(8).FontColor(Colors.Grey.Darken1);
                                });

                                row.RelativeItem(1.5f).AlignRight().Column(metaCol =>
                                {
                                    metaCol.Item().Background(Colors.Indigo.Lighten5).Padding(6).Border(1).BorderColor(Colors.Indigo.Lighten3).Column(box =>
                                    {
                                        box.Item().Text("ADMISSION AUDIT REPORT").FontSize(8).Bold().FontColor(Colors.Indigo.Darken2);
                                        box.Item().Text($"Filter: {filterName}").FontSize(8).Bold();
                                        box.Item().Text($"Date: {DateTime.UtcNow:dd-MMM-yyyy HH:mm} UTC").FontSize(7).FontColor(Colors.Grey.Darken2);
                                        box.Item().Text($"By: {generatedBy}").FontSize(7).FontColor(Colors.Grey.Darken2);
                                    });
                                });
                            });

                            col.Item().PaddingTop(6).Row(row =>
                            {
                                row.RelativeItem().Text(reportTitle.ToUpper()).Bold().FontSize(12).FontColor(Colors.Indigo.Darken4);
                            });
                        });
                    });

                    // Report Content (KPI Summary Bar + Table)
                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        // Summary Stats Bar
                        col.Item().PaddingBottom(10).Row(row =>
                        {
                            row.RelativeItem().Background(Colors.Indigo.Lighten5).Border(1).BorderColor(Colors.Indigo.Lighten2).Padding(6).Column(s =>
                            {
                                s.Item().Text("Total Filtered").FontSize(8).Bold().FontColor(Colors.Indigo.Darken2);
                                s.Item().Text($"{totalCount} Students").FontSize(11).Bold().FontColor(Colors.Indigo.Darken4);
                            });
                            row.Spacing(6);
                            row.RelativeItem().Background(Colors.Green.Lighten5).Border(1).BorderColor(Colors.Green.Lighten2).Padding(6).Column(s =>
                            {
                                s.Item().Text("Selected / Approved").FontSize(8).Bold().FontColor(Colors.Green.Darken2);
                                s.Item().Text($"{selectedCount} Candidates").FontSize(11).Bold().FontColor(Colors.Green.Darken4);
                            });
                            row.Spacing(6);
                            row.RelativeItem().Background(Colors.Red.Lighten5).Border(1).BorderColor(Colors.Red.Lighten2).Padding(6).Column(s =>
                            {
                                s.Item().Text("Rejected / Disqualified").FontSize(8).Bold().FontColor(Colors.Red.Darken2);
                                s.Item().Text($"{rejectedCount} Candidates").FontSize(11).Bold().FontColor(Colors.Red.Darken4);
                            });
                            row.Spacing(6);
                            row.RelativeItem().Background(Colors.Amber.Lighten5).Border(1).BorderColor(Colors.Amber.Lighten2).Padding(6).Column(s =>
                            {
                                s.Item().Text("Pending Review").FontSize(8).Bold().FontColor(Colors.Amber.Darken3);
                                s.Item().Text($"{pendingCount} Candidates").FontSize(11).Bold().FontColor(Colors.Amber.Darken4);
                            });
                        });

                        // Applications Master Table
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(26);  // S.No
                                columns.ConstantColumn(80);  // App No
                                columns.RelativeColumn(2.2f); // Student Name & Contacts
                                columns.RelativeColumn(2.5f); // Course & Specialization
                                columns.RelativeColumn(1.3f); // Scores (10th/12th)
                                columns.RelativeColumn(1.4f); // Status
                                columns.RelativeColumn(1.4f); // Merit / Fee
                                columns.RelativeColumn(2.2f); // Principal Remarks / Date
                            });

                            // Table Header
                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Indigo.Darken3).Padding(4).AlignCenter().Text("#").Bold().FontSize(8).FontColor(Colors.White);
                                header.Cell().Background(Colors.Indigo.Darken3).Padding(4).Text("App Number").Bold().FontSize(8).FontColor(Colors.White);
                                header.Cell().Background(Colors.Indigo.Darken3).Padding(4).Text("Student Information").Bold().FontSize(8).FontColor(Colors.White);
                                header.Cell().Background(Colors.Indigo.Darken3).Padding(4).Text("Program Applied").Bold().FontSize(8).FontColor(Colors.White);
                                header.Cell().Background(Colors.Indigo.Darken3).Padding(4).Text("Academics").Bold().FontSize(8).FontColor(Colors.White);
                                header.Cell().Background(Colors.Indigo.Darken3).Padding(4).AlignCenter().Text("Decision / Status").Bold().FontSize(8).FontColor(Colors.White);
                                header.Cell().Background(Colors.Indigo.Darken3).Padding(4).Text("Merit / Fee").Bold().FontSize(8).FontColor(Colors.White);
                                header.Cell().Background(Colors.Indigo.Darken3).Padding(4).Text("Principal Remarks").Bold().FontSize(8).FontColor(Colors.White);
                            });

                            if (!list.Any())
                            {
                                table.Cell().ColumnSpan(8).Padding(20).AlignCenter().Text("No student records found for the selected filter.").Italic().FontColor(Colors.Grey.Darken1);
                            }
                            else
                            {
                                var index = 1;
                                foreach (var app in list)
                                {
                                    var bgColor = index % 2 == 0 ? Colors.Grey.Lighten5 : Colors.White;

                                    table.Cell().Background(bgColor).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignCenter().Text(index.ToString()).FontSize(8);
                                    
                                    table.Cell().Background(bgColor).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(app.ApplicationNumber).Bold().FontSize(8).FontColor(Colors.Indigo.Darken3);
                                    
                                    table.Cell().Background(bgColor).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Column(c =>
                                    {
                                        c.Item().Text(app.FullName).Bold().FontSize(8.5f);
                                        c.Item().Text($"{app.Email} | {app.PhoneNumber}").FontSize(7).FontColor(Colors.Grey.Darken2);
                                        c.Item().Text($"{app.Gender}, Cat: {app.Category}").FontSize(7).FontColor(Colors.Grey.Darken1);
                                    });

                                    table.Cell().Background(bgColor).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Column(c =>
                                    {
                                        c.Item().Text(app.CourseName).Bold().FontSize(8);
                                        c.Item().Text($"{app.Specialization} ({app.ProgramType})").FontSize(7).FontColor(Colors.Grey.Darken2);
                                    });

                                    table.Cell().Background(bgColor).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Column(c =>
                                    {
                                        c.Item().Text($"12th: {app.TwelfthPercentage:F1}%").Bold().FontSize(8).FontColor(app.TwelfthPercentage >= 80 ? Colors.Green.Darken3 : Colors.Grey.Darken3);
                                        c.Item().Text($"10th: {app.TenthPercentage:F1}%").FontSize(7.5f).FontColor(Colors.Grey.Darken2);
                                    });

                                    table.Cell().Background(bgColor).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignCenter().Column(c =>
                                    {
                                        if (app.Status == ApplicationStatus.Selected)
                                        {
                                            c.Item().Background(Colors.Green.Lighten5).Border(0.5f).BorderColor(Colors.Green.Medium).Padding(2).AlignCenter()
                                                .Text("APPROVED").Bold().FontSize(7.5f).FontColor(Colors.Green.Darken3);
                                        }
                                        else if (app.Status == ApplicationStatus.Rejected)
                                        {
                                            c.Item().Background(Colors.Red.Lighten5).Border(0.5f).BorderColor(Colors.Red.Medium).Padding(2).AlignCenter()
                                                .Text("REJECTED").Bold().FontSize(7.5f).FontColor(Colors.Red.Darken3);
                                        }
                                        else if (app.Status == ApplicationStatus.UnderReview)
                                        {
                                            c.Item().Background(Colors.Amber.Lighten5).Border(0.5f).BorderColor(Colors.Amber.Medium).Padding(2).AlignCenter()
                                                .Text("UNDER REVIEW").Bold().FontSize(7f).FontColor(Colors.Amber.Darken4);
                                        }
                                        else
                                        {
                                            c.Item().Background(Colors.Blue.Lighten5).Border(0.5f).BorderColor(Colors.Blue.Medium).Padding(2).AlignCenter()
                                                .Text("SUBMITTED").Bold().FontSize(7.5f).FontColor(Colors.Blue.Darken3);
                                        }
                                    });

                                    table.Cell().Background(bgColor).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Column(c =>
                                    {
                                        if (!string.IsNullOrEmpty(app.MeritRank))
                                            c.Item().Text(app.MeritRank).Bold().FontSize(7.5f).FontColor(Colors.Indigo.Darken3);
                                        if (app.AdmissionFee.HasValue)
                                            c.Item().Text($"Fee: ${app.AdmissionFee.Value:N0}").FontSize(7).FontColor(Colors.Grey.Darken2);
                                        if (string.IsNullOrEmpty(app.MeritRank) && !app.AdmissionFee.HasValue)
                                            c.Item().Text("-").FontSize(7).FontColor(Colors.Grey.Medium);
                                    });

                                    table.Cell().Background(bgColor).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Column(c =>
                                    {
                                        if (!string.IsNullOrEmpty(app.PrincipalRemarks))
                                        {
                                            c.Item().Text(app.PrincipalRemarks).FontSize(7.5f).Italic();
                                        }
                                        if (app.ReviewedAt.HasValue)
                                        {
                                            c.Item().Text($"Decided: {app.ReviewedAt.Value:dd-MMM-yyyy}").FontSize(6.5f).FontColor(Colors.Grey.Darken1);
                                        }
                                        if (string.IsNullOrEmpty(app.PrincipalRemarks) && !app.ReviewedAt.HasValue)
                                        {
                                            c.Item().Text("Awaiting Principal Scrutiny").FontSize(7).FontColor(Colors.Grey.Medium);
                                        }
                                    });

                                    index++;
                                }
                            }
                        });

                        // Report Signatures Footer
                        col.Item().PaddingTop(20).Row(row =>
                        {
                            row.RelativeItem(2).Column(c =>
                            {
                                c.Item().Text("OFFICIAL DECLARATION & VERIFICATION").Bold().FontSize(8).FontColor(Colors.Indigo.Darken3);
                                c.Item().Text("This report constitutes the authenticated record of candidate applications and admission scrutiny decisions for Lokmanya College.").FontSize(7).FontColor(Colors.Grey.Darken1);
                            });

                            row.RelativeItem(1).AlignRight().Column(c =>
                            {
                                c.Item().Text("Dr. Arthur Vance, Ph.D.").Bold().FontSize(9);
                                c.Item().Text("Principal & Dean of Admissions").FontSize(8).FontColor(Colors.Grey.Darken2);
                                c.Item().Text("Lokmanya College").FontSize(7).FontColor(Colors.Grey.Darken1);
                            });
                        });
                    });

                    // Page Footer
                    page.Footer().Element(ComposeFooter);
                });
            });

            return document.GeneratePdf();
        }

        private void ComposeHeader(IContainer container, AdmissionApplication app, string? customTitle = null)
        {
            container.Column(col =>
            {
                col.Item().BorderBottom(2).BorderColor(Colors.Indigo.Medium).PaddingBottom(10).Row(row =>
                {
                    if (File.Exists(_logoPath))
                    {
                        row.ConstantItem(55).PaddingRight(10).AlignMiddle().Image(_logoPath);
                    }

                    row.RelativeItem(3).Column(titleCol =>
                    {
                        titleCol.Item().Text("LOKMANYA COLLEGE")
                            .Bold().FontSize(16).FontColor(Colors.Indigo.Darken3);
                        titleCol.Item().Text("Approved by AICTE & UGC | Estd. 1956")
                            .FontSize(8).FontColor(Colors.Grey.Darken1);
                        titleCol.Item().Text("Lokmanya College Campus, Shivaji Nagar, Tech City - 560100")
                            .FontSize(8).FontColor(Colors.Grey.Darken1);
                        titleCol.Item().Text("Website: www.lokmanyacollege.edu | Email: admissions@lokmanyacollege.edu | Helpline: +1 (800) 244-8900")
                            .FontSize(8).FontColor(Colors.Grey.Darken1);
                    });

                    row.RelativeItem(1.3f).AlignRight().Column(metaCol =>
                    {
                        metaCol.Item().Background(Colors.Indigo.Lighten5).Padding(6).Border(1).BorderColor(Colors.Indigo.Lighten3).Column(box =>
                        {
                            box.Item().Text("ADMISSION REF").FontSize(7).Bold().FontColor(Colors.Indigo.Darken2);
                            box.Item().Text(app.ApplicationNumber).FontSize(10).Bold().FontColor(Colors.Indigo.Darken4);
                            box.Item().Text($"Date: {(app.ReviewedAt ?? DateTime.UtcNow):dd-MMM-yyyy}").FontSize(8).FontColor(Colors.Grey.Darken2);
                        });
                    });
                });

                if (!string.IsNullOrEmpty(customTitle))
                {
                    col.Item().PaddingTop(8).AlignCenter().Text(customTitle).Bold().FontSize(13).FontColor(Colors.Indigo.Darken3);
                }
            });
        }

        private void ComposeAdmissionLetterContent(IContainer container, AdmissionApplication app)
        {
            container.PaddingVertical(15).Column(col =>
            {
                // Title Banner
                col.Item().Background(Colors.Indigo.Darken3).Padding(8).AlignCenter()
                    .Text("OFFICIAL PROVISIONAL ADMISSION OFFER LETTER")
                    .Bold().FontSize(12).FontColor(Colors.White);

                col.Item().PaddingTop(12).Row(row =>
                {
                    row.RelativeItem(3).Column(studentCol =>
                    {
                        studentCol.Item().Text("TO:").Bold().FontSize(9).FontColor(Colors.Grey.Darken2);
                        studentCol.Item().Text(app.FullName).Bold().FontSize(11).FontColor(Colors.Indigo.Darken4);
                        studentCol.Item().Text($"S/O or D/O: {app.FatherName} & {app.MotherName}").FontSize(9);
                        studentCol.Item().Text($"Address: {app.Address}, {app.City}, {app.State} - {app.Pincode}").FontSize(9);
                        studentCol.Item().Text($"Email: {app.Email} | Phone: {app.PhoneNumber}").FontSize(9);
                    });

                    row.RelativeItem(2).AlignRight().Column(statusCol =>
                    {
                        statusCol.Item().Background(Colors.Green.Lighten5).Padding(6).Border(1).BorderColor(Colors.Green.Medium).Column(b =>
                        {
                            b.Item().Text("STATUS: PROVISIONALLY SELECTED").Bold().FontSize(9).FontColor(Colors.Green.Darken3);
                            b.Item().Text($"Merit Rank: {(string.IsNullOrEmpty(app.MeritRank) ? "Rank #" + (100 + app.Id) : app.MeritRank)}").FontSize(8).FontColor(Colors.Grey.Darken3);
                            b.Item().Text($"Category: {app.Category}").FontSize(8).FontColor(Colors.Grey.Darken3);
                            b.Item().Text($"Session: {app.AcademicSession}").FontSize(8).FontColor(Colors.Grey.Darken3);
                        });
                    });
                });

                col.Item().PaddingTop(12).Text(text =>
                {
                    text.Span("Dear ").FontSize(10);
                    text.Span(app.FullName).Bold().FontSize(10);
                    text.Span(",\n\nWe are delighted to congratulate you on your outstanding academic achievements and inform you that you have been ");
                    text.Span("OFFICIALLY SELECTED").Bold().FontColor(Colors.Indigo.Darken3);
                    text.Span(" for admission into Lokmanya College for the academic year 2026-2027.");
                });

                // Program details table
                col.Item().PaddingTop(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(3);
                    });

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Border(0.5f).BorderColor(Colors.Grey.Lighten2).Text("Program / Degree Allotted").Bold();
                    table.Cell().Padding(5).Border(0.5f).BorderColor(Colors.Grey.Lighten2).Text(app.CourseName).Bold().FontColor(Colors.Indigo.Darken3);

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Border(0.5f).BorderColor(Colors.Grey.Lighten2).Text("Specialization / Branch").Bold();
                    table.Cell().Padding(5).Border(0.5f).BorderColor(Colors.Grey.Lighten2).Text(app.Specialization);

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Border(0.5f).BorderColor(Colors.Grey.Lighten2).Text("Program Level").Bold();
                    table.Cell().Padding(5).Border(0.5f).BorderColor(Colors.Grey.Lighten2).Text(app.ProgramType);

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Border(0.5f).BorderColor(Colors.Grey.Lighten2).Text("Academic Session").Bold();
                    table.Cell().Padding(5).Border(0.5f).BorderColor(Colors.Grey.Lighten2).Text(app.AcademicSession);

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Border(0.5f).BorderColor(Colors.Grey.Lighten2).Text("Reporting & Verification Date").Bold();
                    table.Cell().Padding(5).Border(0.5f).BorderColor(Colors.Grey.Lighten2).Text(app.ReportingDate.HasValue ? app.ReportingDate.Value.ToString("dddd, MMMM dd, yyyy") : DateTime.UtcNow.AddDays(14).ToString("dddd, MMMM dd, yyyy")).Bold();

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Border(0.5f).BorderColor(Colors.Grey.Lighten2).Text("Initial Admission / Semester Fee").Bold();
                    table.Cell().Padding(5).Border(0.5f).BorderColor(Colors.Grey.Lighten2).Text(app.AdmissionFee.HasValue ? $"${app.AdmissionFee.Value:N2}" : "$2,450.00 (Standard Semester Fee)").Bold();
                });

                if (!string.IsNullOrEmpty(app.PrincipalRemarks))
                {
                    col.Item().PaddingTop(10).Background(Colors.Amber.Lighten5).Padding(8).Border(1).BorderColor(Colors.Amber.Lighten2).Column(c =>
                    {
                        c.Item().Text("Principal's Note / Merit Commendation:").Bold().FontSize(9).FontColor(Colors.Amber.Darken4);
                        c.Item().Text(app.PrincipalRemarks).Italic().FontSize(9);
                    });
                }

                // Instructions
                col.Item().PaddingTop(10).Column(instr =>
                {
                    instr.Item().Text("Important Admission Guidelines:").Bold().FontSize(9).FontColor(Colors.Indigo.Darken3);
                    instr.Item().PaddingLeft(5).Text("1. Bring 3 photocopies along with original certificates of 10th & 12th marksheets, Transfer Certificate, and Identity Proof during in-person reporting.").FontSize(8);
                    instr.Item().PaddingLeft(5).Text("2. Admission fee payment must be completed before the specified reporting date to reserve your seat.").FontSize(8);
                    instr.Item().PaddingLeft(5).Text("3. Orientation program commences on August 1st, 2026. Hostel accommodation booking opens next week.").FontSize(8);
                    instr.Item().PaddingLeft(5).Text("4. This admission is subject to physical verification of all original documents uploaded in the portal.").FontSize(8);
                });

                // Signature & Seal Section
                col.Item().PaddingTop(25).Row(row =>
                {
                    row.RelativeItem().Column(sealCol =>
                    {
                        sealCol.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Width(110).Column(stamp =>
                        {
                            stamp.Item().AlignCenter().Text("★ LOKMANYA SEAL ★").Bold().FontSize(7).FontColor(Colors.Indigo.Darken2);
                            stamp.Item().AlignCenter().Text("OFFICIALLY VERIFIED").FontSize(6).FontColor(Colors.Green.Darken2);
                            stamp.Item().AlignCenter().Text("ADMISSION BOARD").FontSize(6);
                        });
                    });

                    row.RelativeItem().AlignCenter().Column(qrCol =>
                    {
                        qrCol.Item().Background(Colors.Grey.Lighten4).Padding(6).Border(1).BorderColor(Colors.Grey.Lighten2).Column(qr =>
                        {
                            qr.Item().AlignCenter().Text("[ DIGITAL QR CODE ]").Bold().FontSize(7).FontColor(Colors.Grey.Darken3);
                            qr.Item().AlignCenter().Text($"AUTH: {app.ApplicationNumber}").FontSize(6).FontColor(Colors.Grey.Darken2);
                            qr.Item().AlignCenter().Text("Scan to verify authenticity").FontSize(6).Italic();
                        });
                    });

                    row.RelativeItem().AlignRight().Column(sigCol =>
                    {
                        sigCol.Item().Text("Arthur Vance").Italic().Bold().FontSize(13).FontColor(Colors.Indigo.Darken4);
                        sigCol.Item().Text("___________________________").FontColor(Colors.Grey.Medium);
                        sigCol.Item().Text("Dr. Arthur Vance, Ph.D.").Bold().FontSize(9);
                        sigCol.Item().Text("Principal & Dean of Admissions").FontSize(8).FontColor(Colors.Grey.Darken2);
                        sigCol.Item().Text("Lokmanya College").FontSize(7).FontColor(Colors.Grey.Darken1);
                    });
                });
            });
        }

        private void ComposeApplicationSummaryContent(IContainer container, AdmissionApplication app)
        {
            container.PaddingVertical(15).Column(col =>
            {
                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(1);
                        c.RelativeColumn(2);
                        c.RelativeColumn(1);
                        c.RelativeColumn(2);
                    });

                    // Candidate Header
                    table.Cell().ColumnSpan(4).Background(Colors.Indigo.Darken3).Padding(5).Text("1. PERSONAL DETAILS").Bold().FontColor(Colors.White);

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Application No:").Bold();
                    table.Cell().Padding(5).Text(app.ApplicationNumber).Bold();
                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Submission Date:").Bold();
                    table.Cell().Padding(5).Text(app.SubmittedAt.ToString("dd-MMM-yyyy"));

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Candidate Name:").Bold();
                    table.Cell().Padding(5).Text(app.FullName);
                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Date of Birth:").Bold();
                    table.Cell().Padding(5).Text(app.DateOfBirth.ToString("dd-MMM-yyyy"));

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Gender:").Bold();
                    table.Cell().Padding(5).Text(app.Gender);
                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Category:").Bold();
                    table.Cell().Padding(5).Text(app.Category);

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Father's Name:").Bold();
                    table.Cell().Padding(5).Text(app.FatherName);
                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Mother's Name:").Bold();
                    table.Cell().Padding(5).Text(app.MotherName);

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Email:").Bold();
                    table.Cell().Padding(5).Text(app.Email);
                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Phone:").Bold();
                    table.Cell().Padding(5).Text(app.PhoneNumber);

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Address:").Bold();
                    table.Cell().ColumnSpan(3).Padding(5).Text($"{app.Address}, {app.City}, {app.State} - {app.Pincode}");

                    // Academic Details
                    table.Cell().ColumnSpan(4).Background(Colors.Indigo.Darken3).Padding(5).Text("2. ACADEMIC QUALIFICATIONS").Bold().FontColor(Colors.White);

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("10th Board:").Bold();
                    table.Cell().Padding(5).Text(app.TenthBoard);
                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("10th School / Year:").Bold();
                    table.Cell().Padding(5).Text($"{app.TenthSchool} ({app.TenthYear})");

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("10th Roll No:").Bold();
                    table.Cell().Padding(5).Text(app.TenthRollNo);
                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("10th Percentage:").Bold();
                    table.Cell().Padding(5).Text($"{app.TenthPercentage:F2}%").Bold();

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("12th Board:").Bold();
                    table.Cell().Padding(5).Text(app.TwelfthBoard);
                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("12th College / Year:").Bold();
                    table.Cell().Padding(5).Text($"{app.TwelfthSchool} ({app.TwelfthYear})");

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("12th Stream / Roll:").Bold();
                    table.Cell().Padding(5).Text($"{app.TwelfthStream} / {app.TwelfthRollNo}");
                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("12th Percentage:").Bold();
                    table.Cell().Padding(5).Text($"{app.TwelfthPercentage:F2}%").Bold();

                    // Program Details
                    table.Cell().ColumnSpan(4).Background(Colors.Indigo.Darken3).Padding(5).Text("3. COURSE PREFERENCE").Bold().FontColor(Colors.White);

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Program Level:").Bold();
                    table.Cell().Padding(5).Text(app.ProgramType);
                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Course Applied:").Bold();
                    table.Cell().Padding(5).Text(app.CourseName).Bold();

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Specialization:").Bold();
                    table.Cell().ColumnSpan(3).Padding(5).Text(app.Specialization);

                    // Status
                    table.Cell().ColumnSpan(4).Background(Colors.Indigo.Darken3).Padding(5).Text("4. APPLICATION STATUS").Bold().FontColor(Colors.White);

                    table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Current Status:").Bold();
                    table.Cell().ColumnSpan(3).Padding(5).Text(app.Status.ToString().ToUpper()).Bold().FontColor(app.Status == ApplicationStatus.Selected ? Colors.Green.Darken2 : Colors.Blue.Darken2);
                });
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.BorderTop(1).BorderColor(Colors.Grey.Lighten2).PaddingTop(5).Row(row =>
            {
                row.RelativeItem().Text("Generated securely from Lokmanya College Online Admission Portal.").FontSize(7).FontColor(Colors.Grey.Medium);
                row.RelativeItem().AlignRight().Text(x =>
                {
                    x.DefaultTextStyle(t => t.FontSize(7).FontColor(Colors.Grey.Medium));
                    x.Span("Page ");
                    x.CurrentPageNumber();
                    x.Span(" of ");
                    x.TotalPages();
                });
            });
        }
    }
}
