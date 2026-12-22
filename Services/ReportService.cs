using System.ComponentModel.DataAnnotations;
using System.Globalization;
using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Tahsilat raporunu ve aylık aidat takibini hazırlar. Toplamlar gerçek kayıtlardan, API'de hesaplanır.
public class ReportService(IStudioRepository repository, StudioClock clock)
{
    // Seçilen günün haftası (Pazartesi-Pazar) ve ayı için tahsilat ile bekleyen aidat toplamları.
    public CollectionReportDto GetCollectionReport(DateOnly? date)
    {
        var day = date ?? clock.Today;
        var weekStart = day.AddDays(-(((int)day.DayOfWeek + 6) % 7)); // haftanın pazartesisi
        var weekEnd = weekStart.AddDays(6);
        var monthStart = new DateOnly(day.Year, day.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);
        var period = day.ToString("yyyy-MM", CultureInfo.InvariantCulture);

        var s = repository.GetCollectionSummary(weekStart, weekEnd, monthStart, monthEnd, period);
        return new CollectionReportDto(weekStart, weekEnd, period,
            s.WeeklyCollected, s.WeeklyPaidCount,
            s.MonthlyCollected, s.MonthlyPaidCount,
            s.MonthlyPending, s.MonthlyPendingCount,
            s.TotalPending, s.TotalPendingCount, "TRY");
    }

    // Aidat takibi: seçilen dönemde her üyenin aidatı ödendi mi, bekliyor mu, hiç kaydedilmedi mi?
    public IReadOnlyList<DueStatusDto> GetDuesStatus(string? period)
    {
        var selected = string.IsNullOrWhiteSpace(period)
            ? clock.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture)
            : period;
        if (selected.Length != 7 || !DateOnly.TryParseExact(selected + "-01", "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            throw new ValidationException("Dönem yyyy-MM biçiminde olmalıdır; örnek: 2026-12.");

        var dues = repository.GetDues(selected).ToDictionary(x => x.MemberId);
        return repository.GetMembers()
            .Select(member => dues.TryGetValue(member.Id, out var due)
                ? new DueStatusDto(member.Id, member.Name, selected, due.Amount, due.IsPaid, true, due.PaidAt)
                : new DueStatusDto(member.Id, member.Name, selected, member.MonthlyFee, false, false, null))
            .ToArray();
    }
}
