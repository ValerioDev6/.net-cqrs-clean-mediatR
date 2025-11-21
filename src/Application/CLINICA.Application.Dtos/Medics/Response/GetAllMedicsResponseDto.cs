namespace CLINICA.Application.Dtos.Medics.Response;

public class GetAllMedicsResponseDto
{
  public int MedicId { get; set; }
  public string  Names { get; set; } = string.Empty;
  public string Surnames { get; set; } = string.Empty;
  public string DocumentType { get; set; } = string.Empty;
  public string Phone { get; set; } = string.Empty;
  public string Address { get; set; } = string.Empty;
  public DateTime BirthDate { get; set; }
  public string Specialty { get; set; } = string.Empty;
  public string StateMedic { get; set; } = string.Empty;
  public DateTime AuditCreateDate { get; set; } 
}