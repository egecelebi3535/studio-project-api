using System.Globalization;
using StudioManagement.Models;
using StudioManagement.Services;

namespace StudioManagement.Repositories;

// Veritabanı olmadan çalışabilmek için örnek kayıtları uygulama belleğinde tutar.
public class MockStudioRepository : IStudioRepository
{
    private readonly object gate = new();
    private readonly List<Room> rooms = [new(1, "Salon 1"), new(2, "Salon 2"), new(3, "Salon 3")];
    private readonly List<Trainer> trainers = [new(1, "Ece", 600), new(2, "Deniz", 550), new(3, "Ada", 650), new(4, "Can", 500)];
    private readonly List<LessonType> lessonTypes = [new(1, "Reformer"), new(2, "Mat Pilates"), new(3, "Yoga")];
    private readonly List<Member> members = Enumerable.Range(1, 12)
        .Select(id => new Member(id, $"Örnek Üye {id:00}", 1800)).ToList();
    private readonly List<Enrollment> enrollments = Enumerable.Range(1, 12)
        .Select(id => new Enrollment(id, (id - 1) % 3 + 1)).ToList();
    private readonly List<Session> sessions;
    private readonly List<MembershipDue> dues;
    private readonly List<(int SessionId, int MemberId)> sessionMembers = [(1, 1), (1, 2), (2, 3)];
    private int nextSessionId = 5;
    private int nextMemberId = 13;
    private int nextRoomId = 4;
    private int nextTrainerId = 5;
    private int nextLessonTypeId = 4;
    private readonly StudioClock clock;
    private readonly bool dailyDemoDates;
    private readonly DateOnly seedDate;

    public MockStudioRepository(StudioClock clock, bool dailyDemoDates = false)
    {
        this.clock = clock;
        this.dailyDemoDates = dailyDemoDates;
        var today = clock.Today;
        seedDate = today;
        sessions = [
            new(1, today, new TimeOnly(17, 0), 1, 1, 1),
            new(2, today, new TimeOnly(18, 0), 2, 2, 2),
            new(3, today.AddDays(1), new TimeOnly(10, 0), 3, 3, 3),
            new(4, today.AddDays(-1), new TimeOnly(16, 0), 1, 1, 4)
        ];
        var period = today.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        dues = [new(1, period, 1800, true, today), new(2, period, 1800, false)];
    }

    // Kopya listeler ve değiştirilemez record'lar, verinin dışarıdan değiştirilmesini önler.

    // Salon, eğitmen ve ders türü
    public IReadOnlyList<Room> GetRooms() { lock (gate) return rooms.ToArray(); }
    public IReadOnlyList<LessonType> GetLessonTypes() { lock (gate) return lessonTypes.ToArray(); }
    public IReadOnlyList<Trainer> GetTrainers() { lock (gate) return trainers.ToArray(); }
    public Trainer? GetTrainer(int id) { lock (gate) return trainers.Find(x => x.Id == id); }
    public void UpdateTrainer(Trainer trainer)
    {
        lock (gate) trainers[trainers.FindIndex(x => x.Id == trainer.Id)] = trainer;
    }

    // Salon ekleme / ad güncelleme / silme
    public Room AddRoom(string name)
    {
        lock (gate) { var room = new Room(nextRoomId++, name); rooms.Add(room); return room; }
    }
    public void UpdateRoomName(int id, string name)
    {
        lock (gate) { var i = rooms.FindIndex(x => x.Id == id); rooms[i] = rooms[i] with { Name = name }; }
    }
    public void DeleteRoom(int id) { lock (gate) rooms.RemoveAll(x => x.Id == id); }

    // Eğitmen ekleme / ad güncelleme / silme
    public Trainer AddTrainer(string name, decimal hourlyFee)
    {
        lock (gate) { var trainer = new Trainer(nextTrainerId++, name, hourlyFee); trainers.Add(trainer); return trainer; }
    }
    public void UpdateTrainerName(int id, string name)
    {
        lock (gate) { var i = trainers.FindIndex(x => x.Id == id); trainers[i] = trainers[i] with { Name = name }; }
    }
    public void DeleteTrainer(int id) { lock (gate) trainers.RemoveAll(x => x.Id == id); }

    // Ders türü ekleme / ad güncelleme / silme
    public LessonType AddLessonType(string name)
    {
        lock (gate) { var lesson = new LessonType(nextLessonTypeId++, name); lessonTypes.Add(lesson); return lesson; }
    }
    public void UpdateLessonTypeName(int id, string name)
    {
        lock (gate) { var i = lessonTypes.FindIndex(x => x.Id == id); lessonTypes[i] = lessonTypes[i] with { Name = name }; }
    }
    public void DeleteLessonType(int id)
    {
        lock (gate)
        {
            enrollments.RemoveAll(x => x.LessonTypeId == id); // üyelerin bu derse ait seçimleri
            lessonTypes.RemoveAll(x => x.Id == id);
        }
    }

