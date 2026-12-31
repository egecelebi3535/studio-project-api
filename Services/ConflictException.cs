namespace StudioManagement.Services;

// Kayıt başka kayıtlara bağlı olduğu için işlem yapılamadığında fırlatılır; API bunu 409 Conflict olarak döndürür.
public class ConflictException(string message) : Exception(message);
