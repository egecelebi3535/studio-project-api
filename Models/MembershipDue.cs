namespace StudioManagement.Models;

// Üyenin belirli bir aya ait ödeme tutarını, ödeme durumunu ve ödendiği günü temsil eder.
// PaidAt, haftalık/aylık tahsilat raporu için eklendi; ödenmemiş kayıtta boştur.
public record MembershipDue(
    int MemberId,
    string Period,
    decimal Amount,
    bool IsPaid,
    DateOnly? PaidAt = null);
