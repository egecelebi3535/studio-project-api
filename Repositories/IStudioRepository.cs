using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Veri okumak veya yazmak için hangi metotların kullanılacağını tanımlar.
// Servis aynı metotları çağırır; verinin bellekten mi veritabanından mı geldiğini bilmez.
public interface IStudioRepository
{
    // Salon, eğitmen ve ders türü
    IReadOnlyList<Room> GetRooms();
    IReadOnlyList<Trainer> GetTrainers();
    Trainer? GetTrainer(int id);
    void UpdateTrainer(Trainer trainer);
    IReadOnlyList<LessonType> GetLessonTypes();

    // Salon, eğitmen ve ders türü ekleme / ad güncelleme / silme
    Room AddRoom(string name);
    void UpdateRoomName(int id, string name);
    void DeleteRoom(int id);
    Trainer AddTrainer(string name, decimal hourlyFee);
    void UpdateTrainerName(int id, string name);
    void DeleteTrainer(int id);
    LessonType AddLessonType(string name);
    void UpdateLessonTypeName(int id, string name);
    // Ders türü silinince üyelerin o derse ait seçimleri de kaldırılır.
    void DeleteLessonType(int id);

    // Ders programı
    IReadOnlyList<Session> GetSessions(DateOnly? date = null, int? roomId = null);
    Session? GetSession(int id);
    Session AddSession(Session session);
    void UpdateSession(Session session);
    // Oturumu id ile siler (oturuma bağlı başka kayıt yoktur).
    void DeleteSession(int id);

    // Üye–oturum kayıtları (oturuma katılacak üyeler)
    IReadOnlyList<int> GetSessionMemberIds(int sessionId);
    void AddSessionMember(int sessionId, int memberId);
    void RemoveSessionMember(int sessionId, int memberId);

    // Üye ve aylık aidat tutarı
    IReadOnlyList<Member> GetMembers();
    Member? GetMember(int id);
    Member AddMember(string name);
    void UpdateMemberName(int id, string name);
    void UpdateMonthlyFee(int id, decimal amount);

    // Üyeyi ve ona bağlı ders kayıtlarıyla aidatlarını id ile siler (aynı adlı başka üyeler etkilenmez).
    void DeleteMember(int id);

    // Üye ders kayıtları
    IReadOnlyList<Enrollment> GetEnrollments(int memberId);
    void ReplaceEnrollments(int memberId, IReadOnlyList<int> lessonTypeIds);

    // Aylık ödeme kayıtları
    MembershipDue? GetDue(int memberId, string period);
    void SaveDue(MembershipDue due);
    // Üyenin yalnızca seçilen döneme ait aidat kaydını siler; üye ve diğer dönemler korunur.
    void DeleteDue(int memberId, string period);

    // Raporlar: bir dönemin aidat kayıtları ve tarih aralığına göre toplamlar
    IReadOnlyList<MembershipDue> GetDues(string period);
    CollectionSummary GetCollectionSummary(DateOnly weekStart, DateOnly weekEnd, DateOnly monthStart, DateOnly monthEnd, string period);
}
