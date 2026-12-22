using System.ComponentModel.DataAnnotations;
using System.Globalization;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Programı filtreler, yeni oturumun tarihini ve ilişkili kayıtlarını doğrular.
public class SessionService(IStudioRepository repository, StudioClock clock)
{
    public IReadOnlyList<TodaySessionDto> GetToday()
    {
        return repository.GetSessions(clock.Today)
            .Select(ToDto)
            .Select(x => new TodaySessionDto(x.Id, x.Time, x.Lesson, x.Room, x.Trainer))
            .ToArray();
    }

    public IReadOnlyList<SessionDto> GetSessions(DateOnly? date, int? roomId)
    {
        if (roomId.HasValue && roomId <= 0)
            throw new ValidationException("Salon kimliği pozitif olmalıdır.");
        if (roomId.HasValue && !repository.GetRooms().Any(x => x.Id == roomId))
            throw new KeyNotFoundException("Salon bulunamadı.");
        return repository.GetSessions(date, roomId).Select(ToDto).ToArray();
    }

    public SessionDto GetById(int id) => ToDto(repository.GetSession(id)
        ?? throw new KeyNotFoundException("Oturum bulunamadı."));

    public SessionDto Create(SessionRequest request)
    {
        var session = ValidateAndMap(0, request);
        return ToDto(repository.AddSession(session));
    }

    public SessionDto Update(int id, SessionRequest request)
    {
        if (repository.GetSession(id) is null) throw new KeyNotFoundException("Oturum bulunamadı.");
        var session = ValidateAndMap(id, request);
        repository.UpdateSession(session);
        return ToDto(session);
    }

    // Oturumu siler ve silinen oturumun bilgisini döndürür; oturum yoksa 404.
    public SessionDto Delete(int id)
    {
        var deleted = GetById(id);
        repository.DeleteSession(id);
        return deleted;
    }

    // Oturuma kayıtlı üyeleri listeler.
    public IReadOnlyList<LookupDto> GetMembers(int sessionId)
    {
        GetById(sessionId); // oturum yoksa 404
        return repository.GetSessionMemberIds(sessionId)
            .Select(id => repository.GetMember(id))
            .Where(member => member is not null)
            .Select(member => new LookupDto(member!.Id, member.Name))
            .ToArray();
    }

    // Üyeyi oturuma kaydeder. Aynı üye aynı oturuma iki kez kaydedilemez.
    public IReadOnlyList<LookupDto> AddMember(int sessionId, SessionMemberRequest request)
    {
        GetById(sessionId);
        // 1️⃣ 5 numaralı ders var mı? Yoksa hata (404), dur.
        if (repository.GetMember(request.MemberId) is null)
            throw new ValidationException("Seçilen üye mevcut değil.");
        // 2️⃣ üye var mı? Yoksa hata (400), dur.
        if (repository.GetSessionMemberIds(sessionId).Contains(request.MemberId))
            throw new ValidationException("Bu üye zaten bu oturuma kayıtlı.");
        // 3️⃣ üye zaten bu derste mi? Evetse hata (400), dur
        repository.AddSessionMember(sessionId, request.MemberId);
        return GetMembers(sessionId);
    }

    // Yanlış üye–oturum kaydını kaldırır. Üye, oturum ve diğer kayıtlar korunur.
    public IReadOnlyList<LookupDto> RemoveMember(int sessionId, int memberId)
    {
        GetById(sessionId);
        if (!repository.GetSessionMemberIds(sessionId).Contains(memberId))
            throw new KeyNotFoundException("Bu üye bu oturuma kayıtlı değil.");
        repository.RemoveSessionMember(sessionId, memberId);
        return GetMembers(sessionId);
    }

    private Session ValidateAndMap(int id, SessionRequest request)
    {
        if (request.Date is null || request.Date == DateOnly.MinValue)
            throw new ValidationException("Geçerli bir tarih girin (yyyy-MM-dd).");
        if (!TimeOnly.TryParseExact(request.Time, "HH.mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
            throw new ValidationException("Saat HH.mm biçiminde olmalıdır; örnek: 17.00.");
        if (!repository.GetLessonTypes().Any(x => x.Id == request.LessonTypeId))
            throw new ValidationException("Seçilen ders türü mevcut değil.");
        if (!repository.GetRooms().Any(x => x.Id == request.RoomId))
            throw new ValidationException("Seçilen salon mevcut değil.");
        if (repository.GetTrainer(request.TrainerId) is null)
            throw new ValidationException("Seçilen eğitmen mevcut değil.");
        return new Session(id, request.Date.Value, time, request.LessonTypeId, request.RoomId, request.TrainerId);
    }

    private SessionDto ToDto(Session session)
    {
        // Oturum kimliklerle saklanır; ekranda ders, salon ve eğitmen adları da gerekir.
        var lesson = repository.GetLessonTypes().Single(x => x.Id == session.LessonTypeId);
        var room = repository.GetRooms().Single(x => x.Id == session.RoomId);
        var trainer = repository.GetTrainer(session.TrainerId)!;
        return new SessionDto(session.Id, session.Date, session.Time.ToString("HH.mm", CultureInfo.InvariantCulture),
            lesson.Id, lesson.Name, room.Id, room.Name, trainer.Id, trainer.Name);
    }
}
