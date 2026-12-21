using SchoolErp.Application.DTOs;
using SchoolErp.Domain.Enums.FeePayments;

namespace SchoolErp.Application.Interfaces;

public interface IFeePaymentService
{
    Task<IReadOnlyList<FeePaymentStatusDto>> GetStudentPaymentStatusesAsync(
        Guid tenantId,
        PaymentStatus? filter = null,
        CancellationToken cancellationToken = default);

    Task<PaymentSummaryDto> GetPaymentSummaryAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default);
}
