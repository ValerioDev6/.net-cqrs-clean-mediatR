
namespace CLINICA.Application.Dtos.TakeExam.Response;

public class GetAllTakeExamsResponseDto
{
    public int TakeExamId { get; set; }
    public string Patient { get; set; } = string.Empty;
    public string Medic { get; set; } = string.Empty;
    public string StateExam { get; set; } = string.Empty;
    public DateTime AuditCreateDate { get; set; }
}