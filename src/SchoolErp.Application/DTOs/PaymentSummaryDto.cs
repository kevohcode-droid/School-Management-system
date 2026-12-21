namespace SchoolErp.Application.DTOs;

public sealed class PaymentSummaryDto
{
    public int TotalStudents { get; init; }
    public int PaidCount { get; init; }
    public int PartiallyPaidCount { get; init; }
    public int UnpaidCount { get; init; }
    public decimal TotalExpected { get; init; }
    public decimal TotalCollected { get; init; }
    public decimal TotalOutstanding { get; init; }
}