    // Ders programı
    public IReadOnlyList<Session> GetSessions(DateOnly? date = null, int? roomId = null)
    {
        lock (gate) return sessions.Select(x => dailyDemoDates
            ? x with { Date = clock.Today.AddDays(x.Date.DayNumber - seedDate.DayNumber) } : x)
            .Where(x => (!date.HasValue || x.Date == date) &&
            (!roomId.HasValue || x.RoomId == roomId)).OrderBy(x => x.Date).ThenBy(x => x.Time).ThenBy(x => x.Id).ToArray();
    }
    public Session? GetSession(int id) { lock (gate) return sessions.Find(x => x.Id == id); }
    public Session AddSession(Session session)
    {
        lock (gate)
        {
            var saved = session with { Id = nextSessionId++ };
            sessions.Add(saved);
            return saved;
        }
    }
    public void UpdateSession(Session session)
    {
        lock (gate) sessions[sessions.FindIndex(x => x.Id == session.Id)] = session;
    }
    public void DeleteSession(int id)
    {
        lock (gate)
        {
            sessionMembers.RemoveAll(x => x.SessionId == id); // oturuma kayıtlı üyeler
            sessions.RemoveAll(x => x.Id == id);
        }
    }

    // Üye–oturum kayıtları
    public IReadOnlyList<int> GetSessionMemberIds(int sessionId)
    {
        lock (gate) return sessionMembers.Where(x => x.SessionId == sessionId).Select(x => x.MemberId).ToArray();
    }
    public void AddSessionMember(int sessionId, int memberId) { lock (gate) sessionMembers.Add((sessionId, memberId)); }
    public void RemoveSessionMember(int sessionId, int memberId)
    {
        lock (gate) sessionMembers.RemoveAll(x => x.SessionId == sessionId && x.MemberId == memberId);
    }

    // Üye ve aylık aidat tutarı
    public IReadOnlyList<Member> GetMembers() { lock (gate) return members.ToArray(); }
    public Member? GetMember(int id) { lock (gate) return members.Find(x => x.Id == id); }
    public Member AddMember(string name)
    {
        lock (gate)
        {
            var member = new Member(nextMemberId++, name, 0);
            members.Add(member);
            return member;
        }
    }
    public void UpdateMemberName(int id, string name)
    {
        lock (gate)
        {
            var index = members.FindIndex(x => x.Id == id);
            members[index] = members[index] with { Name = name };
        }
    }
    public void UpdateMonthlyFee(int id, decimal amount)
    {
        lock (gate)
        {
            var index = members.FindIndex(x => x.Id == id);
            members[index] = members[index] with { MonthlyFee = amount };
        }
    }

    // Üyeyi bellekteki listelerden siler: önce ders kayıtları ve aidatlar, en son üyenin kendisi.
    public void DeleteMember(int id)
    {
        // Aynı anda gelen iki istek listeleri bozmasın diye kilitler.
        lock (gate)
        {
            sessionMembers.RemoveAll(x => x.MemberId == id); // üyenin oturum kayıtları
            enrollments.RemoveAll(x => x.MemberId == id); // üyenin ders kayıtları
            dues.RemoveAll(x => x.MemberId == id);        // üyenin aidatları
            members.RemoveAll(x => x.Id == id);           // üyenin kendisi
        }
    }

    // Üye ders kayıtları
    public IReadOnlyList<Enrollment> GetEnrollments(int memberId)
    {
        lock (gate) return enrollments.Where(x => x.MemberId == memberId).ToArray();
    }
    public void ReplaceEnrollments(int memberId, IReadOnlyList<int> lessonTypeIds)
    {
        lock (gate)
        {
            enrollments.RemoveAll(x => x.MemberId == memberId);
            enrollments.AddRange(lessonTypeIds.Select(id => new Enrollment(memberId, id)));
        }
    }

    // Aylık ödeme kayıtları
    public MembershipDue? GetDue(int memberId, string period)
    {
        lock (gate) return dues.Find(x => x.MemberId == memberId && x.Period == period);
    }
    public void SaveDue(MembershipDue due)
    {
        lock (gate)
        {
            dues.RemoveAll(x => x.MemberId == due.MemberId && x.Period == due.Period);
            dues.Add(due);
        }
    }
    public void DeleteDue(int memberId, string period)
    {
        lock (gate) dues.RemoveAll(x => x.MemberId == memberId && x.Period == period);
    }

    // Raporlar
    public IReadOnlyList<MembershipDue> GetDues(string period)
    {
        lock (gate) return dues.Where(x => x.Period == period).ToArray();
    }
    public CollectionSummary GetCollectionSummary(DateOnly weekStart, DateOnly weekEnd, DateOnly monthStart, DateOnly monthEnd, string period)
    {
        lock (gate)
        {
            var week = dues.Where(x => x.IsPaid && x.PaidAt >= weekStart && x.PaidAt <= weekEnd).ToArray();
            var month = dues.Where(x => x.IsPaid && x.PaidAt >= monthStart && x.PaidAt <= monthEnd).ToArray();
            var pendingMonth = dues.Where(x => !x.IsPaid && x.Period == period).ToArray();
            var pendingAll = dues.Where(x => !x.IsPaid).ToArray();
            return new CollectionSummary(
                week.Sum(x => x.Amount), week.Length,
                month.Sum(x => x.Amount), month.Length,
                pendingMonth.Sum(x => x.Amount), pendingMonth.Length,
                pendingAll.Sum(x => x.Amount), pendingAll.Length);
        }
    }
}
