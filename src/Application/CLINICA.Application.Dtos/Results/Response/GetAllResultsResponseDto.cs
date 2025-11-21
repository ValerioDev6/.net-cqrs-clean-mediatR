namespace CLINICA.Application.Dtos.Results.Response;
public class GetAllResultsResponseDto
{
    public int ResultId { get; set; }
    public string Patient { get; set; } = string.Empty;
    public string PatientDocument { get; set; } = string.Empty;
    public string StateResult { get; set; } = string.Empty;
}