using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Üye profillerini yönetir; oluşturma veya güncellemede üye adını doğrular.
public class MemberService(IStudioRepository repository)
{
    // Repository'den gelen üye kayıtlarını, ekrana gereken alanları taşıyan DTO'lara çevirir.
    public IReadOnlyList<MemberDto> GetMembers() => repository.GetMembers().Select(ToDto).ToArray();
    public MemberDto GetById(int id) => ToDto(GetRequiredMember(id));
    public MemberDto Create(MemberRequest request) => ToDto(repository.AddMember(ValidateName(request.Name)));

    public MemberDto Update(int id, MemberRequest request)
    {
        GetRequiredMember(id);
        repository.UpdateMemberName(id, ValidateName(request.Name));
        return GetById(id);
    }

    // Verilen id'ye sahip üyeyi siler ve silinen üyenin bilgisini döndürür.
    public MemberDto Delete(int id)
    {
        // Üyenin var olup olmadığını kontrol eder. Yoksa "Üye bulunamadı." hatası fırlatır ve API 404 döner.
        var member = GetRequiredMember(id);

        // Silme işini Repository katmanına devreder. Service veritabanını bilmez, sadece Repository'yi çağırır.
        repository.DeleteMember(id);

        // Silinen üyenin bilgisini DTO olarak döndürür. Arayüz bu bilgiyle "X silindi" mesajı gösterebilir.
        return ToDto(member);
    }

    internal Member GetRequiredMember(int id) => repository.GetMember(id) ?? throw new KeyNotFoundException("Üye bulunamadı.");
    private static MemberDto ToDto(Member member) => new(member.Id, member.Name);

    // Üye adı boş olamaz, 2-100 karakter olmalı ve en az bir harf içermeli.
    private static string ValidateName(string? name) => InputRules.Name(name, "Üye adı", requireLetter: true);
}