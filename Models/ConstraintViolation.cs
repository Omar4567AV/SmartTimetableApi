using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class ConstraintViolation
{
    public int ViolationId { get; set; }

    public int? RequestId { get; set; }

    public string ViolationMessage { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual TimetableGenerationRequest? Request { get; set; }
}
