using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fintech.Shared.Events
{
    public sealed record OperationalTaskSubmitted(
        Guid SourceTaskId,
        string TaskType,
        string Title,
        string? Description,
        Guid CreatedByUserId,
        int RequestedByUserTypeId,
        string ExecutionMode,
        DateTime ScheduleAt,
        string? RecurrenceRule,
        string AudienceType,
        string? TargetScope,
        bool RequiresNotification,
        string? NotificationPolicy,
        string Priority,
        string? ExecutionPolicy,
        DateTime OccurredAt
    );
}
