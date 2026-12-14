using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POTracker.Contracts.Api;
using POTracker.Data;
using POTracker.Security;

namespace POTracker.Controllers.Api;

[ApiController]
[Route("api/quotation-integration/mastersheet")]
public sealed class QuotationMastersheetApiController(ApplicationDbContext database) : ControllerBase
{
    [HttpGet("process-options")]
    [QuotationIntegration]
    public async Task<ActionResult<IReadOnlyList<MasterSheetProcessOptionDto>>> GetProcessOptions(
        CancellationToken cancellationToken)
    {
        var options = await database.MasterSheetProcessOptions
            .AsNoTracking()
            .OrderBy(option => option.CreatedDate)
            .ThenBy(option => option.Id)
            .Select(option => new MasterSheetProcessOptionDto
            {
                Id = option.Id,
                ProcessName = option.ProcessName,
                VendorName = option.VendorName ?? string.Empty,
                Source = option.Source
            })
            .ToListAsync(cancellationToken);

        return Ok(options);
    }
}
