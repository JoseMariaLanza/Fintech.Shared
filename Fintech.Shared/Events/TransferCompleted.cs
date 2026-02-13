namespace Fintech.Shared.Events
{
    public sealed record TransferCompleted(
        Guid TransferId,
        Guid FromAccountId,
        Guid ToAccountId,
        decimal Amount,
        DateTime OccurredAt
    );
}
