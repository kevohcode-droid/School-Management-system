using SchoolErp.Domain.Enums.FeePayments;

namespace SchoolErp.Application.DTOs;

public sealed class FeePaymentStatusDto
{
    public Guid StudentId { get; init; }
    public string StudentName { get; init; } = string.Empty;
    public string AdmissionNumber { get; init; } = string.Empty;
    public string? ClassName { get; init; }
    public decimal TotalFees { get; init; }
    public decimal AmountPaid { get; init; }
    public decimal Balance { get; init; }
    public PaymentStatus Status { get; init; }
    public DateTime? LastPaymentDate { get; init; }
}
