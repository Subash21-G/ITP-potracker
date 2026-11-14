using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POTracker.Contracts.Api;
using POTracker.Controllers.Api;
using POTracker.Data;
using POTracker.Models;
using POTracker.Services;

namespace POTracker.UnitTests;

public sealed class PurchaseOrderValueSummaryTests
{
    [Fact]
    public async Task ListValuesReflectPartialDispatchAndAppliedPoFilter()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        await using var context = new ApplicationDbContext(options);
        context.PurchaseOrders.AddRange(
            new PurchaseOrder
            {
                PONumber = "PO-ONE",
                Purchaser = new Purchaser { PurchaserName = "Buyer" },
                Materials = new List<Material>
                {
                    new() { Qty = 10m, DispatchQty = 4m, PendingQty = 6m, TotalValue = 1000m },
                    new() { Qty = 5m, DispatchQty = 5m, PendingQty = 0m, TotalValue = 250m }
                }
            },
            new PurchaseOrder
            {
                PONumber = "PO-TWO",
                Purchaser = new Purchaser { PurchaserName = "Buyer" },
                Materials = new List<Material>
                {
                    new() { Qty = 3m, DispatchQty = 0m, PendingQty = 3m, TotalValue = 300m }
                }
            });
        await context.SaveChangesAsync();

        var controller = new PurchaseOrdersApiController(
            context, new PrivateDocumentReferenceService());
        var result = await controller.Index(
            search: "PO-ONE", handler: null,
            poDateFrom: null, poDateTo: null,
            poReceivedDateFrom: null, poReceivedDateTo: null,
            status: null, materialStatus: null,
            minMaterials: null, maxMaterials: null,
            minPoQuantity: null, maxPoQuantity: null,
            minPoValue: null, maxPoValue: null,
            minDispatchBalance: null, maxDispatchBalance: null,
            deliveryDateFrom: null, deliveryDateTo: null,
            pdfAvailability: null, excelFilters: null,
            sortColumn: null, sortDirection: null);

        var response = Assert.IsType<PurchaseOrderListResponseDto>(
            Assert.IsType<OkObjectResult>(result.Result).Value);
        var item = Assert.Single(response.Items);
        Assert.Equal(1250m, item.TotalMaterialValue);
        Assert.Equal(650m, item.TotalDispatchedValue);
        Assert.Equal(600m, item.TotalPendingValue);
        Assert.Equal(item.TotalMaterialValue,
            item.TotalDispatchedValue + item.TotalPendingValue);
        Assert.Equal(item.TotalMaterialValue, response.Summary.TotalMaterialValue);
        Assert.Equal(item.TotalDispatchedValue, response.Summary.TotalDispatchedValue);
        Assert.Equal(item.TotalPendingValue, response.Summary.TotalPendingValue);
    }
}
