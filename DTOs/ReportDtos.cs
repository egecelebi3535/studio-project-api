using System.ComponentModel.DataAnnotations;

namespace StudioManagement.DTOs;

// Raporlar sayfasının özet kartları: tahsilat (ödenmiş) ve bekleyen (ödenmemiş) toplamlar ayrı tutulur.
public record CollectionReportDto(
    DateOnly WeekStart, DateOnly WeekEnd, string Month,
    decimal WeeklyCollected, int WeeklyPaidCount,
    decimal MonthlyCollected, int MonthlyPaidCount,
    decimal MonthlyPending, int MonthlyPendingCount,
    decimal TotalPending, int TotalPendingCount,
    string Currency);

// Seçilen ayda her üyenin aidat durumu (aidat takibi tablosu ve Excel aktarımı için).
public record DueStatusDto(
    int MemberId, string MemberName, string Period,
    decimal Amount, bool IsPaid, bool IsRecorded, DateOnly? PaidAt);

// Oturuma üye kaydetmek için gönderilen üye kimliği.
public class SessionMemberRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir üye seçin.")]
    public int MemberId { get; set; }
}
