namespace CLINICA.Domain.Entities;

public class Patient
{
    public int PatientId { get; set; }
    public string Names { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MotherMaidenName { get; set; } = string.Empty;
    public int State { get; set; }
    public int DocumentTypeId { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;
    public int TypeAgeId { get; set; }
    public int Age { get; set; }
    public int GenderId { get; set; }
    public DateTime AuditCreateDate { get; set; }
}