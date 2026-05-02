using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class AlgorithmLog
{
    public int LogId { get; set; }

    public int? RequestId { get; set; }

    public string LogMessage { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual TimetableGenerationRequest? Request { get; set; }
}
