using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class TimetableGenerationRequest
{
    public int RequestId { get; set; }

    public DateTime? RequestedAt { get; set; }

    public string? Status { get; set; }

    public string? Notes { get; set; }

    public virtual ICollection<AlgorithmLog> AlgorithmLogs { get; set; } = new List<AlgorithmLog>();

    public virtual ICollection<ConstraintViolation> ConstraintViolations { get; set; } = new List<ConstraintViolation>();
}
