using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fintech.Shared.Events
{
    public sealed record OperationalNotificationRequested(
      Guid OperationalTaskId,
      string TaskType,
      string Title,
      string? Description,
      string NotificationType,
      string Message,
      string AudienceType,
      string? TargetScope,
      string Priority,
      DateTime OccurredAt
  );
}
