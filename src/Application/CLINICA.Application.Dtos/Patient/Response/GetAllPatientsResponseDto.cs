namespace CLINICA.Application.Dtos.Patient.Response;

public class GetAllPatientsResponseDto
{
    public int PatientId { get; set; }
    public string Names { get; set; } = string.Empty;
    public string Surnames { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Age {get; set;} = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string StatePatient { get; set; } = string.Empty;
    public DateTime AuditCreateDate { get; set; }
}