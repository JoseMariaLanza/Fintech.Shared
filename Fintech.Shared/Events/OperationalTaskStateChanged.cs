using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fintech.Shared.Events
{
    public sealed record OperationalTaskStateChanged(
        Guid OperationalTaskId,
        Guid? SourceTaskId,
        string PreviousStatus,
        string NewStatus,
        Guid TransitionedByUserId,
        string? Reason,
        DateTime OccurredAt
    );
}
