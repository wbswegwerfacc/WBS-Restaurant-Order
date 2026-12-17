using RestaurantApi.Dtos;
using RestaurantApi.Services;

namespace RestaurantApi.Endpoints;

public static class ReportEndpoints
{
    public static IEndpointRouteBuilder MapReportEndpoints(this IEndpointRouteBuilder app)
    {
        // Gruppiert Auswertungs-Endpunkte unter /reports
        var group = app.MapGroup("/reports").WithTags("Reports");

        group.MapGet("/daily", async (DateOnly? date, ReportService service, CancellationToken ct) =>
        {
            // Ohne ?date=... wird automatisch das heutige UTC-Datum verwendet
            var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
            var report = await service.GetDailyReportAsync(targetDate, ct);
            return Results.Ok(report);
        })
        .WithName("GetDailyReport")
        .WithSummary("Get daily order count, total revenue, and top 3 items for a given date (YYYY-MM-DD)")
        .Produces<DailyReportDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest);

        return app;
    }
}
