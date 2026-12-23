using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Ders türlerini listeler, ekler, adını günceller ve siler; programda kullanılan ders türünün silinmesini engeller.
public class LessonTypeService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetLessonTypes()
    {
        return repository.GetLessonTypes()
            .Select(x => new LookupDto(x.Id, x.Name))
            .ToArray();
    }

    public LookupDto Create(CatalogRequest request)
    {
        var name = InputRules.Name(request.Name, "Ders türü adı", requireLetter: true);
        EnsureUniqueName(name, null);
        var lesson = repository.AddLessonType(name);
        return new LookupDto(lesson.Id, lesson.Name);
    }

    public LookupDto Update(int id, CatalogRequest request)
    {
        GetRequiredLessonType(id);
        var name = InputRules.Name(request.Name, "Ders türü adı", requireLetter: true);
        EnsureUniqueName(name, id);
        repository.UpdateLessonTypeName(id, name);
        return new LookupDto(id, name);
    }

    public LookupDto Delete(int id)
    {
        var lesson = GetRequiredLessonType(id);
        // İş kuralı: ders programında bu ders türüyle oturum varsa silinmez.
        var sessionCount = repository.GetSessions().Count(x => x.LessonTypeId == id);
        if (sessionCount > 0)
            throw new ConflictException($"{lesson.Name} dersiyle planlanmış {sessionCount} oturum var. Silmeden önce bu oturumların ders türünü değiştirin veya oturumları silin.");
        repository.DeleteLessonType(id);
        return new LookupDto(lesson.Id, lesson.Name);
    }

    private LessonType GetRequiredLessonType(int id) =>
        repository.GetLessonTypes().FirstOrDefault(x => x.Id == id) ?? throw new KeyNotFoundException("Ders türü bulunamadı.");

    private void EnsureUniqueName(string name, int? exceptId)
    {
        if (repository.GetLessonTypes().Any(x => x.Id != exceptId && string.Equals(x.Name, name, StringComparison.CurrentCultureIgnoreCase)))
            throw new ValidationException("Bu adla bir ders türü zaten var.");
    }
}
