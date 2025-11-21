namespace CLINICA.Application.Dtos.Exams.Response;

public class GetAllExamsResponseDto
{
    public int ExamId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Analysis { get; set; } = string.Empty;
    public string  StateExam { get; set; } = string.Empty; 
    public DateTime AuditCreateDate { get; set; }
}