using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Salonları listeler, ekler, adını günceller ve siler; bağlı oturumu olan salonun silinmesini engeller.
public class RoomService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetRooms()
    {
        return repository.GetRooms()
            .Select(x => new LookupDto(x.Id, x.Name))
            .ToArray();
    }

    public LookupDto Create(CatalogRequest request)
    {
        var name = InputRules.Name(request.Name, "Salon adı");
        EnsureUniqueName(name, null);
        var room = repository.AddRoom(name);
        return new LookupDto(room.Id, room.Name);
    }

    public LookupDto Update(int id, CatalogRequest request)
    {
        GetRequiredRoom(id);
        var name = InputRules.Name(request.Name, "Salon adı");
        EnsureUniqueName(name, id);
        repository.UpdateRoomName(id, name);
        return new LookupDto(id, name);
    }

    public LookupDto Delete(int id)
    {
        var room = GetRequiredRoom(id);
        // İş kuralı: salona bağlı oturum varsa salon silinmez; kullanıcıdan önce oturumları taşıması istenir.
        var sessionCount = repository.GetSessions(roomId: id).Count;
        if (sessionCount > 0)
            throw new ConflictException($"{room.Name} salonuna bağlı {sessionCount} oturum var. Silmeden önce bu oturumları başka bir salona taşıyın veya silin.");
        repository.DeleteRoom(id);
        return new LookupDto(room.Id, room.Name);
    }

    private Room GetRequiredRoom(int id) =>
        repository.GetRooms().FirstOrDefault(x => x.Id == id) ?? throw new KeyNotFoundException("Salon bulunamadı.");

    // Aynı adla ikinci bir salon açılmasını engeller (büyük/küçük harf fark etmez).
    private void EnsureUniqueName(string name, int? exceptId)
    {
        if (repository.GetRooms().Any(x => x.Id != exceptId && string.Equals(x.Name, name, StringComparison.CurrentCultureIgnoreCase)))
            throw new ValidationException("Bu adla bir salon zaten var.");
    }
}
