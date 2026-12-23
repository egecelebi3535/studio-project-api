using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Eğitmen listesini, saatlik ücretini, ekleme, ad güncelleme ve silme işlemlerini yönetir.
public class TrainerService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetTrainers()
    {
        return repository.GetTrainers()
            .Select(x => new LookupDto(x.Id, x.Name))
            .ToArray();
    }

    public TrainerFeeDto GetTrainerFee(int id)
    {
        var trainer = GetRequiredTrainer(id);
        return new TrainerFeeDto(trainer.Id, trainer.HourlyFee, "TRY");
    }

    public TrainerFeeDto UpdateTrainerFee(int id, TrainerFeeRequest request)
    {
        var trainer = GetRequiredTrainer(id);
        var amount = InputRules.Money(request.HourlyFee, "Saatlik ücret");
        repository.UpdateTrainer(trainer with { HourlyFee = amount });
        return GetTrainerFee(id);
    }

    public LookupDto Create(TrainerRequest request)
    {
        var name = InputRules.Name(request.Name, "Eğitmen adı", requireLetter: true);
        var fee = InputRules.Money(request.HourlyFee, "Saatlik ücret");
        var trainer = repository.AddTrainer(name, fee);
        return new LookupDto(trainer.Id, trainer.Name);
    }

    public LookupDto Update(int id, CatalogRequest request)
    {
        GetRequiredTrainer(id);
        var name = InputRules.Name(request.Name, "Eğitmen adı", requireLetter: true);
        repository.UpdateTrainerName(id, name);
        return new LookupDto(id, name);
    }

    public LookupDto Delete(int id)
    {
        var trainer = GetRequiredTrainer(id);
        // İş kuralı: eğitmenin programda oturumu varsa silinmez.
        var sessionCount = repository.GetSessions().Count(x => x.TrainerId == id);
        if (sessionCount > 0)
            throw new ConflictException($"{trainer.Name} eğitmeninin {sessionCount} oturumu var. Silmeden önce bu oturumlara başka bir eğitmen atayın veya oturumları silin.");
        repository.DeleteTrainer(id);
        return new LookupDto(trainer.Id, trainer.Name);
    }

    private Trainer GetRequiredTrainer(int id) =>
        repository.GetTrainer(id) ?? throw new KeyNotFoundException("Eğitmen bulunamadı.");
}
