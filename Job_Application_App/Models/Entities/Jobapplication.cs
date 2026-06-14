using System;
using System.Collections.Generic;

namespace Job_Application_App.Models.Entities;

public partial class Jobapplication
{
    public int JobId { get; set; }

    public int UserId { get; set; }

    public string? Company { get; set; }

    public string? JobTitle { get; set; }

    public DateOnly? DateApplied { get; set; }

    public string? ResumeUsed { get; set; }

    public string? CoverLetter { get; set; }

    public string? ContactName { get; set; }

    public string? SourceFound { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
