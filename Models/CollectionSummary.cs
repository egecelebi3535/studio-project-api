namespace StudioManagement.Models;

// Rapor için veritabanında tek sorguda hesaplanan tahsilat ve bekleyen aidat toplamları.
public record CollectionSummary(
    decimal WeeklyCollected, int WeeklyPaidCount,
    decimal MonthlyCollected, int MonthlyPaidCount,
    decimal MonthlyPending, int MonthlyPendingCount,
    decimal TotalPending, int TotalPendingCount);
