using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolErp.Application.Common.Interfaces;
using SchoolErp.Application.Interfaces;
using SchoolErp.Domain.Common;
using SchoolErp.Domain.Enums.FeePayments;

namespace SchoolErp.WebAPI.Controllers;

[ApiController]
[Route("api/fee-payment")]
[Authorize(Roles = $"{Roles.Admin},{Roles.Accountant},{Roles.SuperAdmin}")]
public sealed class FeePaymentController : ControllerBase
{
    private readonly IFeePaymentService _feePaymentService;
    private readonly ICurrentUser _currentUser;

    public FeePaymentController(IFeePaymentService feePaymentService, ICurrentUser currentUser)
    {
        _feePaymentService = feePaymentService;
        _currentUser = currentUser;
    }

    [HttpGet("status")]
    public async Task<IActionResult> GetStudentPaymentStatuses(
        [FromQuery] PaymentStatus? filter,
        CancellationToken cancellationToken)
    {
        if (_currentUser.TenantId is not { } tenantId || tenantId == Guid.Empty)
        {
            return Unauthorized(new { message = "Tenant information is required." });
        }

        var statuses = await _feePaymentService.GetStudentPaymentStatusesAsync(
            tenantId, filter, cancellationToken);
        return Ok(statuses);
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetPaymentSummary(CancellationToken cancellationToken)
    {
        if (_currentUser.TenantId is not { } tenantId || tenantId == Guid.Empty)
        {
            return Unauthorized(new { message = "Tenant information is required." });
        }

        var summary = await _feePaymentService.GetPaymentSummaryAsync(tenantId, cancellationToken);
        return Ok(summary);
    }
}
