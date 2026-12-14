namespace MotoZona.Services.Models
{
    // Резултат от операция - дали е успешна и съобщение за грешка
    public class OperationResult
    {
        public bool Success { get; set; }
        public string? Error { get; set; }
        public int Id { get; set; }

        public static OperationResult Ok(int id = 0) => new OperationResult { Success = true, Id = id };
        public static OperationResult Fail(string error) => new OperationResult { Success = false, Error = error };
    }
}
