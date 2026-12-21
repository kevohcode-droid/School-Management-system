using Microsoft.EntityFrameworkCore;
using SchoolErp.Application.Common.Interfaces;
using SchoolErp.Application.DTOs;
using SchoolErp.Application.Interfaces;
using SchoolErp.Domain.Enums.FeePayments;

namespace SchoolErp.Application.Services;

public sealed class FeePaymentService : IFeePaymentService
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;

    public FeePaymentService(IApplicationDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<FeePaymentStatusDto>> GetStudentPaymentStatusesAsync(
        Guid tenantId,
        PaymentStatus? filter = null,
        CancellationToken cancellationToken = default)
    {
        EnsureCurrentTenant(tenantId);

        var students = await _db.Students
            .AsNoTracking()
            .Select(student => new
            {
                student.Id,
                student.FirstName,
                student.LastName,
                student.AdmissionNumber,
                ClassName = student.Section == null ? null : student.Section.Name,
                TotalFees = student.FeeInvoices.Sum(invoice =>
                    (decimal?)(invoice.Amount - invoice.DiscountAmount)) ?? 0m,
                AmountPaid = student.FeeInvoices
                    .SelectMany(invoice => invoice.PaymentTransactions)
                    .Where(payment => payment.Status == SchoolErp.Domain.Enums.PaymentStatus.Completed)
                    .Sum(payment => (decimal?)payment.Amount) ?? 0m,
                LastPaymentDate = student.FeeInvoices
                    .SelectMany(invoice => invoice.PaymentTransactions)
                    .Where(payment => payment.Status == SchoolErp.Domain.Enums.PaymentStatus.Completed)
                    .Max(payment => (DateTime?)payment.PaymentDateUtc)
            })
            .OrderBy(student => student.LastName)
            .ThenBy(student => student.FirstName)
            .ToListAsync(cancellationToken);

        var statuses = students.Select(student =>
        {
            var status = GetStatus(student.AmountPaid, student.TotalFees);
            return new FeePaymentStatusDto
            {
                StudentId = student.Id,
                StudentName = $"{student.FirstName} {student.LastName}".Trim(),
                AdmissionNumber = student.AdmissionNumber,
                ClassName = student.ClassName,
                TotalFees = student.TotalFees,
                AmountPaid = student.AmountPaid,
                Balance = student.TotalFees - student.AmountPaid,
                Status = status,
                LastPaymentDate = student.LastPaymentDate
            };
        });

        return (filter.HasValue
                ? statuses.Where(student => student.Status == filter.Value)
                : statuses)
            .ToList();
    }

    public async Task<PaymentSummaryDto> GetPaymentSummaryAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        var students = await GetStudentPaymentStatusesAsync(tenantId, cancellationToken: cancellationToken);

        return new PaymentSummaryDto
        {
            TotalStudents = students.Count,
            PaidCount = students.Count(student => student.Status == PaymentStatus.Paid),
            PartiallyPaidCount = students.Count(student => student.Status == PaymentStatus.PartiallyPaid),
            UnpaidCount = students.Count(student => student.Status == PaymentStatus.Unpaid),
            TotalExpected = students.Sum(student => student.TotalFees),
            TotalCollected = students.Sum(student => student.AmountPaid),
            TotalOutstanding = students.Sum(student => student.Balance)
        };
    }

    private void EnsureCurrentTenant(Guid tenantId)
    {
        if (tenantId == Guid.Empty || _currentUser.TenantId != tenantId)
        {
            throw new UnauthorizedAccessException("The requested tenant does not match the authenticated tenant.");
        }
    }

    private static PaymentStatus GetStatus(decimal amountPaid, decimal totalFees)
    {
        if (amountPaid >= totalFees)
        {
            return PaymentStatus.Paid;
        }

        return amountPaid > 0 ? PaymentStatus.PartiallyPaid : PaymentStatus.Unpaid;
    }
}
