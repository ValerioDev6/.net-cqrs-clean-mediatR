namespace CLINICA.Application.Dtos.Exams.Response;

public class GetByIdExamResponseDto
{
    public int ExamId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int AnalysisId { get; set; }
}